using System.Collections;
using Code.Player;

namespace Code.Block.Blocks
{
    public class IfBlock : ConditionBlock
    {
        public override IEnumerator Execute(PlayerController player, PlayerTileChecker tileChecker)
        {
            if (EvaluateCondition(tileChecker))
                yield return StartCoroutine(ExecuteBlocks(innerBlock, player, tileChecker));
        }
    }
}