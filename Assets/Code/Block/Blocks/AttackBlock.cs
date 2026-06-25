using System.Collections;
using Code.Player;

namespace Code.Block.Blocks
{
    public class AttackBlock : AbstractBlock
    {
        public override IEnumerator Execute(PlayerController player, PlayerTileChecker tileChecker)
        {
            tileChecker.KillEnemy();
            yield return StartCoroutine(player.PlayAttackAnim());
        }
    }
}