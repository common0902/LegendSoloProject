using System;
using UnityEngine;

public class EnemyVisual : MonoBehaviour
{
    private Animator _animator;
    private Action _onComplete;   // 현재 재생 중인 1회성 애니 완료 콜백

    private static readonly int IdleHash = Animator.StringToHash("IDLE");
    private static readonly int ReadyHash = Animator.StringToHash("READY");
    private static readonly int AttackHash = Animator.StringToHash("ATTACK");
    private static readonly int DieHash = Animator.StringToHash("DIE");

    private void Awake() => _animator = GetComponent<Animator>();

    public void PlayIdle() { _onComplete = null; _animator.Play(IdleHash); }
    public void PlayReady() { _onComplete = null; _animator.CrossFadeInFixedTime(ReadyHash, 0.1f); }

    public void PlayAttack(Action onComplete = null)
    {
        _onComplete = onComplete;
        _animator.CrossFadeInFixedTime(AttackHash, 0.1f);
    }

    public void PlayDie(Action onComplete = null)
    {
        _onComplete = onComplete;
        _animator.CrossFadeInFixedTime(DieHash, 0.1f);
    }

    // ATTACK / DIE 클립 마지막 프레임에 Animation Event로 이 메서드를 호출하도록 등록
    public void OnAnimationComplete()
    {
        var cb = _onComplete;
        _onComplete = null;
        cb?.Invoke();
    }
}