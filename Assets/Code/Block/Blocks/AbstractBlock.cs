using Code.Player;
using Coffee.UIEffects;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
namespace Code.Block.Blocks
{
    public abstract class AbstractBlock : MonoBehaviour
    {
        [SerializeField] public BlockConnector topConnector;
        [SerializeField] public BlockConnector bottomConnector;
        [SerializeField] public BlockConnector innerConnector;
        [SerializeField] public BlockConnector elseConnector;
        public AbstractBlock nextBlock;
        public AbstractBlock innerBlock;
        public AbstractBlock elseBlock;
        private static bool _isRebuildingTree = false;
        public static RectTransform WorkSpaceContent;

        [SerializeField] private UIEffect highlightEffect;
        [SerializeField] private float highlightIntensity = 1f;
        [SerializeField] private float highlightShadowFade = 0.8f;

        [Header("실패 강조")]
        [SerializeField] private float failToneIntensity = 1f;
        [SerializeField] private float failShakeAngle = 6f;
        [SerializeField] private float failPunchScale = 1.15f;
        [SerializeField] private float failShakeDuration = 0.35f;

        public abstract IEnumerator Execute(PlayerController player, PlayerTileChecker tileChecker);

        public void SetFailHighlight(bool on)
        {
            if (highlightEffect != null)
                highlightEffect.toneIntensity = on ? failToneIntensity : 0f;
            if (on) StartCoroutine(FailPunch());
        }

        private IEnumerator FailPunch()
        {
            RectTransform rt = GetComponent<RectTransform>();
            Vector3 baseScale = rt.localScale;
            Quaternion baseRot = rt.localRotation;
            float t = 0f;
            while (t < failShakeDuration)
            {
                t += Time.unscaledDeltaTime;
                float damper = 1f - (t / failShakeDuration);
                float angle = Mathf.Sin(t * 50f) * failShakeAngle * damper;
                rt.localRotation = baseRot * Quaternion.Euler(0f, 0f, angle);
                float s = 1f + (failPunchScale - 1f) * damper;
                rt.localScale = baseScale * s;
                yield return null;
            }
            rt.localScale = baseScale;
            rt.localRotation = baseRot;
        }

        public void SetHighlight(bool on)
        {
            if (highlightEffect == null) return;
            highlightEffect.colorIntensity = on ? highlightIntensity : 0f;
            highlightEffect.shadowFade = on ? highlightShadowFade : 0f;
        }

        public void Disconnect()
        {
            if (transform.parent == null) return;
            AbstractBlock parentBlock = transform.parent.GetComponent<AbstractBlock>()
                                     ?? transform.parent.GetComponentInParent<AbstractBlock>();
            if (parentBlock == null) return;
            if (parentBlock.nextBlock == this)
            {
                parentBlock.nextBlock = null;
                parentBlock.bottomConnector.isConnected = false;
                parentBlock.bottomConnector.connectedBlock = null;
                parentBlock.NotifyParentToUpdateSize();
            }
            else if (parentBlock.innerBlock == this)
            {
                parentBlock.innerBlock = null;
                parentBlock.innerConnector.isConnected = false;
                parentBlock.innerConnector.connectedBlock = null;
                parentBlock.NotifyParentToUpdateSize();
            }
            else if (parentBlock.elseBlock == this)
            {
                parentBlock.elseBlock = null;
                parentBlock.elseConnector.isConnected = false;
                parentBlock.elseConnector.connectedBlock = null;
                parentBlock.NotifyParentToUpdateSize();
            }
            transform.SetParent(WorkSpaceContent, worldPositionStays: true);
            LayoutElement le = GetComponent<LayoutElement>();
            if (le != null) le.ignoreLayout = false;
        }
        public virtual void UpdateSize()
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());
        }
        public void NotifyParentToUpdateSize()
        {
            if (_isRebuildingTree) return;  // 이미 트리 재빌드 중이면 무시
            AbstractBlock root = this;
            AbstractBlock p = transform.parent?.GetComponentInParent<AbstractBlock>();
            while (p != null)
            {
                root = p;
                p = p.transform.parent?.GetComponentInParent<AbstractBlock>();
            }
            root.StartCoroutine(RebuildTreeRoutineWrapper(root));
        }
        private IEnumerator RebuildTreeRoutineWrapper(AbstractBlock root)
        {
            _isRebuildingTree = true;
            AbstractBlock current = root;
            while (current != null)
            {
                yield return root.StartCoroutine(RebuildTreeRoutine(current));
                current = current.nextBlock;
            }
            _isRebuildingTree = false;
        }
        private IEnumerator RebuildTreeRoutine(AbstractBlock block)
        {
            AbstractBlock innerCurrent = block.innerBlock;
            while (innerCurrent != null)
            {
                yield return block.StartCoroutine(RebuildTreeRoutine(innerCurrent));
                innerCurrent = innerCurrent.nextBlock;
            }
            AbstractBlock elseCurrent = block.elseBlock;
            while (elseCurrent != null)
            {
                yield return block.StartCoroutine(RebuildTreeRoutine(elseCurrent));
                elseCurrent = elseCurrent.nextBlock;
            }
            if (block is ConditionBlock cb)
                yield return block.StartCoroutine(cb.RebuildNextFrame());
        }

        public void DestroySelf()
        {
            if (this is StartBlock) return;
            Disconnect();
            StartCoroutine(ShrinkAndDestroy());
        }

        private IEnumerator ShrinkAndDestroy()
        {
            CanvasGroup cg = GetComponent<CanvasGroup>();
            if (cg != null) cg.blocksRaycasts = false;
            RectTransform rt = GetComponent<RectTransform>();

            Vector3 startScale = rt.localScale;
            float duration = 0.15f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / duration;
                rt.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
                if (cg != null) cg.alpha = Mathf.Lerp(1f, 0f, t);
                yield return null;
            }
            Destroy(gameObject);
        }

        public static void ResetRebuildFlag() => _isRebuildingTree = false;
    }
}