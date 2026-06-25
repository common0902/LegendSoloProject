using Code.Block.Blocks;
using Code.Manager;
using Coffee.UIEffects;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Code.Block
{
    public class BlockDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private float alphaValue = 0.6f;
        [SerializeField] private float dragShadowFade = 0.8f;

        private static int _suppressFrame = -1;
        public static bool IsClickSuppressed() => _suppressFrame == Time.frameCount;

        private AbstractBlock _block;
        private Canvas _canvas;
        private RectTransform _rectTransform;
        private CanvasGroup _canvasGroup;
        private UIEffect _uiEffect;

        private void Awake()
        {
            _block = GetComponent<AbstractBlock>();
            _canvas = GetComponentInParent<Canvas>();
            _rectTransform = GetComponent<RectTransform>();
            _canvasGroup = GetComponent<CanvasGroup>();
            _uiEffect = GetComponentInChildren<UIEffect>();
        }

        private void OnEnable()
        {
            if (_uiEffect != null) _uiEffect.shadowFade = 0f;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (ExecutionState.IsRunning) return;
            if (_block is StartBlock) return;
            if (eventData.button != PointerEventData.InputButton.Left) return;

            AbstractBlock.ResetRebuildFlag();
            transform.SetAsLastSibling();
            _canvasGroup.blocksRaycasts = false;
            _canvasGroup.alpha = alphaValue;
            _block.Disconnect();
            GameEvents.BlockMoved();
            if (_uiEffect != null) _uiEffect.shadowFade = dragShadowFade;

            if (TrashZone.Instance != null) TrashZone.Instance.Show();

            if (ShadowPreview.Instance != null)
                ShadowPreview.Instance.BeginPreview(_block);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (ExecutionState.IsRunning) return;
            if (_block is StartBlock) return;
            if (eventData.button != PointerEventData.InputButton.Left) return;

            _rectTransform.anchoredPosition += eventData.delta / _canvas.scaleFactor / AbstractBlock.WorkSpaceContent.localScale.x;
            if (ShadowPreview.Instance != null)
                ShadowPreview.Instance.UpdatePreview();
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (ExecutionState.IsRunning) return;
            _suppressFrame = Time.frameCount;
            if (_block is StartBlock) return;
            if (eventData.button != PointerEventData.InputButton.Left) return;

            _canvasGroup.blocksRaycasts = true;
            _canvasGroup.alpha = 1f;
            if (_uiEffect != null) _uiEffect.shadowFade = 0f;
            BlockSelection.Deselect();

            BlockConnector target = null;
            if (ShadowPreview.Instance != null)
                target = ShadowPreview.Instance.EndPreview();

            bool droppedOnTrash = TrashZone.Instance != null
                && TrashZone.Instance.IsPointerOver(eventData);

            if (TrashZone.Instance != null) TrashZone.Instance.Hide();

            if (droppedOnTrash)
            {
                _block.DestroySelf();
                return;
            }

            if (target != null)
            {
                target.Connect(_block);
                GameEvents.BlockMoved();
            }
        }
    }
}