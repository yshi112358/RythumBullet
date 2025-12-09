using UnityEngine;
using UnityEngine.InputSystem;
using UniRx;
using UniRx.Triggers;
using System;

namespace Project.Input
{
    /// <summary>
    /// マウスとゲームパッドの入力を自動で切り替えるマネージャー
    /// Gamepad が接続されている場合は GamepadInputEventProvider を使用
    /// そうでない場合は MouseInputEventProvider を使用
    /// Singleton パターンで実装
    /// </summary>
    public class InputManager : MonoBehaviour
    {
        private static InputManager _instance;
        public static InputManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindFirstObjectByType<InputManager>();
                    if (_instance == null)
                    {
                        GameObject obj = new GameObject("InputManager");
                        _instance = obj.AddComponent<InputManager>();
                    }
                }
                return _instance;
            }
        }

        private MouseInputEventProvider _mouseInput;
        private GamepadInputEventProvider _gamepadInput;
        private IInputEventProvider _currentProvider;
        private ReactiveProperty<bool> _isGamepadConnected = new ReactiveProperty<bool>(false);

        [SerializeField] private Camera _mainCamera;
        /// <summary>
        /// 現在有効な入力プロバイダーを取得
        /// </summary>
        public IInputEventProvider CurrentProvider => _currentProvider ?? _mouseInput;

        void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
            }
            else if (_instance != this)
            {
                Destroy(gameObject);
                return;
            }
        }

        void Start()
        {
            Debug.Log("InputManager Start() called");

            // Input Systemが有効かチェック
            if (InputSystem.settings == null)
            {
                Debug.LogError("Input System settings is null. This should not happen.");
            }
            else
            {
                Debug.Log($"Input System version: {InputSystem.version}");
            }

            // Camera.mainがnullでないかチェック
            if (_mainCamera == null)
            {
                Debug.LogError("Camera.main is null. Make sure there is a camera with the 'MainCamera' tag in the scene.");
                return;
            }

            Debug.Log($"Main camera found: {_mainCamera.name}");

            // マウス入力プロバイダーをインスタンス化
            _mouseInput = new MouseInputEventProvider(_mainCamera);
            Debug.Log("Mouse input provider initialized");

            // ゲームパッド入力プロバイダーをインスタンス化
            _gamepadInput = new GamepadInputEventProvider();
            Debug.Log("Gamepad input provider initialized");

            // デフォルトはマウス入力
            _currentProvider = _mouseInput;

            // ゲームパッドの接続状態を監視
            Observable.EveryUpdate()
                .Subscribe(_ => CheckGamepadConnection())
                .AddTo(this);

            this.UpdateAsObservable().Subscribe(_ => _currentProvider.UpdateInput()).AddTo(this);
        }

        private void CheckGamepadConnection()
        {
            bool isConnected = Gamepad.current != null;

            if (_isGamepadConnected.Value != isConnected)
            {
                _isGamepadConnected.Value = isConnected;

                if (isConnected)
                {
                    _currentProvider = _gamepadInput;
                    Debug.Log("Gamepad connected. Switching to gamepad input.");
                }
                else
                {
                    _currentProvider = _mouseInput;
                    Debug.Log("Gamepad disconnected. Switching to mouse input.");
                }
            }
        }

        void OnDestroy()
        {
            _mouseInput?.Dispose();
            _gamepadInput?.Dispose();
            _isGamepadConnected?.Dispose();
        }
    }
}
