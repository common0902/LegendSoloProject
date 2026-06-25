using Code.Block;
using Code.Player;
using Player;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private MapService mapService;
    [SerializeField] private PlayerController player;
    [SerializeField] private BlockExecutor blockExecutor;
    [SerializeField] private CameraOrbit cameraOrbit;

    private LevelDataSO _levelData;          // LevelManager가 주입
    private bool _isGameOver = false;

    // LevelManager가 레벨 로드 시 호출
    public void SetLevel(LevelDataSO level)
    {
        _levelData = level;
        _isGameOver = false;
    }

    private void OnEnable()
    {
        GameEvents.OnMoveResult += HandleMoveResult;
        GameEvents.OnGoalReached += HandleGoalReached;
        GameEvents.OnExecutionFinished += HandleExecutionFinished;
        GameEvents.OnRewindComplete += HandleRewindComplete;
    }
    private void OnDisable()
    {
        GameEvents.OnMoveResult -= HandleMoveResult;
        GameEvents.OnGoalReached -= HandleGoalReached;
        GameEvents.OnExecutionFinished -= HandleExecutionFinished;
        GameEvents.OnRewindComplete -= HandleRewindComplete;
    }

    private void HandleRewindComplete() => _isGameOver = false;

    private void HandleMoveResult(MoveResult result)
    {
        if (_isGameOver || result == MoveResult.Success) return;
        _isGameOver = true;
        GameEvents.GameFail(ToReason(result));
    }


    private void HandleGameFail()
    {
        GameEvents.FailAnimReady();
    }

    private void HandleGoalReached()
    {
        if (_isGameOver) return;
        _isGameOver = true;
        int stars = EvaluateStar(blockExecutor.ExecutedBlockCount);
        Debug.Log($"[성공] 골 도달! 별 {stars}개, 사용 블록 {blockExecutor.ExecutedBlockCount}개");

        mapService.RemoveGoalFlag();                       // 깃발 페이드아웃
        cameraOrbit.PlayGoalZoom(player.transform.position,// 플레이어로 줌인+회전
            () => GameEvents.GameSuccess(stars));          // 끝나면 결과창
    }

    private void HandleExecutionFinished(int blockCount)
    {
        if (_isGameOver) return;
        _isGameOver = true;
        GameEvents.GameFail(FailReason.NoGoal);
    }

    private FailReason ToReason(MoveResult r) => r switch
    {
        MoveResult.Fall => FailReason.Fall,
        MoveResult.HitEnemy => FailReason.Enemy,
        MoveResult.HitWall => FailReason.Wall,
        _ => FailReason.NoGoal
    };

    private int EvaluateStar(int blockCount)    
    {
        int count = 0;
        var conds = _levelData.StarConditions;
        if (conds != null)
            foreach (var c in conds)
                if (IsStarConditionMet(c, blockCount)) count++;
        return Mathf.Clamp(count, 1, 3);   // 골 도달 시 최소 1
    }
    private bool IsStarConditionMet(StarCondition c, int blockCount) => c.Type switch
    {
        StarConditionType.ReachGoal => true,                       // 이 핸들러는 골 도달 시에만 호출
        StarConditionType.CollectAllStars => !mapService.AnyStarRemaining(),
        StarConditionType.BlockCountUnder => blockCount <= c.Value,
        _ => false
    };


    public void ResetGame()  // 실행 전 리셋 용도
    {
        _isGameOver = false;
        mapService.ResetMap();
        player.ResetPlayer(_levelData.StartPos, _levelData.StartDir);
    }
}