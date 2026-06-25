using System.Collections.Generic;
using Code.Block.Blocks;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Code.Block
{
    public class ShadowPreview : MonoBehaviour
    {
        public static ShadowPreview Instance { get; private set; }

        [Header("감지 설정")]
        [SerializeField] private float _snapThreshold = 50f;   // 스냅 감지 거리(px)
        [SerializeField] private float _stickyBonus = 20f;     // 현재 미리보기 가산점(깜빡임 방지)

        [Header("섀도우 외형")]
        [SerializeField] private float _shadowAlpha = 0.5f;
        [SerializeField] private Color _shadowTint = new Color(0.6f, 0.6f, 0.6f, 1f);

        private GameObject _shadowInstance;
        private AbstractBlock _shadowBlock;          // 섀도우 루트의 AbstractBlock (위치 계산용)
        private AbstractBlock _draggedBlock;
        private BlockConnector _currentTarget;
        private float _shadowHeight;                 // 맨 위 블록 높이 (= 바깥 블록을 열 양)
        private ConditionBlock _expandedBlock;       // 현재 임시로 늘려둔 바깥 ConditionBlock


        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        // ───────── 외부 호출 (BlockDrag) ─────────

        public void BeginPreview(AbstractBlock draggedBlock)
        {
            _draggedBlock = draggedBlock;
            _currentTarget = null;
            _expandedBlock = null;
            CreateShadow(draggedBlock);
            HideShadow();
        }

        public void UpdatePreview()
        {
            if (_draggedBlock == null || _draggedBlock.topConnector == null) return;


            BlockConnector best = FindBestTarget();

            // 타겟이 바뀔 때만 확장 갱신 (매 프레임 재빌드 방지)
            if (best != _currentTarget)
            {
                ResetExpansion();
                _currentTarget = best;
                if (best != null)
                    ApplyExpansion(best);
            }



            if (best == null)
            {
                HideShadow();
                return;
            }

            ShowShadowAt(best);                         // 위치는 매 프레임 갱신 (가벼움)
        }

        public BlockConnector EndPreview()
        {
            BlockConnector target = _currentTarget;

            // 미리보기 확장 해제. 같은 블록 inner에 실제로 연결되면 Connect가 진짜 크기로
            // 재빌드하므로 여기선 재빌드 생략(깜빡임 방지). 그 외엔 줄여줌.
            if (_expandedBlock != null)
            {
                _expandedBlock.previewInnerHeight = 0f;
                _expandedBlock.previewElseHeight = 0f;
                bool willConnectHere = target != null
                    && target.GetComponentInParent<ConditionBlock>() == _expandedBlock;
                if (!willConnectHere) RebuildTreeImmediateFrom(_expandedBlock);
                _expandedBlock = null;
            }

            DestroyShadow();
            _draggedBlock = null;
            _currentTarget = null;
            return target;
        }

        // ───────── 감지 ─────────

        private BlockConnector FindBestTarget()
        {
            Vector3 dragTop = _draggedBlock.topConnector.transform.position;

            BlockConnector[] all = FindObjectsByType<BlockConnector>(FindObjectsSortMode.None);
            BlockConnector best = null;
            float bestDist = _snapThreshold;

            foreach (BlockConnector conn in all)
            {
                if (conn.connectorType == ConnectorTypeEnum.Top) continue;                  // top끼리는 안 붙음
                if (conn.isConnected) continue;                                             // 이미 찬 곳 제외
                if (conn.GetComponentInParent<AbstractBlock>() == _draggedBlock) continue;  // 자기 자신 제외
                if (_shadowInstance != null
                    && conn.transform.IsChildOf(_shadowInstance.transform)) continue;       // 섀도우 제외

                float dist = Vector3.Distance(dragTop, conn.transform.position);

                if (conn == _currentTarget) dist -= _stickyBonus;                           
                if (dist < bestDist) { bestDist = dist; best = conn; }
            }

            return best;
        }

        private void ApplyExpansion(BlockConnector target)
        {
            ConditionBlock cb = ResolveExpandTarget(target);
            if (cb == null) return;

            float openHeight = _shadowHeight;
            if (target.connectorType == ConnectorTypeEnum.Bottom)
                openHeight -= GetShadowOverlap(cb);

            if (IsElseSlot(target, cb))
                cb.previewElseHeight = openHeight;
            else
                cb.previewInnerHeight = openHeight;

            RebuildTreeImmediateFrom(cb);
            _expandedBlock = cb;
        }

        private bool IsElseSlot(BlockConnector target, ConditionBlock cb)
        {
            if (target.connectorType == ConnectorTypeEnum.Else) return true;
            if (target.connectorType == ConnectorTypeEnum.Inner) return false;

            if (cb is IfElseBlock ie && ie.ElseContentRect != null)
            {
                AbstractBlock owner = target.GetComponentInParent<AbstractBlock>();
                if (owner != null && owner.transform.IsChildOf(ie.ElseContentRect))
                    return true;
            }
            return false;
        }

        private float GetShadowOverlap(ConditionBlock cb)
        {
            if (_draggedBlock is ConditionBlock dcb)
                return dcb.ConnectorOverlap;
            return cb.NormalOverlap;
        }

        private ConditionBlock ResolveExpandTarget(BlockConnector target)
        {
            if (IsInnerType(target.connectorType))
                return target.GetComponentInParent<ConditionBlock>();

            if (target.connectorType == ConnectorTypeEnum.Bottom)
            {
                AbstractBlock owner = target.GetComponentInParent<AbstractBlock>();
                if (owner == null) return null;

                ConditionBlock cb = owner.GetComponentInParent<ConditionBlock>();
                while (cb != null)
                {
                    bool inInner = cb.InnerContentRect != null && owner.transform.IsChildOf(cb.InnerContentRect);
                    bool inElse = cb is IfElseBlock ie
                        && ie.ElseContentRect != null
                        && owner.transform.IsChildOf(ie.ElseContentRect);
                    if (inInner || inElse)
                        return cb;

                    Transform p = cb.transform.parent;
                    cb = p != null ? p.GetComponentInParent<ConditionBlock>() : null;
                }
            }
            return null;
        }

        private void ResetExpansion()
        {
            if (_expandedBlock != null)
            {
                ConditionBlock cb = _expandedBlock;
                cb.previewInnerHeight = 0f;
                cb.previewElseHeight = 0f;
                _expandedBlock = null;
                RebuildTreeImmediateFrom(cb);
            }
        }
        private void RebuildTreeImmediateFrom(AbstractBlock anyBlock)
        {
            AbstractBlock root = GetRoot(anyBlock);
            AbstractBlock current = root;
            while (current != null) { RebuildBranchImmediate(current); current = current.nextBlock; }
        }

        private void RebuildBranchImmediate(AbstractBlock block)
        {
            AbstractBlock inner = block.innerBlock;
            while (inner != null) { RebuildBranchImmediate(inner); inner = inner.nextBlock; }
            AbstractBlock els = block.elseBlock;
            while (els != null) { RebuildBranchImmediate(els); els = els.nextBlock; }
            if (block is ConditionBlock cb) cb.RebuildImmediateForPreview();
        }

        private AbstractBlock GetRoot(AbstractBlock b)
        {
            AbstractBlock root = b;
            Transform pt = b.transform.parent;
            AbstractBlock p = pt != null ? pt.GetComponentInParent<AbstractBlock>() : null;
            while (p != null)
            {
                root = p;
                pt = p.transform.parent;
                p = pt != null ? pt.GetComponentInParent<AbstractBlock>() : null;
            }
            return root;
        }

        // ───────── 섀도우 생성 ─────────

        private void CreateShadow(AbstractBlock source)
        {
            DestroyShadow();

            _shadowInstance = Instantiate(source.gameObject, AbstractBlock.WorkSpaceContent);
            _shadowInstance.name = "ShadowPreview";
            _shadowBlock = _shadowInstance.GetComponent<AbstractBlock>();

            RemoveNextChain(_shadowInstance);   // 맨 위 블록만 남김 (next 체인 제거)
            DisableScripts(_shadowInstance);
            ApplyShadowVisual(_shadowInstance);

            CanvasGroup cg = _shadowInstance.GetComponent<CanvasGroup>();
            if (cg == null) cg = _shadowInstance.AddComponent<CanvasGroup>();
            cg.blocksRaycasts = false;
            cg.interactable = false;
            cg.alpha = _shadowAlpha;

            _shadowHeight = MeasureHeight(_shadowInstance, source);
        }

        // nextBlock은 루트의 직속 자식(AbstractBlock). inner/else 내용물은 InnerContent 안
        // (더 깊은 곳)이라 여기서 안 지워짐 → 맨 위 블록 + 그 inner 내용물만 남음.
        private void RemoveNextChain(GameObject shadowRoot)
        {
            Transform root = shadowRoot.transform;
            List<GameObject> toRemove = new List<GameObject>();
            for (int i = 0; i < root.childCount; i++)
            {
                Transform child = root.GetChild(i);
                if (child.GetComponent<AbstractBlock>() != null)
                    toRemove.Add(child.gameObject);
            }
            // 클론이라 즉시 제거 안전. 직후 높이 측정을 정확히 하려고 DestroyImmediate 사용.
            foreach (GameObject go in toRemove)
                DestroyImmediate(go);
        }

        // 방법 A: 섀도우 복제본의 실제 렌더 높이 측정. 비정상이면 source 값으로 폴백.
        private float MeasureHeight(GameObject shadow, AbstractBlock source)
        {
            RectTransform rt = shadow.GetComponent<RectTransform>();
            LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
            float h = rt.rect.height;

            if (h <= 0f)
            {
                if (source is ConditionBlock cb) h = cb.GetSelfHeight();
                else
                {
                    LayoutElement le = source.GetComponent<LayoutElement>();
                    h = (le != null && le.preferredHeight > 0f) ? le.preferredHeight : 100f;
                }
            }
            return h;
        }

        private void DisableScripts(GameObject shadow)
        {
            foreach (var b in shadow.GetComponentsInChildren<AbstractBlock>(true)) b.enabled = false;
            foreach (var d in shadow.GetComponentsInChildren<BlockDrag>(true)) d.enabled = false;
            foreach (var c in shadow.GetComponentsInChildren<BlockConnector>(true)) c.enabled = false;
        }

        private void ApplyShadowVisual(GameObject shadow)
        {
            // 몸통 Image만 회색조 (알파 유지 → 투명한 드래그용/Raycast용은 계속 안 보임)
            foreach (Image img in shadow.GetComponentsInChildren<Image>(true))
            {
                float a = img.color.a;
                img.color = new Color(_shadowTint.r, _shadowTint.g, _shadowTint.b, a);
            }
            foreach (var dd in shadow.GetComponentsInChildren<TMP_Dropdown>(true))
                dd.gameObject.SetActive(false);
            foreach (var t in shadow.GetComponentsInChildren<TMP_Text>(true))
                t.gameObject.SetActive(false);
        }

        // ───────── 위치 ─────────

        private void ShowShadowAt(BlockConnector target)
        {
            if (_shadowInstance == null || _shadowBlock == null) return;
            _shadowInstance.SetActive(true);

            // 항상 워크스페이스 최상위에 독립 (실제 트리에 SetParent 안 함)
            if (_shadowInstance.transform.parent != AbstractBlock.WorkSpaceContent)
                _shadowInstance.transform.SetParent(AbstractBlock.WorkSpaceContent, worldPositionStays: true);

            if (target.connectorType == ConnectorTypeEnum.Bottom)
            {
                // 실제 연결과 같은 위치 (일반=오프셋0, ConditionBlock 아래=+오프셋)
                _shadowInstance.transform.position = target.GetSnapPosition(_shadowBlock);
            }
            else
            {
                PositionInInner(target); // Inner / Else
            }
        }

        // InnerContent 좌상단(Upper Left) + VLG padding 위치에 섀도우 좌상단을 정렬.
        // 확장은 아래로 열리므로 좌상단은 안 움직임 → 위치/확장 간 타이밍 의존 없음.
        private void PositionInInner(BlockConnector target)
        {
            RectTransform inner = target.InnerContentRect;
            if (inner == null) return;

            Vector3[] corners = new Vector3[4]; // [0]BL [1]TL [2]TR [3]BR
            inner.GetWorldCorners(corners);
            Vector3 topLeft = corners[1];

            float padLeft = 0f, padTop = 0f;
            VerticalLayoutGroup vlg = inner.GetComponent<VerticalLayoutGroup>();
            if (vlg != null) { padLeft = vlg.padding.left; padTop = vlg.padding.top; }

            float sx = inner.lossyScale.x;
            float sy = inner.lossyScale.y;
            Vector3 contentTopLeft = topLeft + new Vector3(padLeft * sx, -padTop * sy, 0f);

            RectTransform shadowRect = _shadowInstance.GetComponent<RectTransform>();
            Vector3[] sc = new Vector3[4];
            shadowRect.GetWorldCorners(sc);
            Vector3 shadowTopLeft = sc[1];

            shadowRect.position += (contentTopLeft - shadowTopLeft);
        }

        private bool IsInnerType(ConnectorTypeEnum t)
            => t == ConnectorTypeEnum.Inner || t == ConnectorTypeEnum.Else;

        private void HideShadow()
        {
            if (_shadowInstance != null) _shadowInstance.SetActive(false);
        }

        private void DestroyShadow()
        {
            if (_shadowInstance != null)
            {
                Destroy(_shadowInstance);
                _shadowInstance = null;
                _shadowBlock = null;
            }
        }
    }
}