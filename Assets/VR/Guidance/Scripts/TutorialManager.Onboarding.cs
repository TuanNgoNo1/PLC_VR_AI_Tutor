using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace PDTwin.Guidance
{
    public sealed partial class TutorialManager
    {
        public enum ControllerStage { Inactive, Welcome, Environment, ControllerIntroduction, Aim, Trigger, SecondController, Completed, Skipped }
        public ControllerStage Stage { get; private set; }
        public event Action WiringDemoRequested;
        public bool WiringDemoReady { get; private set; }
        readonly Dictionary<Behaviour, bool> suspended = new();
        readonly Dictionary<IXRInteractor, int> handSources = new();
        readonly Dictionary<ControllerStage, GuidanceContent> onboardingContent = new();
        XRSimpleInteractable practiceTarget;
        Material targetMaterial;
        int firstHand;
        int transitionFrame = -1;
        Vector3 previousPopupPosition;
        Quaternion previousPopupRotation;
        bool tutorialRunning;
        Camera tutorialEye;
        bool startScenePanelAnchored;
        Vector3 startScenePanelPosition;
        Quaternion startScenePanelRotation;
        Vector3 startScenePanelScale;
        const float IntroPageDuration = 7f;
        float introPageRemaining = -1f;

        bool IsTimedIntroStage(ControllerStage stage) => gameObject.scene.name == "StartScene" &&
            (stage == ControllerStage.Welcome || stage == ControllerStage.Environment ||
             stage == ControllerStage.ControllerIntroduction || stage == ControllerStage.Aim);

        void CenterIntroduction(float height = 0f, bool keepLevel = false)
        {
            if (tutorialEye == null) return;
            bool startScene = gameObject.scene.name == "StartScene";
            if (startScene) height = Mathf.Clamp(height, 0f, 0.13f);
            popup.PlaceTooltip(null);
            displayed = null;
            // Keep successive StartScene pages at the initial world-space anchor,
            // even when the headset moves between button presses.
            if (gameObject.scene.name == "StartScene" && startScenePanelAnchored)
            {
                popup.transform.localScale = startScenePanelScale;
                popup.transform.SetPositionAndRotation(startScenePanelPosition + startScenePanelRotation * new Vector3(0, height, 0), startScenePanelRotation);
                return;
            }
            var facing = startScene || keepLevel
                ? Quaternion.Euler(0, tutorialEye.transform.eulerAngles.y, 0)
                : Quaternion.LookRotation(tutorialEye.transform.forward, Vector3.up);
            // Move the guide slightly farther out, retaining 10 cm before the board.
            // Scale with distance plus 8% so the text also appears a little larger.
            float distance = VRPanelClearance.Distance(tutorialEye, facing * Vector3.forward, 1.35f, 0.10f);
            popup.transform.localScale = Vector3.one * (0.0012f * distance / 1.6f * 1.08f);
            popup.transform.SetPositionAndRotation(tutorialEye.transform.position + facing * new Vector3(0, height, distance), facing);
            if (gameObject.scene.name == "StartScene")
            {
                startScenePanelPosition = tutorialEye.transform.position + facing * new Vector3(0, 0, distance);
                startScenePanelRotation = facing;
                startScenePanelScale = popup.transform.localScale;
                startScenePanelAnchored = true;
            }
        }

        public void BeginControllerTutorial(Transform rig, Camera eye)
        {
            Skipped = sessionSkipped;
            if (sessionOnboardingFinished || sessionOnboardingSeen) return;
            if (Skipped || tutorialRunning || WiringDemoReady || popup == null || eye == null) return;
            foreach (ControllerStage stage in new[] { ControllerStage.Welcome, ControllerStage.Environment, ControllerStage.ControllerIntroduction, ControllerStage.Aim, ControllerStage.Trigger, ControllerStage.SecondController, ControllerStage.Completed })
            {
                var content = Resources.Load<GuidanceContent>("Guidance/Onboarding/" + stage);
                if (content == null) { Debug.LogError("[Guidance] Missing onboarding content: " + stage); return; }
                onboardingContent[stage] = content;
            }
            foreach (var ray in rig.GetComponentsInChildren<XRRayInteractor>(true))
            {
                string map = ray.selectInput.inputActionReferencePerformed?.action?.actionMap?.name;
                if (map == "XRI Left Interaction") handSources[ray] = 1;
                if (map == "XRI Right Interaction") handSources[ray] = 2;
            }
            if (!handSources.ContainsValue(1) || !handSources.ContainsValue(2))
            {
                Debug.LogError("[Guidance] Cannot resolve both controller input sources.");
                return;
            }
            tutorialRunning = true;
            startScenePanelAnchored = false;
            sessionOnboardingSeen = true;
            tutorialRig = rig;
            tutorialEye = eye;
            previousPopupPosition = popup.transform.position;
            previousPopupRotation = popup.transform.rotation;
            var facing = Quaternion.Euler(0, eye.transform.eulerAngles.y, 0);
            popup.transform.SetPositionAndRotation(eye.transform.position + facing * new Vector3(-0.42f, -0.18f, 1.3f), facing);
            var target = new GameObject("Controller tutorial target");
            target.SetActive(false);
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(target, gameObject.scene);
            target.transform.position = eye.transform.position + facing * new Vector3(0.43f, 0, 1.3f);
            target.transform.rotation = facing;
            target.AddComponent<SphereCollider>().radius = 0.17f;
            var ring = target.AddComponent<LineRenderer>();
            ring.useWorldSpace = false; ring.loop = true; ring.positionCount = 64; ring.widthMultiplier = 0.018f;
            targetMaterial = new Material(Resources.Load<Material>("Guidance/GuidanceUnlit"));
            targetMaterial.SetColor("_BaseColor", new Color(0.1f, 1f, 0.7f));
            ring.sharedMaterial = targetMaterial;
            for (int i = 0; i < 64; i++)
            {
                float angle = i * Mathf.PI * 2 / 64;
                ring.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * 0.15f);
            }
            practiceTarget = target.AddComponent<XRSimpleInteractable>();
            practiceTarget.interactionManager = rig.GetComponent<XRInteractionManager>();
            practiceTarget.hoverEntered.AddListener(OnPracticeHover);
            practiceTarget.selectEntered.AddListener(OnPracticeSelect);
            SuspendPractice();
            ShowControllerStage(ControllerStage.Welcome);
        }

        void SuspendPractice()
        {
            foreach (var root in gameObject.scene.GetRootGameObjects())
            {
                foreach (var interactable in root.GetComponentsInChildren<XRBaseInteractable>(true))
                    if (interactable != practiceTarget && (demoRoot == null || !interactable.transform.IsChildOf(demoRoot.transform))) Suspend(interactable);
                foreach (var raycaster in root.GetComponentsInChildren<BaseRaycaster>(true))
                    if (!raycaster.transform.IsChildOf(popup.transform)) Suspend(raycaster);
            }
        }
        void Suspend(Behaviour item)
        {
            if (!suspended.ContainsKey(item)) suspended.Add(item, item.enabled);
            item.enabled = false;
        }
        void LateUpdate()
        {
            if (tutorialRunning) SuspendPractice();
            if (!tutorialRunning || Skipped || introPageRemaining < 0f || !IsTimedIntroStage(Stage) ||
                popup == null || !popup.gameObject.activeInHierarchy || blockers.Count > 0 ||
                !onboardingContent.TryGetValue(Stage, out var page) || introduction != page ||
                displayed != page || displayedHover) return;
            introPageRemaining -= Time.unscaledDeltaTime;
            popup.SetCountdown(introPageRemaining);
            if (introPageRemaining > 0f) return;
            introPageRemaining = -1f;
            if (Stage == ControllerStage.Aim) CompleteExercise(ControllerStage.Trigger);
            else Complete();
        }
        void ShowControllerStage(ControllerStage stage)
        {
            Stage = stage;
            introPageRemaining = IsTimedIntroStage(stage) ? IntroPageDuration : -1f;
            transitionFrame = Time.frameCount;
            bool exercise = stage == ControllerStage.Aim || stage == ControllerStage.Trigger || stage == ControllerStage.SecondController;
            if (!exercise || gameObject.scene.name == "StartScene") CenterIntroduction();
            if (stage == ControllerStage.Aim)
            {
                CenterIntroduction();
                practiceTarget.transform.SetPositionAndRotation(tutorialEye.transform.position + popup.transform.rotation * new Vector3(0, -0.25f, 1.6f), popup.transform.rotation);
            }
            practiceTarget.gameObject.SetActive(exercise);
            string label = stage == ControllerStage.Welcome ? "Bắt đầu hướng dẫn" : exercise ? null : "Tiếp tục";
            Introduce(onboardingContent[stage], AdvanceControllerTutorial, label);
            popup.SetCountdown(introPageRemaining);
            if (exercise) LiftPopupAboveTarget();
        }
        // Raise the guide only as much as needed so its lower edge clears the trigger ring
        // (seen from the eye), plus a small visual gap.
        void LiftPopupAboveTarget()
        {
            if (popup == null || practiceTarget == null || tutorialEye == null) return;
            Canvas.ForceUpdateCanvases();
            foreach (var layout in popup.GetComponentsInChildren<RectTransform>(false))
                if (layout.GetComponent<UnityEngine.UI.ContentSizeFitter>() != null)
                    UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(layout);
            var eye = tutorialEye.transform.position;
            var up = popup.transform.up;
            var forward = popup.transform.forward;
            var corners = new Vector3[4];
            float bottom = float.PositiveInfinity;
            foreach (var rect in popup.GetComponentsInChildren<RectTransform>(false))
            {
                rect.GetWorldCorners(corners);
                foreach (var c in corners) bottom = Mathf.Min(bottom, Vector3.Dot(c - eye, up));
            }
            if (float.IsPositiveInfinity(bottom)) return;
            float popupDistance = Mathf.Max(0.1f, Vector3.Dot(popup.transform.position - eye, forward));
            var ring = practiceTarget.transform.position;
            float ringDistance = Mathf.Max(0.1f, Vector3.Dot(ring - eye, forward));
            float ringTop = Vector3.Dot(ring - eye, up) + 0.15f + 0.009f;
            // Compare as view slopes so different depths line up as the user sees them.
            float wanted = (ringTop / ringDistance + 0.025f) * popupDistance;
            if (bottom < wanted)
            {
                if (gameObject.scene.name == "StartScene")
                {
                    // Keep text at eye level; move the practice ring below its lower edge.
                    float clearRingTop = (bottom / popupDistance - 0.025f) * ringDistance;
                    practiceTarget.transform.position -= up * (ringTop - clearRingTop);
                }
                else popup.transform.position += up * (wanted - bottom);
            }
        }

        void AdvanceControllerTutorial()
        {
            switch (Stage)
            {
                case ControllerStage.Welcome: ShowControllerStage(ControllerStage.Environment); break;
                case ControllerStage.Environment: ShowControllerStage(ControllerStage.ControllerIntroduction); break;
                case ControllerStage.ControllerIntroduction: ShowControllerStage(ControllerStage.Aim); break;
                case ControllerStage.Completed: BeginWiringDemo(); break;
            }
        }
        void OnPracticeHover(HoverEnterEventArgs args)
        {
            if (Stage != ControllerStage.Aim || !handSources.ContainsKey(args.interactorObject)) return;
            // StartScene advances this page after its full reading time.
            if (IsTimedIntroStage(Stage)) return;
            CompleteExercise(ControllerStage.Trigger);
        }
        void OnPracticeSelect(SelectEnterEventArgs args)
        {
            if (Time.frameCount <= transitionFrame || !handSources.TryGetValue(args.interactorObject, out int hand)) return;
            if (Stage == ControllerStage.Trigger)
            {
                firstHand = hand;
                CompleteExercise(ControllerStage.SecondController);
            }
            else if (Stage == ControllerStage.SecondController && hand != firstHand)
                CompleteExercise(ControllerStage.Completed);
        }
        void CompleteExercise(ControllerStage nextStage)
        {
            if (introduction != null) completed.Add(introduction.id);
            ShowControllerStage(nextStage);
        }
        void EndControllerTutorial(bool finished)
        {
            if (!tutorialRunning) return;
            CleanupWiringDemo();
            tutorialRunning = false;
            introPageRemaining = -1f;
            Stage = finished ? ControllerStage.Completed : ControllerStage.Skipped;
            if (popup != null) popup.SetCountdown(-1f);
            foreach (var entry in suspended) if (entry.Key != null) entry.Key.enabled = entry.Value;
            suspended.Clear();
            handSources.Clear();
            if (practiceTarget != null)
            {
                practiceTarget.gameObject.SetActive(false);
                ReleaseTutorialObject(practiceTarget.gameObject);
            }
            if (targetMaterial != null) ReleaseTutorialObject(targetMaterial);
            if (popup != null) popup.transform.SetPositionAndRotation(previousPopupPosition, previousPopupRotation);
            if (finished) { WiringDemoReady = true; WiringDemoRequested?.Invoke(); }
        }
        static void ReleaseTutorialObject(UnityEngine.Object value)
        {
            if (Application.isPlaying) Destroy(value);
            else DestroyImmediate(value);
        }
    }
}
