using Code.Player;
using System.Collections;
using System.Collections.Generic;

namespace Code.Block.Blocks
{
    public class WhileBlock : ConditionBlock
    {
        private const int MAX_ITERATIONS = 1000;
        protected override List<string> GetConditionOptions() => new List<string>
        {
            "앞에 길이 없을 때까지",
            "앞에 벽이 없을 때까지",
            "별을 만날 때까지",
            "목표에 도달할 때까지",
            "몬스터를 만날 때까지"
        };

        protected override void OnConditionChanged(int index)
        {
            conditionType = index switch
            {
                0 => ConditionType.FrontNoFloor,
                1 => ConditionType.FrontWall,
                2 => ConditionType.CurrentStar,
                3 => ConditionType.CurrentGoal,
                4 => ConditionType.UntilEnemy,
                _ => ConditionType.None
            };
        }

        public override IEnumerator Execute(PlayerController player, PlayerTileChecker tileChecker)
        {
            int count = 0;
            while (!ExecutionState.IsStopped && !tileChecker.CheckCondition(conditionType))
            {
                if (++count > MAX_ITERATIONS) { GameEvents.GameFail(FailReason.NoGoal); yield break; }
                yield return StartCoroutine(ExecuteBlocks(innerBlock, player, tileChecker));
                if (ExecutionState.IsStopped) yield break;
            }
        }
    }
}