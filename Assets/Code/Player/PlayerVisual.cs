using System.Collections;
using UnityEngine;
using Code.Player;

public class PlayerVisual : MonoBehaviour
{
    private Animator _animator;
    private bool _animationComplete;

    private static readonly int IdleHash = Animator.StringToHash("IDLE");
    private static readonly int MoveHash = Animator.StringToHash("MOVE");
    private static readonly int AttackHash = Animator.StringToHash("ATTACK");
    private static readonly int HitHash = Animator.StringToHash("HIT");
    private static readonly int PickHash = Animator.StringToHash("PICK");
    private static readonly int GoalHash = Animator.StringToHash("GOAL");

    private void Awake() => _animator = GetComponent<Animator>();

    private void OnEnable()
    {
        GameEvents.OnGoalReached += HandleGoalReached;
        GameEvents.OnRewindComplete += HandleRewindComplete;
    }
    private void OnDisable()
    {
        GameEvents.OnGoalReached -= HandleGoalReached;
        GameEvents.OnRewindComplete -= HandleRewindComplete;
    }

    private void HandleGoalReached() => _animator.CrossFadeInFixedTime(GoalHash, 0.1f);
    private void HandleRewindComplete() => PlayIdle();

    public IEnumerator PlayHit()
    {
        _animationComplete = false;
        _animator.CrossFadeInFixedTime(HitHash, 0.1f);
        yield return new WaitUntil(() => _animationComplete);
        PlayIdle();
    }

    public void PlayMove() => _animator.CrossFadeInFixedTime(MoveHash, 0.05f);
    public void PlayIdle() => _animator.Play(IdleHash);

    public IEnumerator PlayAttack()
    {
        _animationComplete = false;
        _animator.CrossFadeInFixedTime(AttackHash, 0.1f);
        yield return new WaitUntil(() => _animationComplete);
        PlayIdle();
    }

    public IEnumerator PlayPick()
    {
        _animationComplete = false;
        _animator.CrossFadeInFixedTime(PickHash, 0.1f);
        yield return new WaitUntil(() => _animationComplete);
        PlayIdle();
    }

    public void OnAnimationComplete() => _animationComplete = true;
}