using TMPro;
using UnityEngine;

/// <summary>Controller-friendly input adapter; SET retains ownership of PLC commands.</summary>
public sealed class VRHmiStepper : MonoBehaviour
{
    const float Gap = 6f;
    TMP_InputField input;
    float step;

    public static void Ensure(TMP_InputField field, float increment)
    {
        if (field == null || field.GetComponent<VRHmiStepper>() != null) return;
        var adapter = field.gameObject.AddComponent<VRHmiStepper>();
        adapter.input = field;
        adapter.step = increment;
        field.readOnly = true;
        field.shouldActivateOnSelect = false;
        field.shouldHideSoftKeyboard = true;
        field.textComponent.alignment = TextAlignmentOptions.Center;
        var fieldRect = (RectTransform)field.transform;
        var set = FindSetButton(fieldRect);
        float rightInset = 56f;
        if (set != null)
        {
            // "+" sits outside the field, directly left of SET, anchored exactly like SET so it
            // follows any later resize of the HMI card. The field shrinks to make room.
            float height = set.rect.height;
            float width = Mathf.Max(44f, height);
            float setLeft = set.anchoredPosition.x - set.pivot.x * set.rect.width;
            float plusLeft = setLeft - Gap - width;
            if (fieldRect.anchorMin == set.anchorMin && fieldRect.anchorMax == set.anchorMax)
            {
                float fieldLeft = fieldRect.anchoredPosition.x - fieldRect.pivot.x * fieldRect.rect.width;
                float newWidth = Mathf.Max(60f, plusLeft - Gap - fieldLeft);
                fieldRect.sizeDelta = new Vector2(fieldRect.sizeDelta.x - (fieldRect.rect.width - newWidth), fieldRect.sizeDelta.y);
                fieldRect.anchoredPosition = new Vector2(fieldLeft + fieldRect.pivot.x * newWidth, fieldRect.anchoredPosition.y);
            }
            var plus = adapter.CreateButton("Increase", "+", true, fieldRect.parent);
            plus.anchorMin = set.anchorMin; plus.anchorMax = set.anchorMax; plus.pivot = set.pivot;
            plus.sizeDelta = new Vector2(width, height);
            plus.anchoredPosition = new Vector2(plusLeft + set.pivot.x * width, set.anchoredPosition.y);
            plus.SetSiblingIndex(set.GetSiblingIndex() + 1);
            rightInset = 6f;
        }
        else
        {
            var plus = adapter.CreateButton("Increase", "+", true, field.transform);
            plus.anchorMin = new Vector2(1f, 0f); plus.anchorMax = Vector2.one; plus.pivot = new Vector2(1f, 0.5f);
            plus.sizeDelta = new Vector2(48f, 0f); plus.anchoredPosition = Vector2.zero;
        }
        var minus = adapter.CreateButton("Decrease", "−", false, field.transform);
        minus.anchorMin = Vector2.zero; minus.anchorMax = new Vector2(0f, 1f); minus.pivot = new Vector2(0f, 0.5f);
        minus.sizeDelta = new Vector2(48f, 0f); minus.anchoredPosition = Vector2.zero;
        // The HMI uses the field itself as textViewport, so pad the text rect, never the viewport:
        // the value stays centred in the space between "−" and the field's right edge.
        var text = field.textComponent.rectTransform;
        if (field.textViewport != null && field.textViewport != fieldRect)
            text = field.textViewport;
        text.offsetMin = new Vector2(52f, text.offsetMin.y);
        text.offsetMax = new Vector2(-rightInset, text.offsetMax.y);
    }

    static RectTransform FindSetButton(RectTransform field)
    {
        string name = field.name == "RotInput" ? "SetRot" : field.name == "AngleInput" ? "SetAngle" : null;
        return name == null || field.parent == null ? null : field.parent.Find(name) as RectTransform;
    }

    RectTransform CreateButton(string name, string label, bool increase, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Button));
        go.transform.SetParent(parent, false);
        var background = go.GetComponent<UnityEngine.UI.Image>();
        background.color = new Color(0.9f, 0.92f, 0.95f, 1f);
        var button = go.GetComponent<UnityEngine.UI.Button>();
        button.targetGraphic = background;
        go.AddComponent<UnityEngine.UI.LayoutElement>().ignoreLayout = true;
        // Fire on trigger press: the HMI buttons are ~1 cm, so ray jitter on release would cancel onClick.
        go.AddComponent<PressAction>().pressed = () => Adjust(increase ? step : -step);
        var textGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        textGo.transform.SetParent(go.transform, false);
        var text = textGo.GetComponent<TextMeshProUGUI>();
        text.font = input.textComponent.font;
        text.fontSize = 26f;
        text.fontStyle = FontStyles.Bold;
        text.color = Color.black;
        text.text = label;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        text.rectTransform.anchorMin = Vector2.zero;
        text.rectTransform.anchorMax = Vector2.one;
        text.rectTransform.offsetMin = text.rectTransform.offsetMax = Vector2.zero;
        return (RectTransform)go.transform;
    }

    sealed class PressAction : MonoBehaviour, UnityEngine.EventSystems.IPointerDownHandler
    {
        public System.Action pressed;
        public void OnPointerDown(UnityEngine.EventSystems.PointerEventData data)
        {
            if (data.button == UnityEngine.EventSystems.PointerEventData.InputButton.Left) pressed?.Invoke();
        }
    }

    public void Adjust(float delta)
    {
        if (input == null || !input.isActiveAndEnabled || !input.interactable) return;
        if (!float.TryParse(input.text, out float value) || float.IsNaN(value) || float.IsInfinity(value)) value = 0f;
        input.text = Mathf.Max(0f, value + delta).ToString("0.########");
    }
}
