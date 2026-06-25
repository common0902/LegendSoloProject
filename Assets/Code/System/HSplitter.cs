using UnityEngine;
using UnityEngine.EventSystems;

public class HSplitter : MonoBehaviour, IDragHandler
{
    [SerializeField] private RectTransform palette;   // 왼쪽 고정폭
    [SerializeField] private RectTransform workSpace; // 오른쪽 stretch
    [SerializeField] private RectTransform self;      // 이 막대

    [SerializeField] private float minWidth = 120f;
    [SerializeField] private float maxWidth = 400f;
    [SerializeField] private float startWidth = 300f;

    private void Start()
    {
        Apply(startWidth);
    }

    public void OnDrag(PointerEventData eventData)
    {
        // BlockPanel 안에서 마우스의 로컬 x를 구함
        RectTransform parent = (RectTransform)transform.parent;
        Vector2 local;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parent, eventData.position, eventData.pressEventCamera, out local);

        // parent 왼쪽 끝 기준 거리 = palette 폭
        float width = local.x + parent.rect.width * parent.pivot.x;
        width = Mathf.Clamp(width, minWidth, maxWidth);
        Apply(width);
    }

    private void Apply(float width)
    {
        // 1. Palette 폭
        palette.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);

        // 2. WorkSpace는 Left를 palette 폭만큼 (Right는 0 유지)
        workSpace.offsetMin = new Vector2(width, workSpace.offsetMin.y);

        // 3. 이 막대를 palette 오른쪽 끝(x=width)에 세움
        self.anchoredPosition = new Vector2(width, self.anchoredPosition.y);
    }
}