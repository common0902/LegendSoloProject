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

        // 외부(ShadowPreview 등)에서 innerContentRect 참조용
        public RectTransform InnerContentRect => innerContentRect;

        /// <summary>
        /// 이 connector에 블록이 연결될 때 들어갈 부모 트랜스폼.
        /// </summary>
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

        /// <summary>
        /// 이 connector(Bottom)에 block을 연결했을 때 block 루트가 놓일 최종 월드 위치.
        /// 실제 연결 결과(일반 블록=오프셋 0, ConditionBlock 아래=+BottomSnapOffset)와 일치.
        /// 섀도우가 이 값을 그대로 써서 시각/실제가 어긋나지 않게 함.
        /// Inner/Else는 VLG가 배치하므로 여기서 계산하지 않음(ShadowPreview가 별도 처리).
        /// </summary>
        public Vector3 GetSnapPosition(AbstractBlock block)
        {
            Vector3 offset = block.topConnector.transform.position - block.transform.position;
            Vector3 pos = transform.position - offset;

            if (connectorType == ConnectorTypeEnum.Bottom)
            {
                AbstractBlock parentBlock = GetComponentInParent<AbstractBlock>();
                if (parentBlock is ConditionBlock cb)
                    pos.y += cb.BottomSnapOffset; // ConditionBlock 아래 블록만 보정(+18 등)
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

            // connector 위치에 스냅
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