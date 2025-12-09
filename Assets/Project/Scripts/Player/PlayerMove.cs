using UnityEngine;
using Project.Input;
using UniRx;
using System;

namespace Project.Player
{
    public class PlayerMove : MonoBehaviour
    {
        private IInputEventProvider _inputEventProvider;
        public IInputEventProvider inputEventProvider => _inputEventProvider;

        [SerializeField] private Vector2 _upperRight;
        [SerializeField] private Vector2 _lowerLeft;
        public Vector2 UpperRight => _upperRight;
        public Vector2 LowerLeft => _lowerLeft;
        [SerializeField] private float _initialAcceleration = 10f;
        [SerializeField] private float _initialVelocity = 5f;

        private IDisposable _moveSubscription;
        private IDisposable _blinkSubscription;
        private bool _isMoveNoteMoving = false;

        // Blink 関連
        private Vector2 _blinkAcceleration;
        private Vector2 _blinkVelocity;
        private int _blinkCount = 0;

        void Start()
        {
            // InputManager のシングルトンインスタンスから CurrentProvider を取得
            _inputEventProvider = InputManager.Instance.CurrentProvider;

            if (_inputEventProvider != null)
            {
                // 通常移動を監視
                _moveSubscription = _inputEventProvider.DeltaMove
                    .Where(delta => !_isMoveNoteMoving && delta != Vector2.zero)
                    .Subscribe(OnDeltaMove)
                    .AddTo(this);

                // ブリンクボタンを監視（押下した瞬間のみ）
                _blinkSubscription = _inputEventProvider.IsBlinkPressed
                    .DistinctUntilChanged()
                    .Where(isPressed => isPressed && !_isMoveNoteMoving)
                    .Subscribe(_ => StartBlink())
                    .AddTo(this);
            }

            // Blinkの更新処理
            Observable.EveryUpdate()
                .Subscribe(_ =>
                {
                    if (_isMoveNoteMoving)
                    {
                        UpdateBlink();
                    }
                })
                .AddTo(this);
        }

        private void OnDeltaMove(Vector2 deltaMove)
        {
            Vector2 pos = transform.position;
            Vector2 nextPlayerPos = pos + deltaMove;

            // x軸での境界チェック
            if (nextPlayerPos.x >= _lowerLeft.x && nextPlayerPos.x <= _upperRight.x)
            {
                pos.x = nextPlayerPos.x;
            }

            // y軸での境界チェック
            if (nextPlayerPos.y >= _lowerLeft.y && nextPlayerPos.y <= _upperRight.y)
            {
                pos.y = nextPlayerPos.y;
            }

            transform.position = pos;
        }

        private void StartBlink()
        {
            // Blinkの初期化
            float deg = 0; // 上方向
            _blinkVelocity = new Vector2(Mathf.Cos(deg * Mathf.Deg2Rad), Mathf.Sin(deg * Mathf.Deg2Rad));
            _blinkVelocity *= _initialVelocity;
            _blinkAcceleration = new Vector2(Mathf.Cos(deg * Mathf.Deg2Rad), Mathf.Sin(deg * Mathf.Deg2Rad));
            _blinkAcceleration *= _initialAcceleration;
            _isMoveNoteMoving = true;
            _blinkCount = 0;
        }

        private void UpdateBlink()
        {
            Vector2 nextPlayerPos = (Vector2)transform.position + _blinkVelocity * Time.deltaTime;

            // 境界チェック（壁に当たったら停止）
            if (!(nextPlayerPos.x >= _lowerLeft.x && nextPlayerPos.x <= _upperRight.x))
            {
                nextPlayerPos.x = transform.position.x;
            }

            if (!(nextPlayerPos.y >= _lowerLeft.y && nextPlayerPos.y <= _upperRight.y))
            {
                nextPlayerPos.y = transform.position.y;
            }

            transform.position = nextPlayerPos;
            _blinkVelocity -= _blinkAcceleration;
            _blinkCount++;

            // 一定回数後に停止
            if (_blinkCount >= (int)(_initialVelocity / _initialAcceleration))
            {
                _blinkCount = 0;
                _isMoveNoteMoving = false;
            }
        }

        void OnDestroy()
        {
            _moveSubscription?.Dispose();
            _blinkSubscription?.Dispose();
        }

        // 外部から MoveNote の状態を設定できるように（後方互換性のため）
        public void SetMoveNoteMoving(bool isMoving)
        {
            _isMoveNoteMoving = isMoving;
        }
    }
}

