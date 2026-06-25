using Code.Manager;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Code.Block
{
    public class WorkspaceDeselectCatcher : MonoBehaviour, IPointerClickHandler
    {
        public void OnPointerClick(PointerEventData eventData)
        {
            Debug.Log($"[Select] 클릭 들어옴 button={eventData.button} suppressed={BlockDrag.IsClickSuppressed()}");
            if (eventData.button != PointerEventData.InputButton.Left) return;
            BlockSelection.Deselect();
        }
    }
}