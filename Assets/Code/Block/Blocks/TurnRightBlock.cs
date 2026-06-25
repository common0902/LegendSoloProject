using System.Collections;
using Code.Player;

namespace Code.Block.Blocks
{
    public class TurnRightBlock : AbstractBlock
    {
        public override IEnumerator Execute(PlayerController player, PlayerTileChecker tileChecker)
        {
            yield return StartCoroutine(player.TurnRight());
        }
    }
}