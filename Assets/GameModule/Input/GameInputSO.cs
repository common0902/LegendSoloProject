using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Input
{
    [CreateAssetMenu(fileName = "GameInput", menuName = "SO/GameInput")]
    public class GameInputSO : ScriptableObject, Controls.IPlayerActions
    {
        // 카메라
        public event Action<Vector2> OnCameraRotateChange;
        public event Action<float> OnCameraZoomChange;

        // 블록 단축키
        public event Action OnCopyPressed;
        public event Action OnPastePressed;
        public event Action OnDeletePressed;

        private Controls _controls;

        private void OnEnable()
        {
            if (_controls == null)
            {
                _controls = new Controls();
                _controls.Player.SetCallbacks(this);
            }
            _controls.Player.Enable();
        }

        private void OnDisable()
        {
            _controls.Player.Disable();
        }

        public void OnCameraRotate(InputAction.CallbackContext context)
        {
            if (context.performed)
                OnCameraRotateChange?.Invoke(context.ReadValue<Vector2>());
        }

        public void OnCameraZoom(InputAction.CallbackContext context)
        {
            if (context.performed)
                OnCameraZoomChange?.Invoke(context.ReadValue<float>());
        }

        public void OnCopy(InputAction.CallbackContext context)
        {
            if (context.performed)
                OnCopyPressed?.Invoke();
        }

        public void OnPaste(InputAction.CallbackContext context)
        {
            if (context.performed)
                OnPastePressed?.Invoke();
        }

        public void OnDelete(InputAction.CallbackContext context)
        {
            if (context.performed)
                OnDeletePressed?.Invoke();
        }
    }
}