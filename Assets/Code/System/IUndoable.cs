using Code.Player;
using System.Collections;
using UnityEngine;

public interface IUndoable
{
    IEnumerator Undo();
}
