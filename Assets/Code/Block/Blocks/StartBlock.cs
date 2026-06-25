using System.Collections;
using Code.Player;

namespace Code.Block.Blocks
{
    public class StartBlock : AbstractBlock
    {
        public override IEnumerator Execute(PlayerController player, PlayerTileChecker tileChecker)
        {
            yield return null;
        }
    }
}