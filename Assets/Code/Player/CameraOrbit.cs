using DG.Tweening;
using Input;
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Player
{
    public class CameraOrbit : MonoBehaviour
    {
        [SerializeField] private GameInputSO input;

        [SerializeField] private Transform target;
        [SerializeField] private float distance = 10f;
        [SerializeField] private float rotationSpeed = 100f;
        [SerializeField] private float minY = 10f;
        [SerializeField] private float maxY = 80f;

        [SerializeField] private float zoomSpeed = 0.01f;
        [SerializeField] private float minDistance = 3f;
        [SerializeField] private float maxDistance = 30f;

        [SerializeField] private RectTransform gameViewRect;
        private bool _isRotating = false;

        [Header("Goal Cinematic")]
        [SerializeField] private float goalZoomDistance = 4f;   // 줌인 거리(가까울수록 작게)
        [SerializeField] private float goalOrbitAngle = 60f;   // 무빙 중 도는 가로 각도
        [SerializeField] private float goalZoomDuration = 1.2f; // 무빙 시간

        [SerializeField] private float goalFocusYOffset = 1f;

        private bool _isCinematic;
        private float _savedDistance, _savedX, _savedY;
        private Tween _cinematicTween;



        private float _currentX = 0f;
        private float _currentY = 45f;


        private float _pendingZoom = 0f;

        private void OnEnable()
        {
            input.OnCameraZoomChange += HandleZoom;
        }

        private void OnDisable()
        {
            input.OnCameraZoomChange -= HandleZoom;
        }

        private void HandleZoom(float delta)
        {
            _pendingZoom += delta;
        }


        

        private void Update()
        {
            if (_isCinematic) return;

            if (Mouse.current.rightButton.wasPressedThisFrame)
            {
                if (RectTransformUtility.RectangleContainsScreenPoint(
                    gameViewRect, Mouse.current.position.ReadValue()))
                    _isRotating = true;
            }
            if (Mouse.current.rightButton.wasReleasedThisFrame)
                _isRotating = false;

            if (_pendingZoom != 0f)
            {
                if (RectTransformUtility.RectangleContainsScreenPoint(
                    gameViewRect, Mouse.current.position.ReadValue()))
                {
                    distance -= _pendingZoom * zoomSpeed;
                    distance = Mathf.Clamp(distance, minDistance, maxDistance);
                }
                _pendingZoom = 0f;
            }

            if (_isRotating)
            {
                Vector2 delta = Mouse.current.delta.ReadValue();
                _currentX += delta.x * rotationSpeed * Time.deltaTime;
                _currentY -= delta.y * rotationSpeed * Time.deltaTime;
                _currentY = Mathf.Clamp(_currentY, minY, maxY);
            }

            Quaternion rotation = Quaternion.Euler(_currentY, _currentX, 0);
            transform.position = target.position + rotation * new Vector3(0, 0, -distance);
            transform.LookAt(target);
        }

        public void PlayGoalZoom(Vector3 focusPoint, Action onComplete)
        {
            if (_isCinematic) return;
            _isCinematic = true;
            _savedDistance = distance;
            _savedX = _currentX;
            _savedY = _currentY;

            Vector3 focus = focusPoint + Vector3.up * goalFocusYOffset;  // ← 추가

            float startDist = distance, endDist = Mathf.Max(minDistance, goalZoomDistance);
            float startX = _currentX, endX = _currentX + goalOrbitAngle;
            float fixedY = _currentY;

            _cinematicTween = DOTween.To(() => 0f, t =>
            {
                float d = Mathf.Lerp(startDist, endDist, t);
                float ax = Mathf.Lerp(startX, endX, t);
                Quaternion rot = Quaternion.Euler(fixedY, ax, 0f);
                transform.position = focus + rot * new Vector3(0f, 0f, -d);  // focusPoint → focus
                transform.LookAt(focus);                                     // focusPoint → focus
            }, 1f, goalZoomDuration)
            .SetEase(Ease.InOutCubic)
            .OnComplete(() => onComplete?.Invoke());
        }

        public void EndCinematic()
        {
            if (!_isCinematic) return;   // 시네마틱 아니면 아무것도 안 함 (첫 로드 때 distance=0 되는 사고 방지)
            _cinematicTween?.Kill();
            _cinematicTween = null;
            _isCinematic = false;
            distance = _savedDistance;  // 줌 전 상태로 복구
            _currentX = _savedX;
            _currentY = _savedY;
        }
    }
}