using System.Collections;
using UnityEngine;

public class PickStarRecord : IUndoable
{
    private readonly Vector2Int _pos;
    private readonly MapService _mapService;

    public PickStarRecord(Vector2Int pos, MapService mapService)
    {
        this._pos = pos;
        _mapService = mapService;
    }

    public IEnumerator Undo()
    {
        _mapService.RespawnStar(_pos);
        yield return null;
    }
}

