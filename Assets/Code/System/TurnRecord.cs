using Code.Player;
using System.Collections;

public class TurnRecord : IUndoable
{
    private readonly bool _wasLeft;
    private readonly PlayerController _player;

    public TurnRecord(bool wasLeft, PlayerController player)
    {
        _wasLeft = wasLeft;
        _player = player;
    }

    public IEnumerator Undo()
    {
        if (_wasLeft)
            yield return _player.TurnRight();
        else
            yield return _player.TurnLeft();
    }
}