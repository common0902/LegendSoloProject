using Code.Block.Blocks;
using Code.Player;
using Player;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [Header("레벨 목록")]
    [SerializeField] private LevelDataSO[] levels;

    [Header("참조")]
    [SerializeField] private MapService mapService;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private PlayerController player;
    [SerializeField] private Transform cameraTarget;   // CameraOrbit의 target
    [SerializeField] private PaletteFilter paletteFilter;

    [Header("타일 크기")]
    [SerializeField] private float tileSize = 2f;

    [SerializeField] private CameraOrbit cameraOrbit;

    private int _currentIndex = 0;

    public LevelDataSO CurrentLevel => levels[_currentIndex];
    public bool HasNextLevel => _currentIndex + 1 < levels.Length;

    private void Start()
    {
        LoadLevel(_currentIndex);
    }

    // 레벨 로드 총괄: 맵 → 게임매니저 → 플레이어 → 카메라 순서 보장
    public void LoadLevel(int index)
    {
        if (index < 0 || index >= levels.Length)
        {
            Debug.LogWarning($"[LevelManager] 잘못된 레벨 인덱스: {index}");
            return;
        }

        _currentIndex = index;
        LevelDataSO level = levels[_currentIndex];

        Code.Block.ExecutionState.Stop();

        ClearWorkspaceBlocks();

        mapService.Setup(level);              // 1. 맵 생성
        gameManager.SetLevel(level);          // 2. 별 평가 기준 전달
        if (paletteFilter != null) paletteFilter.ApplyFilter(level);
        player.ResetPlayer(level.StartPos, level.StartDir);  // 3. 플레이어 배치
        cameraOrbit?.EndCinematic();
        MoveCameraToCenter(level);            // 4. 카메라 중앙
        GameEvents.LevelLoaded(level);  // 4. 카메라 중앙
    }

    private void MoveCameraToCenter(LevelDataSO level)
    {
        if (cameraTarget == null) return;
        float cx = (level.Width - 1) * tileSize * 0.5f;
        float cz = (level.Height - 1) * tileSize * 0.5f;
        cameraTarget.position = new Vector3(cx, 0f, cz);
    }

    private void OnAllLevelsCleared()
    {
        Application.Quit();
    }

    public void LoadLevelWithTransition(int index)
    {
        if (StarTransition.Instance != null)
            StarTransition.Instance.PlayTransition(midAction: () => LoadLevel(index));
        else
            LoadLevel(index);
    }

    public void NextLevel()
    {
        if (HasNextLevel) LoadLevelWithTransition(_currentIndex + 1);
        else OnAllLevelsCleared();
    }

    public void ResetCurrentImmediate()
    {
        Code.Block.ExecutionState.Stop();
        Time.timeScale = 1f;
        Code.Manager.BlockHighlighter.Clear();
        Code.Manager.BlockHighlighter.ClearFailed();
        Code.Block.Blocks.AbstractBlock.ResetRebuildFlag();

        mapService.ResetMap();
        LevelDataSO level = CurrentLevel;
        player.ResetPlayer(level.StartPos, level.StartDir);
        gameManager.SetLevel(level); // RetryLevel과 동일하게 별 평가/상태 재설정
    }

    private void ClearWorkspaceBlocks()
    {
        RectTransform content = Code.Block.Blocks.AbstractBlock.WorkSpaceContent;
        if (content == null) return;

        var toDelete = new List<GameObject>();
        StartBlock start = null;

        // 직계 자식 순회 (체인은 자식의 자식이라 같이 딸려 지워짐)
        foreach (Transform child in content)
        {
            var block = child.GetComponent<Code.Block.Blocks.AbstractBlock>();
            if (block is StartBlock sb)
            {
                start = sb;          // Start는 남김
                continue;
            }
            toDelete.Add(child.gameObject);
        }

        foreach (var go in toDelete)
            Destroy(go);

        // Start에 붙어 있던 체인 연결 해제 + 그 체인도 제거
        if (start != null)
        {
            if (start.nextBlock != null)
            {
                Destroy(start.nextBlock.gameObject); // 체인 루트만 지우면 자식들 통째로
                start.nextBlock = null;
            }
            if (start.bottomConnector != null)
            {
                start.bottomConnector.isConnected = false;
                start.bottomConnector.connectedBlock = null;
            }
        }

        // 편집 선택/클립보드 잔상 정리
        Code.Manager.BlockSelection.Deselect();
    }

    public void RetryLevel() => LoadLevelWithTransition(_currentIndex);
}