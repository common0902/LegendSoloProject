using System.Collections;
using Code.Player;

namespace Code.Block.Blocks
{
    public class PickStarBlock : AbstractBlock
    {
        public override IEnumerator Execute(PlayerController player, PlayerTileChecker tileChecker)
        {
            tileChecker.PickStar();
            yield return StartCoroutine(player.PlayPickAnim());
        }
    }
}