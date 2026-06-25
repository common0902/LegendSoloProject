using Code.Block.Blocks;
using Code.Manager;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Code.Block
{
    [RequireComponent(typeof(AbstractBlock))]
    public class BlockSelectable : MonoBehaviour, IPointerClickHandler
    {
        private AbstractBlock _block;
        private void Awake() => _block = GetComponent<AbstractBlock>();

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            if (ExecutionState.IsRunning) return;
            if (BlockDrag.IsClickSuppressed()) return; // 드래그 끝나고 뒤따라오는 클릭 무시
            BlockSelection.Select(_block);
        }
    }
}