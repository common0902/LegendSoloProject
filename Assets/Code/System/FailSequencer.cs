using Code.Player;
using System.Collections;
using UnityEngine;

public class FailSequencer : MonoBehaviour
{
    [SerializeField] private PlayerController _player;
    [SerializeField] private PlayerVisual _visual;

    [Header("멈춤 시간(초)")]
    [SerializeField] private float _fallHold = 0.8f;
    [SerializeField] private float _deathHold = 0.6f;
    [SerializeField] private float _noGoalHold = 0.5f;

    private bool _running;

    private void OnEnable() => GameEvents.OnGameFail += OnGameFail;
    private void OnDisable() => GameEvents.OnGameFail -= OnGameFail;

    private void OnGameFail(FailReason reason)
    {
        if (_running) return;
        StartCoroutine(Run(reason));
    }

    private IEnumerator Run(FailReason reason)
    {
        _running = true;
        Time.timeScale = 1f;   // 배속 영향 제거

        switch (reason)
        {
            case FailReason.Fall:
                Vector2Int safePos = _player.GetCurrentPos();
                yield return _player.StepForward();
                yield return _player.FallDown();
                yield return new WaitForSeconds(_fallHold);
                yield return _player.RiseUp();
                yield return _player.MoveBack(safePos);
                break;

            case FailReason.Enemy:
            case FailReason.Wall:
                if (_visual != null) yield return _visual.PlayHit();
                yield return new WaitForSeconds(_deathHold);
                break;

            case FailReason.NoGoal:
                yield return new WaitForSeconds(_noGoalHold);
                break;
        }

        _running = false;
        GameEvents.FailAnimReady();   // 이제서야 되감기 시작
    }
}