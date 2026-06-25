using Code.Block.Blocks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class WorkSpaceController : MonoBehaviour
{
    [SerializeField] private RectTransform content;
    [SerializeField] private RectTransform workSpaceRect;
    [SerializeField] private float zoomSpeed = 0.1f;
    [SerializeField] private float minScale = 0.3f;
    [SerializeField] private float maxScale = 2f;

    [SerializeField] private float limit = 2000f;

    private bool _isDragging = false;



    private float _currentScale = 1f;
    private bool _isPointerOverWorkSpace = false;

    private void Awake()
    {
        AbstractBlock.WorkSpaceContent = content;
    }

    private void Update()
    {
        _isPointerOverWorkSpace = IsPointerOverWorkSpace();
        HandleDrag();
        if (!_isPointerOverWorkSpace) return;
        HandleZoom();
    }

    private void HandleDrag()
    {
        if (Mouse.current.rightButton.wasPressedThisFrame && _isPointerOverWorkSpace)
            _isDragging = true;
        if (Mouse.current.rightButton.wasReleasedThisFrame)
            _isDragging = false;

        if (_isDragging && Mouse.current.rightButton.isPressed)
        {
            Vector2 delta = Mouse.current.delta.ReadValue();
            content.anchoredPosition = ClampPos(content.anchoredPosition + delta);
        }
    }

    private void HandleZoom()
    {
        float scroll = Mouse.current.scroll.ReadValue().y;
        if (scroll == 0f) return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            workSpaceRect, Mouse.current.position.ReadValue(), null, out Vector2 mouseLocal);

        float newScale = Mathf.Clamp(_currentScale + scroll * zoomSpeed, minScale, maxScale);
        float scaleDelta = newScale / _currentScale;
        Vector2 newPos = mouseLocal + (content.anchoredPosition - mouseLocal) * scaleDelta;

        content.localScale = Vector3.one * newScale;
        _currentScale = newScale;
        content.anchoredPosition = ClampPos(newPos);
    }

    private bool IsPointerOverWorkSpace()
    {
        return RectTransformUtility.RectangleContainsScreenPoint(
            workSpaceRect,
            Mouse.current.position.ReadValue()
        );
    }
    private Vector2 ClampPos(Vector2 pos)
    {
        pos.x = Mathf.Clamp(pos.x, -limit, limit);
        pos.y = Mathf.Clamp(pos.y, -limit, limit);
        return pos;
    }

}