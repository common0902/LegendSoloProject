using Code.Player;
using System.Collections;
using UnityEngine;

public class MoveRecord : IUndoable
{
    private readonly MoveInfo _info;
    private readonly PlayerController _player;

    public MoveRecord(MoveInfo info, PlayerController player)
    {
        _info = info;
        _player = player;
    }

    public IEnumerator Undo()
    {
        yield return _player.MoveBack(_info.From);
        _player.SetDirection(_info.FacingBefore);
    }
}