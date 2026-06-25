using Code.Block.Blocks;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Code.Block
{
    public class PaletteBlock : MonoBehaviour, IBeginDragHandler, IDragHandler
    {
        [SerializeField] private GameObject blockPrefab;
        private GameObject _draggedBlock;

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (ExecutionState.IsRunning) return;

            _draggedBlock = Instantiate(blockPrefab, AbstractBlock.WorkSpaceContent);

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                AbstractBlock.WorkSpaceContent,
                eventData.position,
                eventData.pressEventCamera,
                out Vector2 localPoint
            );
            _draggedBlock.GetComponent<RectTransform>().anchoredPosition = localPoint;

            ExecuteEvents.Execute(_draggedBlock, eventData, ExecuteEvents.beginDragHandler);
            eventData.pointerDrag = _draggedBlock;
        }

        public void OnDrag(PointerEventData eventData)
        {
            
        }
    }
}