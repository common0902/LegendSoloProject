using Code.Block.Blocks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Code.Block
{
    public enum ConnectorTypeEnum
    {
        Top,
        Bottom,
        Inner,
        Else
    }

    public class BlockConnector : MonoBehaviour
    {
        [SerializeField] public ConnectorTypeEnum connectorType;
        [SerializeField] private RectTransform innerContentRect;

        public bool isConnected = false;
        public AbstractBlock connectedBlock;

        public RectTransform InnerContentRect => innerContentRect;

        public Transform GetTargetParent()
        {
            AbstractBlock parentBlock = GetComponentInParent<AbstractBlock>();
            if (parentBlock == null) return null;

            switch (connectorType)
            {
                case ConnectorTypeEnum.Inner:
                case ConnectorTypeEnum.Else:
                    return innerContentRect != null ? innerContentRect : parentBlock.transform;
                default: // Bottom
                    return parentBlock.transform;
            }
        }

        public Vector3 GetSnapPosition(AbstractBlock block)
        {
            Vector3 offset = block.topConnector.transform.position - block.transform.position;
            Vector3 pos = transform.position - offset;

            if (connectorType == ConnectorTypeEnum.Bottom)
            {
                AbstractBlock parentBlock = GetComponentInParent<AbstractBlock>();
                if (parentBlock is ConditionBlock cb)
                    pos.y += cb.BottomSnapOffset; 
            }
            return pos;
        }
        public void Connect(AbstractBlock draggedBlock)
        {
            if (isConnected) return;
            if (connectorType == ConnectorTypeEnum.Top) return;
            if (draggedBlock == null) return;

            AbstractBlock parentBlock = GetComponentInParent<AbstractBlock>();
            if (parentBlock == null) return;

            Vector3 offset = draggedBlock.topConnector.transform.position
                           - draggedBlock.transform.position;
            draggedBlock.transform.position = transform.position - offset;

            switch (connectorType)
            {
                case ConnectorTypeEnum.Bottom:
                    draggedBlock.transform.SetParent(parentBlock.transform, worldPositionStays: true);
                    parentBlock.nextBlock = draggedBlock;
                    isConnected = true;
                    connectedBlock = draggedBlock;
                    if (parentBlock is ConditionBlock)
                    {
                        LayoutElement le = draggedBlock.GetComponent<LayoutElement>();
                        if (le == null) le = draggedBlock.gameObject.AddComponent<LayoutElement>();
                        le.ignoreLayout = true;
                    }
                    draggedBlock.NotifyParentToUpdateSize();
                    return;

                case ConnectorTypeEnum.Inner:
                    draggedBlock.transform.SetParent(
                        innerContentRect != null ? innerContentRect : parentBlock.transform,
                        worldPositionStays: true);
                    parentBlock.innerBlock = draggedBlock;
                    break;

                case ConnectorTypeEnum.Else:
                    draggedBlock.transform.SetParent(
                        innerContentRect != null ? innerContentRect : parentBlock.transform,
                        worldPositionStays: true);
                    parentBlock.elseBlock = draggedBlock;
                    break;
            }

            isConnected = true;
            connectedBlock = draggedBlock;
            draggedBlock.NotifyParentToUpdateSize();
        }
    }
}