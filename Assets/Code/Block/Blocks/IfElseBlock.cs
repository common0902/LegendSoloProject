using System.Collections;
using Code.Player;
using UnityEngine;
using UnityEngine.UI;
namespace Code.Block.Blocks
{
    public class IfElseBlock : ConditionBlock
    {
        [SerializeField] private RectTransform elseContentRect;
        [SerializeField] private float _elseMiddleHeight = 50f; // ElseMiddle 높이
        [SerializeField] private float _selfHeightOffset = 0f;

        public RectTransform ElseContentRect => elseContentRect;
        public override void RebuildImmediateForPreview()
        {
            LayoutElement leThen = innerContentRect.GetComponent<LayoutElement>();
            if (leThen != null) leThen.preferredHeight = _minInnerHeight;
            LayoutElement leElse = elseContentRect.GetComponent<LayoutElement>();
            if (leElse != null) leElse.preferredHeight = _minInnerHeight;

            float innerChain = CalculateChainHeight(innerBlock);
            float innerFinal = Mathf.Max(innerChain + previewInnerHeight + _innerPadding, _minInnerHeight);

            float elseChain = CalculateChainHeight(elseBlock);
            float elseFinal = Mathf.Max(elseChain + previewElseHeight + _innerPadding, _minInnerHeight);

            LayoutRebuilder.ForceRebuildLayoutImmediate(_rectTransform);
            innerContentRect.sizeDelta = new Vector2(innerContentRect.sizeDelta.x, innerFinal);
            if (leThen != null) leThen.preferredHeight = innerFinal;
            elseContentRect.sizeDelta = new Vector2(elseContentRect.sizeDelta.x, elseFinal);
            if (leElse != null) leElse.preferredHeight = elseFinal;
            LayoutRebuilder.ForceRebuildLayoutImmediate(_rectTransform);
        }
        public override float GetSelfHeight()
        {
            float thenHeight = innerContentRect != null ? innerContentRect.sizeDelta.y : _minInnerHeight;
            float elseHeight = elseContentRect != null ? elseContentRect.sizeDelta.y : _minInnerHeight;
            return _headerHeight + thenHeight + _elseMiddleHeight + elseHeight + _footerHeight + _selfHeightOffset;
        }
        public override IEnumerator Execute(PlayerController player, PlayerTileChecker tileChecker)
        {
            if (EvaluateCondition(tileChecker))
                yield return StartCoroutine(ExecuteBlocks(innerBlock, player, tileChecker));
            else
                yield return StartCoroutine(ExecuteBlocks(elseBlock, player, tileChecker));
        }
    }
}