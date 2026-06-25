using Code.Manager;
using Code.Player;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Code.Block.Blocks
{
    public abstract class ConditionBlock : AbstractBlock
    {
        public ConditionType conditionType;

        [SerializeField] protected TMP_Dropdown conditionDropdown;
        [SerializeField] protected RectTransform innerContentRect;

        [Header("크기 설정")]
        [SerializeField] protected float _minInnerHeight = 60f;
        [SerializeField] protected float _headerHeight = 52f;      // Header 높이
        [SerializeField] protected float _footerHeight = 38f;      // Footer 높이
        [SerializeField] protected float _innerPadding = 15f;      // inner에 블록 있을 때 추가 여유값
        [SerializeField] protected float _connectorOverlap = 20f;  // ConditionBlock 끼리 연결 시 겹침
        [SerializeField] protected float _normalOverlap = 18f;     // 일반 블록 끼리 연결 시 겹침
        [SerializeField] protected float _bottomSnapOffset = 18f;  // 아래 블록 연결 시 위치 보정

        protected RectTransform _rectTransform;

        public virtual float ConnectorOverlap => _connectorOverlap;
        public float NormalOverlap => _normalOverlap;
        public float BottomSnapOffset => _bottomSnapOffset;

        // 섀도우 미리보기 시 inner를 임시로 여는 높이. 실제 데이터(innerBlock)는 안 건드림.
        // 런타임 전용이라 직렬화 안 함.
        [System.NonSerialized] public float previewInnerHeight = 0f;
        [System.NonSerialized] public float previewElseHeight = 0f;
        public RectTransform InnerContentRect => innerContentRect;
        protected virtual void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            SetupConditionDropdown();
            conditionDropdown.onValueChanged.AddListener(OnConditionChanged);
            OnConditionChanged(0);
        }

        private void Update()
        {
            conditionDropdown.interactable = !ExecutionState.IsRunning;
        }

        private void DisableDropdown() => conditionDropdown.interactable = false;
        private void EnableDropdown() => conditionDropdown.interactable = true;
        private void SetupConditionDropdown()
        {
            conditionDropdown.ClearOptions();
            conditionDropdown.AddOptions(GetConditionOptions());
        }

        protected virtual List<string> GetConditionOptions()
        {
            return new List<string>
            {
                "앞에 길이 없는가?",
                "앞에 벽이 있는가?",
                "현재 칸에 별이 있는가?",
                "앞에 몬스터가 있는가?"
            };
        }

        protected virtual void OnConditionChanged(int index)
        {
            conditionType = index switch
            {
                0 => ConditionType.FrontNoFloor,
                1 => ConditionType.FrontWall,
                2 => ConditionType.CurrentStar,
                3 => ConditionType.EnemyAhead,
                _ => ConditionType.None
            };
        }

        protected bool EvaluateCondition(PlayerTileChecker tileChecker)
            => tileChecker.CheckCondition(conditionType);

        protected IEnumerator ExecuteBlocks(AbstractBlock start, PlayerController player, PlayerTileChecker tileChecker)
        {
            AbstractBlock current = start;
            while (current != null && !ExecutionState.IsStopped) 
            {
                BlockHighlighter.SetActive(current);
                yield return StartCoroutine(current.Execute(player, tileChecker));
                if (ExecutionState.IsStopped) yield break;         
                yield return new WaitForSeconds(0.2f);
                current = current.nextBlock;
            }
        }


        public override void UpdateSize()
        {
            StartCoroutine(RebuildNextFrame());
        }

        public virtual IEnumerator RebuildNextFrame()
        {
            yield return null;
            RebuildImmediate();
        }

        public virtual void RebuildImmediate()
        {
            LayoutElement leReset = innerContentRect.GetComponent<LayoutElement>();
            if (leReset != null) leReset.preferredHeight = _minInnerHeight;

            float chainHeight = CalculateChainHeight(innerBlock);
            float finalHeight = Mathf.Max(chainHeight + previewInnerHeight + _innerPadding, _minInnerHeight);

            LayoutRebuilder.ForceRebuildLayoutImmediate(_rectTransform);
            innerContentRect.sizeDelta = new Vector2(innerContentRect.sizeDelta.x, finalHeight);
            if (leReset != null) leReset.preferredHeight = finalHeight;
            LayoutRebuilder.ForceRebuildLayoutImmediate(_rectTransform);

            RepositionNextBlock();
        }

        public virtual void RebuildImmediateForPreview()
        {
            LayoutElement leReset = innerContentRect.GetComponent<LayoutElement>();
            if (leReset != null) leReset.preferredHeight = _minInnerHeight;

            float chainHeight = CalculateChainHeight(innerBlock);
            float finalHeight = Mathf.Max(chainHeight + previewInnerHeight + _innerPadding, _minInnerHeight);

            LayoutRebuilder.ForceRebuildLayoutImmediate(_rectTransform);
            innerContentRect.sizeDelta = new Vector2(innerContentRect.sizeDelta.x, finalHeight);
            if (leReset != null) leReset.preferredHeight = finalHeight;
            LayoutRebuilder.ForceRebuildLayoutImmediate(_rectTransform);
            // RepositionNextBlock 없음 — connector 위치 안 바꿈
        }

        protected float CalculateChainHeight(AbstractBlock start)
        {
            if (start == null) return 0f;
            float total = 0f;
            AbstractBlock current = start;
            bool isFirst = true;
            while (current != null)
            {
                if (current is ConditionBlock condBlock)
                {
                    total += isFirst
                        ? condBlock.GetSelfHeight()
                        : condBlock.GetSelfHeight() - condBlock.ConnectorOverlap;
                }
                else
                {
                    LayoutElement le = current.GetComponent<LayoutElement>();
                    float h = (le != null && le.preferredHeight > 0f) ? le.preferredHeight : 100f;
                    total += isFirst ? h : h - _normalOverlap;
                }
                isFirst = false;
                current = current.nextBlock;
            }
            return total;
        }

        public virtual float GetSelfHeight()
        {
            float innerHeight = innerContentRect != null ? innerContentRect.sizeDelta.y : _minInnerHeight;
            return _headerHeight + innerHeight + _footerHeight;
        }

        protected void RepositionNextBlock()
        {
            if (nextBlock == null || bottomConnector == null || nextBlock.topConnector == null) return;
            Vector3 offset = nextBlock.topConnector.transform.position - nextBlock.transform.position;
            Vector3 target = bottomConnector.transform.position - offset;
            target.y += _bottomSnapOffset;
            nextBlock.transform.position = target;
        }
        public void ResyncCondition()
        {
            OnConditionChanged(conditionDropdown.value);
            conditionDropdown.RefreshShownValue();
        }
    }
}