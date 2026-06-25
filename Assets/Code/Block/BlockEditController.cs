using Code.Block.Blocks;
using Code.Manager;
using Input;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Code.Block
{
    public class BlockEditController : MonoBehaviour
    {
        [SerializeField] private GameInputSO input;
        [SerializeField] private RectTransform workspaceContent; // AbstractBlock.WorkSpaceContent와 동일

        private AbstractBlock _clipboard; // 비활성 깊은 복제본(스냅샷)

        private void OnEnable()
        {
            input.OnCopyPressed += Copy;
            input.OnPastePressed += Paste;
            input.OnDeletePressed += Delete;
        }

        private void OnDisable()
        {
            input.OnCopyPressed -= Copy;
            input.OnPastePressed -= Paste;
            input.OnDeletePressed -= Delete;
        }

        private void Copy()
        {
            Debug.Log($"[Copy] 키 들어옴 / 선택={BlockSelection.Current}");
            if (ExecutionState.IsRunning) return;
            AbstractBlock sel = BlockSelection.Current;
            if (sel == null || sel is StartBlock) return; // Start는 복사 금지

            if (_clipboard != null) Destroy(_clipboard.gameObject);

            // 선택 블록 + 아래 체인 통째 복제 → 비활성 스냅샷으로 보관
            GameObject copy = Instantiate(sel.gameObject, transform);
            copy.SetActive(false);
            _clipboard = copy.GetComponent<AbstractBlock>();
            DetachTop(_clipboard);
        }

        private void Paste()
        {
            Debug.Log($"[Paste] 키 들어옴 / 클립보드={_clipboard}");
            if (ExecutionState.IsRunning) return;
            if (_clipboard == null) return;

            GameObject obj = Instantiate(_clipboard.gameObject, workspaceContent);
            obj.SetActive(true);
            AbstractBlock block = obj.GetComponent<AbstractBlock>();
            DetachTop(block);

            // 마우스 위치에 배치 (Overlay라 카메라 null)
            Vector2 mouse = Mouse.current.position.ReadValue();
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                workspaceContent, mouse, null, out Vector2 local);
            obj.GetComponent<RectTransform>().anchoredPosition = local;

            // Awake가 조건을 0번으로 덮어쓰므로 드롭다운 값 기준 재동기화
            foreach (ConditionBlock cond in obj.GetComponentsInChildren<ConditionBlock>(true))
                cond.ResyncCondition();

            BlockSelection.Select(block); // 붙여넣은 블록을 선택 상태로
        }

        private void Delete()
        {
            if (ExecutionState.IsRunning) return;
            AbstractBlock sel = BlockSelection.Current;
            if (sel == null) return;
            BlockSelection.Deselect();
            sel.DestroySelf(); // Start 보호·Disconnect·축소·부모 크기 갱신 내부 처리
        }

        // 루트 클론의 '위에 연결돼 있던 흔적' 제거 → 자유 블록으로
        private void DetachTop(AbstractBlock block)
        {
            if (block.topConnector == null) return;
            block.topConnector.isConnected = false;
            block.topConnector.connectedBlock = null;
        }
    }
}