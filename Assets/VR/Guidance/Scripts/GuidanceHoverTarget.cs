using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using System.Collections.Generic;

namespace PDTwin.Guidance
{
    public sealed class GuidanceHoverTarget : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, UnityEngine.XR.Interaction.Toolkit.Filtering.IXRSelectFilter
    {
        public TutorialManager manager;
        public GuidanceContent content;
        public bool blockSelection;
        public Collider directRayCollider;
        readonly HashSet<XRRayInteractor> directRays = new();
        public bool canProcess => blockSelection && isActiveAndEnabled;
        public bool Process(UnityEngine.XR.Interaction.Toolkit.Interactors.IXRSelectInteractor source, UnityEngine.XR.Interaction.Toolkit.Interactables.IXRSelectInteractable target) => !blockSelection;
        XRBaseInteractable interactable;
        public Bounds WorldBounds()
        {
            if (transform is RectTransform rect)
            {
                var corners = new Vector3[4];
                rect.GetWorldCorners(corners);
                var bounds = new Bounds(corners[0], Vector3.zero);
                foreach (var corner in corners) bounds.Encapsulate(corner);
                return bounds;
            }
            var colliders = interactable != null ? interactable.colliders : null;
            var result = new Bounds(transform.position, Vector3.zero);
            bool found = false;
            if (colliders != null) foreach (var collider in colliders)
            {
                if (collider == null) continue;
                if (!found) { result = collider.bounds; found = true; }
                else result.Encapsulate(collider.bounds);
            }
            return result;
        }

        void OnEnable()
        {
            interactable = GetComponent<XRBaseInteractable>();
            if (interactable == null) return;
            interactable.selectFilters.Add(this);
            interactable.hoverEntered.AddListener(Enter);
            interactable.hoverExited.AddListener(Exit);
        }
        bool HitsBoard(XRRayInteractor ray)
        {
            if (ray == null || !ray.isActiveAndEnabled || directRayCollider == null) return false;
            var origin = ray.rayOriginTransform != null ? ray.rayOriginTransform : ray.transform;
            if (!directRayCollider.Raycast(new Ray(origin.position, origin.forward), out var hit, ray.maxRaycastDistance)) return false;
            if (!ray.TryGetCurrent3DRaycastHit(out var nearest) || nearest.collider != directRayCollider) return false;
            return !ray.TryGetCurrentUIRaycastResult(out var ui) || ui.distance >= hit.distance;
        }
        void Enter(HoverEnterEventArgs args)
        {
            if (directRayCollider != null)
            {
                if (args.interactorObject is XRRayInteractor ray)
                {
                    directRays.Add(ray);
                    if (HitsBoard(ray)) manager?.Enter(this, ray);
                }
                return;
            }
            manager?.Enter(this, args.interactorObject);
        }
        void Exit(HoverExitEventArgs args)
        {
            if (args.interactorObject is XRRayInteractor ray) directRays.Remove(ray);
            manager?.Exit(this, args.interactorObject);
        }
        void Update()
        {
            foreach (var ray in directRays)
            {
                if (HitsBoard(ray)) manager?.Enter(this, ray);
                else manager?.Exit(this, ray);
            }
        }
        public void OnPointerEnter(PointerEventData data) => manager?.Enter(this, data.pointerId);
        public void OnPointerExit(PointerEventData data) => manager?.Exit(this, data.pointerId);
        void OnDisable()
        {
            directRays.Clear();
            if (interactable != null)
            {
                interactable.selectFilters.Remove(this);
                interactable.hoverEntered.RemoveListener(Enter);
                interactable.hoverExited.RemoveListener(Exit);
            }
            manager?.Remove(this);
        }
    }
}
