using UnityEngine;
using UnityEngine.InputSystem;
using UniRx;
using System;
using System.Linq;
using Project.Setting;

namespace Project.Input
{
    public class MouseInputEventProvider : IInputEventProvider
    {
        private ReactiveProperty<Vector2> _deltaMove = new ReactiveProperty<Vector2>();
        public ReadOnlyReactiveProperty<Vector2> DeltaMove => _deltaMove.ToReadOnlyReactiveProperty();

        private ReactiveProperty<bool> _isShootPressed = new ReactiveProperty<bool>();
        public ReadOnlyReactiveProperty<bool> IsShootPressed => _isShootPressed.ToReadOnlyReactiveProperty();

        private ReactiveProperty<bool> _isBlinkPressed = new ReactiveProperty<bool>();
        public ReadOnlyReactiveProperty<bool> IsBlinkPressed => _isBlinkPressed.ToReadOnlyReactiveProperty();

        private ReactiveProperty<bool> _isInteracting = new ReactiveProperty<bool>();
        public ReadOnlyReactiveProperty<bool> IsInteracting => _isInteracting.ToReadOnlyReactiveProperty();

        private Camera _cam;
        private Vector3 _previousWorldMousePos;
        private bool _isInitialized = false;
        private IDisposable _subscription;
        private Mouse _mouse; // マウスの参照をキャッシュ
        private float _baseSensitivity = 2f;

        public MouseInputEventProvider(Camera camera)
        {
            _cam = camera ?? Camera.main;

            // Input Systemのマウス参照をキャッシュ
            _mouse = Mouse.current;

            // Input Systemのマウスが有効かチェック
            if (_mouse == null)
            {
                Debug.LogError("Mouse.current is null. Input System may not be properly initialized.");
            }
            else
            {
                Vector2 mousePos = _mouse.position.ReadValue();
                Vector3 worldMousePos = _cam.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, _cam.nearClipPlane));
                worldMousePos.z = 0;
                _previousWorldMousePos = worldMousePos;
                _isInitialized = true;
            }
        }

        public void UpdateInput()
        {
            // ゲームビューにフォーカスがない場合、Mouse.current は null になる
            // その場合はマウス入力を無効にするのではなく、前の位置を保持し続ける
            if (!_isInitialized)
            {
                _deltaMove.Value = Vector2.zero;
                _isShootPressed.Value = false;
                _isBlinkPressed.Value = false;
                _isInteracting.Value = false;
                return;
            }

            // Mouse.currentが利用可能かチェック
            // ゲームビューにフォーカスがない場合は null になる可能性がある
            Mouse currentMouse = Mouse.current;

            if (currentMouse == null)
            {
                // フォーカスがない場合でも、マウスボタンの状態をリセット
                _deltaMove.Value = Vector2.zero;
                _isShootPressed.Value = false;
                _isBlinkPressed.Value = false;
                _isInteracting.Value = false;
                return;
            }

            // 位置と相対移動量を取得（ロック時はpositionが固定でもdeltaは更新される）
            Vector2 mousePos = currentMouse.position.ReadValue();
            Vector2 pixelDelta = currentMouse.delta.ReadValue();

            // スクリーン座標系の差分をワールド座標系の差分に変換
            Vector3 screenPos0 = new Vector3(mousePos.x, mousePos.y, _cam.nearClipPlane);
            Vector3 screenPos1 = new Vector3(mousePos.x + pixelDelta.x, mousePos.y + pixelDelta.y, _cam.nearClipPlane);
            Vector3 world0 = _cam.ScreenToWorldPoint(screenPos0);
            Vector3 world1 = _cam.ScreenToWorldPoint(screenPos1);
            world0.z = 0;
            world1.z = 0;

            float sensitivity = 1f;
            if (SettingManager.Instance != null)
            {
                sensitivity = SettingManager.Instance.GetMouseSensitivity();
            }

            Vector2 deltaMove = (Vector2)(world1 - world0) * sensitivity * _baseSensitivity;
            _deltaMove.Value = deltaMove;

            // 参照用に現在位置も更新（他所で使用している場合に備える）
            _previousWorldMousePos = world1;

            // 射撃ボタン（左クリック）- Input System
            bool isShootPressed = currentMouse.leftButton.isPressed;
            _isShootPressed.Value = isShootPressed;

            // ブリンクボタン（右クリック）- Input System
            bool isBlinkPressed = currentMouse.rightButton.isPressed;
            _isBlinkPressed.Value = isBlinkPressed;

            // インタラクション（Spaceキー）- Input System
            Keyboard keyboard = Keyboard.current;
            _isInteracting.Value = keyboard != null && keyboard.spaceKey.isPressed;
        }

        public void Dispose()
        {
            _subscription?.Dispose();
            _deltaMove?.Dispose();
            _isShootPressed?.Dispose();
            _isBlinkPressed?.Dispose();
            _isInteracting?.Dispose();
        }
    }
}

