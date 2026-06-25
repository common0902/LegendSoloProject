using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Code.Player;

namespace Code.Block.Blocks
{
    public abstract class CShapeBlock : ConditionBlock
    {
        [SerializeField] protected RectTransform headerRect;
        [SerializeField] protected RectTransform innerContentRect;
        [SerializeField] protected RectTransform footerRect;

        private RectTransform _rectTransform;

        protected override void Awake()
        {
            base.Awake();
            _rectTransform = GetComponent<RectTransform>();
        }

        public override void UpdateSize()
        {
            StartCoroutine(RebuildNextFrame());
        }

        protected virtual IEnumerator RebuildNextFrame()
        {
            yield return null;
            LayoutRebuilder.ForceRebuildLayoutImmediate(innerContentRect);
            yield return null;

            float headerH = headerRect.rect.height;
            float innerH = innerContentRect.rect.height;
            float footerH = footerRect.rect.height;

            innerContentRect.anchoredPosition = new Vector2(
                innerContentRect.anchoredPosition.x, -headerH);

            footerRect.anchoredPosition = new Vector2(
                footerRect.anchoredPosition.x, -(headerH + innerH));

            _rectTransform.sizeDelta = new Vector2(
                _rectTransform.sizeDelta.x, headerH + innerH + footerH);
        }
    }
}