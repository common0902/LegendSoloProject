using System.Collections;
using UnityEngine;

public class AttackRecord : IUndoable
{
    private readonly Vector2Int _pos;
    private readonly MapService _mapService;

    public AttackRecord(Vector2Int pos, MapService mapService)
    {
        _pos = pos;
        _mapService = mapService;
    }

    public IEnumerator Undo()
    {
        _mapService.RespawnEnemy(_pos);
        yield return null;
    }
}