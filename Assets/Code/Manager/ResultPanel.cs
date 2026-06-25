using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ResultPanel : MonoBehaviour
{
    [Header("패널")]
    [SerializeField] private GameObject panelRoot;
    [Header("중앙 타이틀 (예: 스테이지 클리어!)")]
    [SerializeField] private GameObject titleObject;
    [Header("별 아이콘 3개")]
    [SerializeField] private GameObject[] starIcons;    // Star0, Star1, Star2
    [Header("버튼")]
    [SerializeField] private Button nextButton;
    [SerializeField] private Button retryButton;
    [Header("참조")]
    [SerializeField] private LevelManager levelManager;

    [Header("타이틀 효과")]
    [SerializeField] private float titleDuration = 0.35f;
    [SerializeField] private float titleStartScale = 0.6f;  // 작게서 커지며 등장
    [SerializeField] private float afterTitleDelay = 0.2f;  // 타이틀 후 별까지 대기
    [Header("별 등장 효과")]
    [SerializeField] private float starPopDuration = 0.32f;
    [SerializeField] private float starStagger = 0.14f;     // 0이면 동시
    [SerializeField] private float overshoot = 1.7f;

    private CanvasGroup[] _cg;
    private CanvasGroup _titleCg;

    private void Awake()
    {
        if (panelRoot != null) panelRoot.SetActive(false);
        if (nextButton != null) nextButton.onClick.AddListener(OnNextClicked);
        if (retryButton != null) retryButton.onClick.AddListener(OnRetryClicked);

        if (titleObject != null)
        {
            _titleCg = titleObject.GetComponent<CanvasGroup>();
            if (_titleCg == null) _titleCg = titleObject.AddComponent<CanvasGroup>();
        }

        if (starIcons != null)
        {
            _cg = new CanvasGroup[starIcons.Length];
            for (int i = 0; i < starIcons.Length; i++)
            {
                if (starIcons[i] == null) continue;
                _cg[i] = starIcons[i].GetComponent<CanvasGroup>();
                if (_cg[i] == null) _cg[i] = starIcons[i].AddComponent<CanvasGroup>();
            }
        }
    }

    private void OnEnable() => GameEvents.OnGameSuccess += HandleGameSuccess;
    private void OnDisable() => GameEvents.OnGameSuccess -= HandleGameSuccess;

    private void HandleGameSuccess(int stars)
    {
        if (panelRoot != null) panelRoot.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(RevealRoutine(stars));
    }

    private IEnumerator RevealRoutine(int stars)
    {
        // 초기화
        if (titleObject != null)
        {
            titleObject.SetActive(true);
            titleObject.transform.localScale = Vector3.one * titleStartScale;
            if (_titleCg != null) _titleCg.alpha = 0f;
        }
        for (int i = 0; i < starIcons.Length; i++)
        {
            if (starIcons[i] == null) continue;
            bool earned = i < stars;
            starIcons[i].SetActive(earned);
            if (earned)
            {
                starIcons[i].transform.localScale = Vector3.zero;
                if (_cg[i] != null) _cg[i].alpha = 0f;
            }
        }

        // 1) 타이틀 등장 (작게→1, 페이드인, 살짝 튕김)
        if (titleObject != null)
        {
            float e = 0f;
            while (e < titleDuration)
            {
                e += Time.deltaTime;
                float p = Mathf.Clamp01(e / titleDuration);
                float s = Mathf.LerpUnclamped(titleStartScale, 1f, EaseOutBack(p));
                titleObject.transform.localScale = Vector3.one * s;
                if (_titleCg != null) _titleCg.alpha = Mathf.Clamp01(p * 2f);
                yield return null;
            }
            titleObject.transform.localScale = Vector3.one;
            if (_titleCg != null) _titleCg.alpha = 1f;
        }

        yield return new WaitForSeconds(afterTitleDelay);

        // 2) 별 하나씩 튀어나오기
        for (int i = 0; i < stars && i < starIcons.Length; i++)
        {
            if (starIcons[i] != null) StartCoroutine(PopStar(i));
            yield return new WaitForSeconds(starStagger);
        }
    }

    private IEnumerator PopStar(int i)
    {
        GameEvents.ResultStarShown(i);
        Transform t = starIcons[i].transform;
        CanvasGroup cg = _cg[i];
        float e = 0f;
        while (e < starPopDuration)
        {
            e += Time.deltaTime;
            float p = Mathf.Clamp01(e / starPopDuration);
            t.localScale = Vector3.one * EaseOutBack(p);
            if (cg != null) cg.alpha = Mathf.Clamp01(p * 2f);
            yield return null;
        }
        t.localScale = Vector3.one;
        if (cg != null) cg.alpha = 1f;
    }

    private float EaseOutBack(float x)
    {
        float c1 = overshoot, c3 = overshoot + 1f;
        return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
    }

    private void OnNextClicked()
    {
        if (panelRoot != null) panelRoot.SetActive(false);
        if (levelManager != null) levelManager.NextLevel();
    }

    private void OnRetryClicked()
    {
        if (panelRoot != null) panelRoot.SetActive(false);
        if (levelManager != null) levelManager.RetryLevel();
    }
}