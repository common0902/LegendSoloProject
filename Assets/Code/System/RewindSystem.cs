using Reflex.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Code.Player;

public class RewindSystem : MonoBehaviour, IInstaller
{
    [SerializeField] private PlayerController _player;
    [SerializeField] private MapService _mapService;

    private readonly Stack<IUndoable> _history = new();
    private bool _isRewinding = false;

    public void InstallBindings(ContainerBuilder builder)
        => builder.RegisterValue(this);

    private void OnEnable()
    {
        GameEvents.OnPlayerMoved += OnPlayerMoved;
        GameEvents.OnPlayerTurned += OnPlayerTurned;
        GameEvents.OnStarPickedAt += OnStarPickedAt;
        GameEvents.OnEnemyKilledAt += OnEnemyKilledAt;
        GameEvents.OnFailAnimReady += StartRewind;
    }

    private void OnDisable()
    {
        GameEvents.OnPlayerMoved -= OnPlayerMoved;
        GameEvents.OnPlayerTurned -= OnPlayerTurned;
        GameEvents.OnStarPickedAt -= OnStarPickedAt;
        GameEvents.OnEnemyKilledAt -= OnEnemyKilledAt;
        GameEvents.OnFailAnimReady -= StartRewind;
    }

    private void OnPlayerMoved(MoveInfo info)
    {
        if (_isRewinding) return;
        _history.Push(new MoveRecord(info, _player));
    }

    private void OnPlayerTurned(bool wasLeft)
    {
        if (_isRewinding) return;
        _history.Push(new TurnRecord(wasLeft, _player));
    }

    private void OnStarPickedAt(Vector2Int pos)
    {
        if (_isRewinding) return;
        _history.Push(new PickStarRecord(pos, _mapService));
    }

    private void OnEnemyKilledAt(Vector2Int pos)
    {
        if (_isRewinding) return;
        _history.Push(new AttackRecord(pos, _mapService));
    }

    public void StartRewind()
    {
        if (_isRewinding) return;
        StartCoroutine(PlayRewind());
    }

    private IEnumerator PlayRewind()
    {
        _isRewinding = true;
        while (_history.Count > 0)
        {
            yield return StartCoroutine(_history.Pop().Undo());
            yield return new WaitForSeconds(0.15f);
        }
        _isRewinding = false;
        GameEvents.RewindComplete();
    }


    public void Clear() => _history.Clear();
}