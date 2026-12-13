using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PDTwin.Guidance
{
    public sealed class GuidancePopup : MonoBehaviour
    {
        public TextMeshProUGUI title;
        public TextMeshProUGUI body;
        public GameObject actions;
        public Button advance;
        public Button skip;
        public CanvasGroup group;
        public TextMeshProUGUI countdown;
        int countdownSeconds = -1;
        Vector4 titleMargin;
        bool titleMarginCaptured;
        bool tooltip;
        Vector3 introductionPosition;
        Quaternion introductionRotation;
        Vector3 introductionScale;
        Vector3 hoverStartPosition;
        Vector3 hoverEndPosition;
        Vector3 hoverStartScale;
        Vector3 hoverEndScale;
        Quaternion hoverStartRotation;
        Quaternion hoverEndRotation;
        float hoverStartAlpha;
        UnityEngine.UI.Image dimImage;
        CanvasGroup dimGroup;
        GameObject dimmerRoot;
        float hoverAnimationTime;
        float dimTarget;
        bool hoverAnimating;
        bool hidingHover;
        bool deactivateAfterHover;

        const float HoverAnimationDuration = 0.14f;
        const float HoverDimAlpha = 0.18f;

        public void SetCountdown(float remaining)
        {
            if (countdown == null) return;
            if (!titleMarginCaptured) { titleMargin = title.margin; titleMarginCaptured = true; }
            bool visible = remaining > 0f;
            int seconds = visible ? Mathf.CeilToInt(remaining) : -1;
            if (seconds != countdownSeconds)
            {
                countdownSeconds = seconds;
                countdown.text = visible ? seconds + "s" : string.Empty;
            }
            if (countdown.gameObject.activeSelf == visible) return;
            countdown.gameObject.SetActive(visible);
            title.margin = titleMargin + (visible ? new Vector4(0, 0, 64, 0) : Vector4.zero);
            UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)transform);
        }

        void Update()
        {
            if (dimGroup != null)
                dimGroup.alpha = Mathf.MoveTowards(dimGroup.alpha, dimTarget,
                    Time.unscaledDeltaTime * HoverDimAlpha / HoverAnimationDuration);

            if (!hoverAnimating) return;
            hoverAnimationTime = Mathf.Min(1f, hoverAnimationTime + Time.unscaledDeltaTime / HoverAnimationDuration);
            float eased = Mathf.SmoothStep(0f, 1f, hoverAnimationTime);
            transform.position = Vector3.Lerp(hoverStartPosition, hoverEndPosition, eased);
            transform.rotation = Quaternion.Slerp(hoverStartRotation, hoverEndRotation, eased);
            transform.localScale = Vector3.Lerp(hoverStartScale, hoverEndScale, eased);
            group.alpha = hidingHover ? hoverStartAlpha * (1f - eased) : eased;
            if (hoverAnimationTime < 1f) return;

            hoverAnimating = false;
            if (!deactivateAfterHover) return;
            deactivateAfterHover = false;
            hidingHover = false;
            tooltip = false;
            transform.SetPositionAndRotation(introductionPosition, introductionRotation);
            transform.localScale = introductionScale;
            ((RectTransform)transform).SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 560f);
            dimTarget = 0f;
            gameObject.SetActive(false);
        }

        void EnsureHoverDimmer()
        {
            if (dimGroup != null) return;
            var popupCanvas = GetComponent<Canvas>();
            if (popupCanvas == null || popupCanvas.worldCamera == null) return;
            popupCanvas.overrideSorting = true;
            popupCanvas.sortingOrder = 5300;

            dimmerRoot = new GameObject("GuidanceHoverDimmer", typeof(RectTransform), typeof(Canvas), typeof(CanvasGroup));
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(dimmerRoot, gameObject.scene);
            var canvas = dimmerRoot.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = popupCanvas.worldCamera;
            canvas.planeDistance = Mathf.Max(canvas.worldCamera.nearClipPlane + 0.05f, 0.15f);
            canvas.overrideSorting = true;
            canvas.sortingOrder = 5240;
            dimGroup = dimmerRoot.GetComponent<CanvasGroup>();
            dimGroup.alpha = 0f;
            dimGroup.interactable = false;
            dimGroup.blocksRaycasts = false;

            var imageObject = new GameObject("DimBackground", typeof(RectTransform), typeof(CanvasRenderer), typeof(UnityEngine.UI.Image));
            imageObject.transform.SetParent(dimmerRoot.transform, false);
            var rect = (RectTransform)imageObject.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            dimImage = imageObject.GetComponent<UnityEngine.UI.Image>();
            dimImage.color = Color.black;
            dimImage.raycastTarget = false;
        }

        void AnimateHoverTo(Vector3 position, Quaternion rotation, Vector3 scale, bool hide)
        {
            hoverStartPosition = transform.position;
            hoverEndPosition = position;
            hoverStartRotation = transform.rotation;
            hoverEndRotation = rotation;
            hoverStartScale = transform.localScale;
            hoverEndScale = scale;
            hoverStartAlpha = group.alpha;
            hoverAnimationTime = 0f;
            hoverAnimating = true;
            hidingHover = hide;
            deactivateAfterHover = hide;
        }

        public void Hide()
        {
            if (tooltip)
            {
                HideHover();
                return;
            }
            dimTarget = 0f;
            gameObject.SetActive(false);
        }

        public void HideHover()
        {
            if (hidingHover) return;
            if (!tooltip || !gameObject.activeSelf)
            {
                Hide();
                return;
            }
            dimTarget = 0f;
            AnimateHoverTo(transform.position + transform.forward * 0.10f,
                transform.rotation, transform.localScale * 0.94f, true);
        }

        public void PlaceTooltip(GuidanceHoverTarget target)
        {
            var rect = (RectTransform)transform;
            if (target == null)
            {
                if (tooltip)
                {
                    // Returning to a guide must cancel any outgoing tooltip animation.
                    hoverAnimating = false;
                    hidingHover = false;
                    deactivateAfterHover = false;
                    dimTarget = 0f;
                    transform.SetPositionAndRotation(introductionPosition, introductionRotation);
                    transform.localScale = introductionScale;
                    rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 560f);
                    LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                }
                tooltip = false;
                return;
            }
            bool firstHoverFrame = !tooltip || group.alpha <= 0.01f || hidingHover;
            if (!tooltip)
            {
                introductionPosition = transform.position;
                introductionRotation = transform.rotation;
                introductionScale = transform.localScale;
            }
            tooltip = true;
            hidingHover = false;
            deactivateAfterHover = false;
            EnsureHoverDimmer();
            rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 420f);
            transform.localScale = Vector3.one * 0.00085f;
            LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
            var bounds = target.WorldBounds();
            var camera = GetComponent<Canvas>().worldCamera;
            Vector3 anchor = bounds.center + Vector3.up * (bounds.extents.y + 0.035f);
            if (camera != null)
            {
                transform.rotation = Quaternion.LookRotation(anchor - camera.transform.position, Vector3.up);
                anchor += (camera.transform.position - anchor).normalized * 0.22f;
            }
            transform.position = anchor + transform.up * rect.rect.height * transform.lossyScale.y * 0.5f;
            hoverEndPosition = transform.position;
            hoverEndRotation = transform.rotation;
            hoverEndScale = transform.localScale;
            dimTarget = HoverDimAlpha;
            if (firstHoverFrame)
            {
                transform.position = hoverEndPosition + transform.forward * 0.10f;
                transform.localScale = hoverEndScale * 0.94f;
                group.alpha = 0f;
            }
            AnimateHoverTo(hoverEndPosition, hoverEndRotation, hoverEndScale, false);
        }

        public void Show(GuidanceContent content, bool hover, string action, Action next, Action skipAction)
        {
            SetCountdown(-1f);
            if (!hover)
            {
                dimTarget = 0f;
                hoverAnimating = false;
                hidingHover = false;
                deactivateAfterHover = false;
                group.alpha = 1f;
            }
            title.text = content.title;
            body.text = content.body;
            actions.SetActive(!hover);
            group.blocksRaycasts = !hover;
            group.interactable = !hover;
            advance.onClick.RemoveAllListeners();
            skip.onClick.RemoveAllListeners();
            advance.GetComponentInChildren<TextMeshProUGUI>().text = action;
            advance.gameObject.SetActive(!string.IsNullOrEmpty(action));
            skip.GetComponentInChildren<TextMeshProUGUI>().text = "Bỏ qua hướng dẫn";
            advance.onClick.AddListener(() => next?.Invoke());
            skip.onClick.AddListener(() => skipAction?.Invoke());
            gameObject.SetActive(true);
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)transform);
        }

        void OnDestroy()
        {
            if (dimmerRoot == null) return;
            if (Application.isPlaying) Destroy(dimmerRoot);
            else DestroyImmediate(dimmerRoot);
        }
    }
}
