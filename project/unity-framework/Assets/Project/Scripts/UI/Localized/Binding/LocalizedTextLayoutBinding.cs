using ConditionalLog;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Monet5379
{
    [System.Serializable]
    public class LocalizedTextLayoutBinding
    {
        [FormerlySerializedAs("SizeToTextLenthX")]
        public bool SizeToTextLengthX;

        [FormerlySerializedAs("SizeToTextLenthY")]
        public bool SizeToTextLengthY;

        LayoutElement _layoutElement;

        public void Refresh(TextMeshProUGUI text, MonoBehaviour owner)
        {
            if (text == null)
            {
                return;
            }

            if (SizeToTextLengthX)
            {
                RefreshWidth(text, owner);
            }

            if (SizeToTextLengthY)
            {
                RefreshHeight(text, owner);
            }
        }

        void RefreshHeight(TextMeshProUGUI text, MonoBehaviour owner)
        {
            if (text.font == null)
            {
                GameLog.Warning(
                    GameLogTags.Font,
                    "[UILocalizedText] TextPro 또는 font가 null입니다. ({0})",
                    owner.GetHierarchyName());
                return;
            }

            _layoutElement ??= owner.GetComponent<LayoutElement>();
            if (_layoutElement != null)
            {
                _layoutElement.preferredHeight = text.preferredHeight;
            }
            else
            {
                text.rectTransform.sizeDelta = new Vector2(text.rectTransform.sizeDelta.x, text.preferredHeight);
            }
        }

        void RefreshWidth(TextMeshProUGUI text, MonoBehaviour owner)
        {
            if (text.font == null)
            {
                GameLog.Warning(
                    GameLogTags.Font,
                    "[UILocalizedText] TextPro 또는 font가 null입니다. ({0})",
                    owner.GetHierarchyName());
                return;
            }

            _layoutElement ??= owner.GetComponent<LayoutElement>();
            if (_layoutElement != null)
            {
                _layoutElement.preferredWidth = text.preferredWidth;
            }
            else
            {
                text.rectTransform.sizeDelta = new Vector2(text.preferredWidth, text.rectTransform.sizeDelta.y);
            }
        }
    }
}
