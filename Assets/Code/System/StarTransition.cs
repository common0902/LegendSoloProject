using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class StarTransition : MonoBehaviour
{
    public static StarTransition Instance { get; private set; }

    [Header("참조")]
    [SerializeField] private RectTransform maskRect;   // 별 PNG(Mask) 의 RectTransform
    [SerializeField] private Graphic coverRaycast;     // 입력 차단용(검정 Cover 의 Image). 없어도 됨

    [Header("스케일")]
    [SerializeField] private float openScale = 0f;    // 완전히 열림(별 안 보임)
    [SerializeField] private float coveredScale = 25f;   // 화면을 완전히 덮을 만큼 큰 값

    [Header("타이밍")]
    [SerializeField] private float closeDuration = 0.45f; // 별이 커지며 덮는 시간
    [SerializeField] private float holdDuration = 0.05f; // 덮인 채 잠깐 정지
    [SerializeField] private float openDuration = 0.45f; // 별이 작아지며 열리는 시간

    [Header("이징")]
    [SerializeField] private AnimationCurve closeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    [SerializeField] private AnimationCurve openCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private bool _isPlaying;
    public bool IsPlaying => _isPlaying;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);      

        SetScale(openScale);
        SetBlockInput(false);
    }

    public void PlayTransition(Action midAction = null, Action onComplete = null)
    {
        if (_isPlaying) return;
        StopAllCoroutines();
        StartCoroutine(TransitionRoutine(midAction, onComplete));
    }

    /// <summary>화면을 별 모양으로 덮기만 함.</summary>
    public void Close(Action onClosed = null)
    {
        if (_isPlaying) return;
        StopAllCoroutines();
        StartCoroutine(CloseRoutine(onClosed));
    }

    /// <summary>덮인 화면을 별 모양으로 열기.</summary>
    public void Open(Action onOpened = null)
    {
        if (_isPlaying) return;
        StopAllCoroutines();
        StartCoroutine(OpenRoutine(onOpened));
    }

    private IEnumerator TransitionRoutine(Action midAction, Action onComplete)
    {
        _isPlaying = true;
        SetBlockInput(true);

        yield return ScaleAnim(openScale, coveredScale, closeDuration, closeCurve);

        if (holdDuration > 0f) yield return new WaitForSecondsRealtime(holdDuration);

        midAction?.Invoke();   // 화면 완전히 덮인 순간 교체
        yield return null;     // 한 프레임 반영 대기

        yield return ScaleAnim(coveredScale, openScale, openDuration, openCurve);

        SetBlockInput(false);
        _isPlaying = false;
        onComplete?.Invoke();
    }

    private IEnumerator CloseRoutine(Action onClosed)
    {
        _isPlaying = true;
        SetBlockInput(true);
        yield return ScaleAnim(openScale, coveredScale, closeDuration, closeCurve);
        _isPlaying = false;
        onClosed?.Invoke();
    }

    private IEnumerator OpenRoutine(Action onOpened)
    {
        _isPlaying = true;
        SetBlockInput(true);
        yield return ScaleAnim(coveredScale, openScale, openDuration, openCurve);
        SetBlockInput(false);
        _isPlaying = false;
        onOpened?.Invoke();
    }

    private IEnumerator ScaleAnim(float from, float to, float duration, AnimationCurve curve)
    {
        float e = 0f;
        while (e < duration)
        {
            e += Time.unscaledDeltaTime;   // 일시정지(timeScale=0)에도 동작
            float p = Mathf.Clamp01(e / duration);
            SetScale(Mathf.Lerp(from, to, curve.Evaluate(p)));
            yield return null;
        }
        SetScale(to);
    }

    private void SetScale(float s)
    {
        if (maskRect != null) maskRect.localScale = new Vector3(s, s, 1f);
    }

    private void SetBlockInput(bool block)
    {
        if (coverRaycast != null) coverRaycast.raycastTarget = block;
    }
}