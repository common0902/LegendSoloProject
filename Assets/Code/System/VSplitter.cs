using UnityEngine;
using UnityEngine.EventSystems;

public class VSplitter : MonoBehaviour, IDragHandler
{
    [SerializeField] private Camera gameCamera;       // 게임 카메라
    [SerializeField] private RectTransform blockPanel; // 오른쪽 패널
    [SerializeField] private RectTransform self;       // 이 막대의 RectTransform

    [SerializeField] private float minRatio = 0.3f;
    [SerializeField] private float maxRatio = 0.7f;
    [SerializeField] private float startRatio = 0.5f;

    private void Start()
    {
        Apply(startRatio); // 코드가 초기값의 주인
    }

    public void OnDrag(PointerEventData eventData)
    {
        float ratio = eventData.position.x / Screen.width;
        ratio = Mathf.Clamp(ratio, minRatio, maxRatio);
        Apply(ratio);
    }

    private void Apply(float ratio)
    {
        // 1. 카메라: 게임은 왼쪽, x=0, w=ratio
        Rect r = gameCamera.rect;
        r.x = 0f;
        r.width = ratio;
        gameCamera.rect = r;

        // 2. BlockPanel: 오른쪽 나머지 (Anchor Min x = ratio)
        Vector2 min = blockPanel.anchorMin;
        min.x = ratio;
        blockPanel.anchorMin = min;

        // 3. 이 막대 자신: ratio 지점에 서도록
        Vector2 sMin = self.anchorMin;
        Vector2 sMax = self.anchorMax;
        sMin.x = ratio;
        sMax.x = ratio;
        self.anchorMin = sMin;
        self.anchorMax = sMax;
    }
}