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
            sourceRow.SetActive(!string.IsNullOrWhiteSpace(source));
            if (!sourceRow.activeSelf) return;

            var fill = sourceRow.AddComponent<Image>();
            fill.sprite = bubble.sprite;
            fill.type = bubble.sprite != null ? Image.Type.Sliced : Image.Type.Simple;
            fill.pixelsPerUnitMultiplier = 3.2f;
            fill.color = AITutorPanelView.LightGray;
            var sourceLayout = sourceRow.GetComponent<VerticalLayoutGroup>();
            sourceLayout.padding = new RectOffset(9, 9, 7, 7);
            sourceLayout.childForceExpandWidth = true;
            sourceRow.transform.Find("SourceDivider").gameObject.SetActive(false);
            var button = sourceRow.AddComponent<Button>();
            button.targetGraphic = fill;
            var colors = button.colors;
            colors.highlightedColor = AITutorPanelView.LightRed;
            colors.pressedColor = AITutorPanelView.LightRed;
            button.colors = colors;

            var heading = CreateText("Source toggle", sourceRow.transform, "▤  NGUỒN  ＋", 17);
            heading.fontStyle = FontStyle.Bold;
            heading.color = AITutorPanelView.Red;
            heading.transform.SetAsFirstSibling();
            int lineBreak = source.IndexOf('\n');
            var preview = CreateText("Source title", sourceRow.transform,
                lineBreak >= 0 ? source.Substring(0, lineBreak) : source, 16);
            preview.transform.SetSiblingIndex(1);
            sourceText.text = source;
            sourceText.color = AITutorPanelView.Ink;
            sourceText.gameObject.SetActive(false);
            button.onClick.AddListener(() =>
            {
                bool expanded = !sourceText.gameObject.activeSelf;
                sourceText.gameObject.SetActive(expanded);
                preview.gameObject.SetActive(!expanded);
                heading.text = expanded ? "▤  NGUỒN  −" : "▤  NGUỒN  ＋";
                sourceChanged?.Invoke();
            });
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
