using UnityEngine;
using UnityEngine.EventSystems;

public class TrashZone : MonoBehaviour
{
    public static TrashZone Instance { get; private set; }

    [SerializeField] private RectTransform zoneRect;    // 판정 영역 (항상 켜짐, 보통 자기 자신)
    [SerializeField] private Canvas canvas;
    [SerializeField] private GameObject visualRoot;     // 시각물 (아이콘/배경) — 드래그 중에만 켜짐

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        if (zoneRect == null) zoneRect = GetComponent<RectTransform>();
        if (canvas == null) canvas = GetComponentInParent<Canvas>();

        if (visualRoot != null) visualRoot.SetActive(false);   // 시작 시 시각물 숨김
    }

    public void Show() { if (visualRoot != null) visualRoot.SetActive(true); }
    public void Hide() { if (visualRoot != null) visualRoot.SetActive(false); }

    // 포인터가 트래시존 영역 안인가? (부모는 항상 켜져 있어 판정 항상 가능)
    public bool IsPointerOver(PointerEventData eventData)
    {
        Camera cam = (canvas != null && canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            ? null
            : eventData.pressEventCamera;

        return RectTransformUtility.RectangleContainsScreenPoint(
            zoneRect, eventData.position, cam);
    }
}