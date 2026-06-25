using Code.Block;
using Reflex.Attributes;
using UnityEngine;

namespace Code.Player
{
    public class PlayerTileChecker : MonoBehaviour
    {
        [SerializeField] private PlayerController playerController;
        [SerializeField] private MapService _mapService;

        public bool CheckCondition(ConditionType conditionType)
        {
            return conditionType switch
            {
                ConditionType.FrontNoFloor => _mapService.GetTile(GetFrontPos()) == TileTypeEnum.Empty,
                ConditionType.FrontWall => _mapService.IsWall(GetFrontPos()),
                ConditionType.CurrentStar => _mapService.IsStar(GetCurrentPos()),
                ConditionType.CurrentGoal => _mapService.IsGoal(GetCurrentPos()),
                ConditionType.EnemyAhead => _mapService.IsEnemy(GetFrontPos()),
                ConditionType.UntilEnemy => _mapService.IsEnemy(GetFrontPos()),
                _ => false
            };
        }

        public MoveResult GetMoveResult()
        {
            Vector2Int frontPos = GetFrontPos();
            TileTypeEnum tile = _mapService.GetTile(frontPos);
            return tile switch
            {
                TileTypeEnum.Floor => MoveResult.Success,
                TileTypeEnum.Goal => MoveResult.Success,
                TileTypeEnum.Star => MoveResult.Success,
                TileTypeEnum.Empty => MoveResult.Fall,
                TileTypeEnum.Wall => MoveResult.HitWall,
                TileTypeEnum.Enemy => MoveResult.HitEnemy,
                _ => MoveResult.Fall
            };
        }

        public void PickStar()
        {
            Vector2Int pos = GetCurrentPos(); // 별은 현재 타일
            if (!_mapService.IsStar(pos)) return;
            _mapService.PickStar(pos);
            GameEvents.StarPicked();          // HUD용
            GameEvents.StarPickedAt(pos);     // Rewind용
        }

        public void KillEnemy()
        {
            Vector2Int pos = GetFrontPos();   // 적은 앞 타일
            _mapService.KillEnemy(pos);
            GameEvents.EnemyKilled();
            GameEvents.EnemyKilledAt(pos);
        }

        public void CheckGoal()
        {
            if (_mapService.IsGoal(GetCurrentPos()))
                GameEvents.GoalReached();
        }

        private Vector2Int GetCurrentPos() => playerController.GetCurrentPos();

        private Vector2Int GetFrontPos()
        {
            Vector2Int current = GetCurrentPos();
            return playerController.CurrentDir switch
            {
                DirectionEnum.North => current + Vector2Int.up,
                DirectionEnum.East => current + Vector2Int.right,
                DirectionEnum.South => current + Vector2Int.down,
                DirectionEnum.West => current + Vector2Int.left,
                _ => current
            };
        }
    }
}