using UnityEngine;
using UnityEngine.InputSystem;
using UniRx;
using System;

namespace Project.Input
{
    public class GamepadInputEventProvider : IInputEventProvider
    {
        private ReactiveProperty<Vector2> _deltaMove = new ReactiveProperty<Vector2>();
        public ReadOnlyReactiveProperty<Vector2> DeltaMove => _deltaMove.ToReadOnlyReactiveProperty();

        private ReactiveProperty<bool> _isShootPressed = new ReactiveProperty<bool>();
        public ReadOnlyReactiveProperty<bool> IsShootPressed => _isShootPressed.ToReadOnlyReactiveProperty();

        private ReactiveProperty<bool> _isBlinkPressed = new ReactiveProperty<bool>();
        public ReadOnlyReactiveProperty<bool> IsBlinkPressed => _isBlinkPressed.ToReadOnlyReactiveProperty();

        private ReactiveProperty<bool> _isInteracting = new ReactiveProperty<bool>();
        public ReadOnlyReactiveProperty<bool> IsInteracting => _isInteracting.ToReadOnlyReactiveProperty();

        private Gamepad _gamepad;
        private float _playerSpeed = 5f;
        private float _deadzone = 0.1f;
        private IDisposable _subscription;

        public GamepadInputEventProvider(float playerSpeed = 5f, float deadzone = 0.1f)
        {
            _playerSpeed = playerSpeed;
            _deadzone = deadzone;
        }

        public void UpdateInput()
        {
            _gamepad = Gamepad.current;

            if (_gamepad != null)
            {
                // スティック入力を取得
                Vector2 stickDirection = _gamepad.leftStick.ReadValue();

                // デッドゾーンチェック
                if (stickDirection.magnitude >= _deadzone)
                {
                    // 移動速度を計算（左トリガーで50%減速）
                    float speedMultiplier = _gamepad.leftTrigger.isPressed ? 0.5f : 1f;
                    Vector2 deltaMove = stickDirection.normalized * _playerSpeed * speedMultiplier * Time.deltaTime;
                    _deltaMove.Value = deltaMove;
                }
                else
                {
                    _deltaMove.Value = Vector2.zero;
                }

                // 射撃ボタン（右トリガー）
                _isShootPressed.Value = _gamepad.rightTrigger.isPressed;

                // ブリンクボタンはゲームパッドでは未定義（例：Y ボタンなど）
                _isBlinkPressed.Value = _gamepad.buttonNorth.isPressed;

                // インタラクション（例：Aボタン）
                _isInteracting.Value = _gamepad.buttonSouth.isPressed;
            }
            else
            {
                _deltaMove.Value = Vector2.zero;
                _isShootPressed.Value = false;
                _isBlinkPressed.Value = false;
                _isInteracting.Value = false;
            }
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

