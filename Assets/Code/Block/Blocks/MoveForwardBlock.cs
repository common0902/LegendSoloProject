using System.Collections;
using Code.Player;

namespace Code.Block.Blocks
{
    public class MoveForwardBlock : AbstractBlock
    {
        public override IEnumerator Execute(PlayerController player, PlayerTileChecker tileChecker)
        {
            MoveResult result = tileChecker.GetMoveResult();

            if (result == MoveResult.Success)
            {
                yield return StartCoroutine(player.MoveForward());
                tileChecker.CheckGoal();
            }
            else
            {
                GameEvents.MoveResult(result);
                yield break;
            }
        }
    }
}