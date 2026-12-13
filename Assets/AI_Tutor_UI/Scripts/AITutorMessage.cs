using System;
using UnityEngine;
using UnityEngine.UI;

namespace PDTwin.AITutor
{
    public sealed class AITutorMessage : MonoBehaviour
    {
        [SerializeField] private Text message;
        [SerializeField] private GameObject sourceRow;
        [SerializeField] private Text sourceText;

        public void Display(string body, string source, Action sourceChanged)
        {
            bool assistant = sourceRow != null;
            var bubble = message.transform.parent.GetComponent<Image>();
            var layout = GetComponent<HorizontalLayoutGroup>();
            layout.padding = assistant ? new RectOffset(0, 28, 0, 0) : new RectOffset(43, 0, 0, 0);
            var icon = transform.Find("RoleIcon").GetComponent<Image>();
            var iconSize = icon.GetComponent<LayoutElement>();
            iconSize.minWidth = iconSize.minHeight = 26;
            icon.preserveAspect = true;
            icon.color = assistant ? AITutorPanelView.Red : AITutorPanelView.Gray;
            if (!assistant) icon.transform.SetAsLastSibling();
            bubble.color = assistant ? Color.white : AITutorPanelView.LightRed;
            bubble.pixelsPerUnitMultiplier = 3.2f;
            bubble.GetComponent<VerticalLayoutGroup>().childForceExpandWidth = true;
            if (assistant)
            {
                var outline = bubble.gameObject.AddComponent<Outline>();
                outline.effectColor = AITutorPanelView.Border;
                outline.effectDistance = new Vector2(1, -1);
            }
            var role = CreateText("Role", bubble.transform, assistant ? "AI Tutor" : "Bạn", 17);
            role.fontStyle = FontStyle.Bold;
            role.alignment = assistant ? TextAnchor.UpperLeft : TextAnchor.UpperRight;
            role.transform.SetAsFirstSibling();
            message.color = AITutorPanelView.Ink;
            message.text = body;
            if (!assistant) return;

            AITutorAnswerFormatter.Render(message, body);
            sourceRow.SetActive(false);
        }

        private Text CreateText(string name, Transform parent, string value, int size)
        {
            var label = new GameObject(name, typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            label.transform.SetParent(parent, false);
            label.font = message.font;
            label.fontSize = size;
            label.text = value;
            label.color = AITutorPanelView.Ink;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            label.raycastTarget = false;
            return label;
        }
    }
}
