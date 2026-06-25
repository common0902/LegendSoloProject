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
    [SerializeField] private Transform cameraTarget;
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

        mapService.Setup(level);            
        gameManager.SetLevel(level);        
        if (paletteFilter != null) paletteFilter.ApplyFilter(level);
        player.ResetPlayer(level.StartPos, level.StartDir); 
        cameraOrbit?.EndCinematic();
        MoveCameraToCenter(level);       
        GameEvents.LevelLoaded(level); 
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
        gameManager.SetLevel(level);
    }

    private void ClearWorkspaceBlocks()
    {
        RectTransform content = AbstractBlock.WorkSpaceContent;
        if (content == null) return;

        var toDelete = new List<GameObject>();
        StartBlock start = null;

        foreach (Transform child in content)
        {
            var block = child.GetComponent<AbstractBlock>();
            if (block is StartBlock sb)
            {
                start = sb;          continue;
            }
            toDelete.Add(child.gameObject);
        }

        foreach (var go in toDelete)
            Destroy(go);

        if (start != null)
        {
            if (start.nextBlock != null)
            {
                Destroy(start.nextBlock.gameObject); 
                start.nextBlock = null;
            }
            if (start.bottomConnector != null)
            {
                start.bottomConnector.isConnected = false;
                start.bottomConnector.connectedBlock = null;
            }
        }

        Code.Manager.BlockSelection.Deselect();
    }

    public void RetryLevel() => LoadLevelWithTransition(_currentIndex);
}