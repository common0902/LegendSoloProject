using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class FloatingText : MonoBehaviour
{
    [SerializeField] private float amplitude = 8f;   // 위아래 이동량(px)
    [SerializeField] private float frequency = 1.2f; // 초당 왕복 횟수

    private RectTransform _rt;
    private Vector2 _basePos;

    private void Awake()
    {
        _rt = GetComponent<RectTransform>();
        _basePos = _rt.anchoredPosition;
    }

    private void OnEnable() => _basePos = _rt.anchoredPosition; // 다시 켜질 때 기준 갱신

    private void Update()
    {
        // unscaledTime → 배속(timeScale)에 영향 안 받고 타이틀에서 일정하게 둥실
        float y = Mathf.Sin(Time.unscaledTime * frequency * Mathf.PI * 2f) * amplitude;
        _rt.anchoredPosition = _basePos + new Vector2(0f, y);
    }
}
