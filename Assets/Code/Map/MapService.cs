using Code.Map;
using UnityEngine;

public class MapService : MonoBehaviour
{
    [SerializeField] private MapGenerator mapGenerator;
    private MapState _mapState;

    // LevelManager가 호출
    public void Setup(LevelDataSO levelData)
    {
        _mapState = new MapState(levelData);
        mapGenerator.GenerateMap(_mapState);
    }

    #region 타일 조회
    public TileTypeEnum GetTile(Vector2Int pos) => _mapState.GetTile(pos.x, pos.y);
    public bool IsWalkable(Vector2Int pos)
    {
        TileTypeEnum tile = _mapState.GetTile(pos.x, pos.y);
        return tile == TileTypeEnum.Floor
            || tile == TileTypeEnum.Goal
            || tile == TileTypeEnum.Star;
    }
    public bool IsWall(Vector2Int pos) => _mapState.GetTile(pos.x, pos.y) == TileTypeEnum.Wall;
    public bool IsStar(Vector2Int pos) => _mapState.GetTile(pos.x, pos.y) == TileTypeEnum.Star;
    public bool IsGoal(Vector2Int pos) => _mapState.GetTile(pos.x, pos.y) == TileTypeEnum.Goal;
    public bool IsEnemy(Vector2Int pos) => _mapState.GetTile(pos.x, pos.y) == TileTypeEnum.Enemy;
    #endregion

    #region 상태 변경
    public void PickStar(Vector2Int pos)
    {
        if (!IsStar(pos)) return;
        _mapState.SetTile(pos.x, pos.y, TileTypeEnum.Floor);
        mapGenerator.RuntimeCanRemove(pos);
    }
    public void KillEnemy(Vector2Int pos)
    {
        if (!IsEnemy(pos)) return;
        _mapState.SetTile(pos.x, pos.y, TileTypeEnum.Floor);
        mapGenerator.KillEnemy(pos);
    }
    public void ResetMap()
    {
        _mapState.Reset();
        mapGenerator.GenerateMap(_mapState);
    }
    #endregion

    public void RespawnStar(Vector2Int pos)
    {
        _mapState.SetTile(pos.x, pos.y, TileTypeEnum.Star);
        mapGenerator.RespawnStar(pos);
    }

    public void RemoveGoalFlag() => mapGenerator.RemoveGoalFlag();
    // 추가
    public bool AnyStarRemaining() => _mapState.HasRemainingStars();
    public EnemyTypeSO GetEnemyType(Vector2Int pos) => _mapState.GetEnemyType(pos);

    // 기존 RespawnEnemy 교체 (적 종류까지 넘김)
    public void RespawnEnemy(Vector2Int pos)
    {
        _mapState.SetTile(pos.x, pos.y, TileTypeEnum.Enemy);
        mapGenerator.RespawnEnemy(pos, _mapState.GetEnemyDir(pos), _mapState.GetEnemyType(pos));
    }


}