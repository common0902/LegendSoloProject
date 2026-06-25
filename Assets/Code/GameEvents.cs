using Code.Player;
using System;
using UnityEngine;

public static class GameEvents
{
    public static event Action<MoveResult> OnMoveResult;
    public static event Action OnStarPicked;   
    public static event Action OnEnemyKilled; 
    public static event Action OnGoalReached;
    public static event Action<int> OnExecutionFinished;
    public static event Action<int> OnGameSuccess;
    public static event Action OnResetRequested;

    public static event Action<MoveInfo> OnPlayerMoved;
    public static event Action<Vector2Int> OnStarPickedAt;
    public static event Action<Vector2Int> OnEnemyKilledAt;
    public static event Action OnRewindComplete;
    public static event Action<bool> OnPlayerTurned; 
    public static event Action OnFailAnimReady;
    public static event Action<FailReason> OnGameFail;

    public static event Action<LevelDataSO> OnLevelLoaded;
    // 블록 뗌/붙임 (같은 클립)
    public static event Action OnBlockMoved;
    public static event Action OnExecutionStarted;
    public static event Action OnExecutionStopped;
    public static void ExecutionStarted() => OnExecutionStarted?.Invoke();
    public static void ExecutionStopped() => OnExecutionStopped?.Invoke();
    public static void BlockMoved() => OnBlockMoved?.Invoke();
    public static event Action OnPlayerAttacked;
    public static void PlayerAttacked() => OnPlayerAttacked?.Invoke();

    // ResultPanel 별 하나씩 등장
    public static event Action<int> OnResultStarShown;
    public static void ResultStarShown(int index) => OnResultStarShown?.Invoke(index);
    public static void LevelLoaded(LevelDataSO level) => OnLevelLoaded?.Invoke(level);
    public static void GameFail(FailReason reason) => OnGameFail?.Invoke(reason);
    public static void FailAnimReady() => OnFailAnimReady?.Invoke();
    public static void PlayerTurned(bool wasLeft) => OnPlayerTurned?.Invoke(wasLeft);

    public static void MoveResult(MoveResult result) => OnMoveResult?.Invoke(result);
    public static void StarPicked() => OnStarPicked?.Invoke();
    public static void EnemyKilled() => OnEnemyKilled?.Invoke();
    public static void GoalReached() => OnGoalReached?.Invoke();
    public static void ExecutionFinished(int blockCount) => OnExecutionFinished?.Invoke(blockCount);
    public static void GameSuccess(int stars) => OnGameSuccess?.Invoke(stars);
    public static void ResetRequested() => OnResetRequested?.Invoke();
    public static void PlayerMoved(MoveInfo info) => OnPlayerMoved?.Invoke(info);
    public static void StarPickedAt(Vector2Int pos) => OnStarPickedAt?.Invoke(pos);
    public static void EnemyKilledAt(Vector2Int pos) => OnEnemyKilledAt?.Invoke(pos);
    public static void RewindComplete() => OnRewindComplete?.Invoke();
}