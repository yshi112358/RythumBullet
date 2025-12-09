using UnityEngine;
using UnityEngine.UI;

namespace Project.Setting.UI
{
    /// <summary>
    /// 画面の端で跳ね返るタイトル用バウンドアニメーション
    /// 前提:
    /// - 対象のUIは親(RectTransform)内で中央アンカー（Min=Max=0.5）を使用
    /// - 本コンポーネントは Image を持つUIオブジェクトに追加
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    [RequireComponent(typeof(Image))]
    public class SettingTitleBoundAnimation : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float _speed = 250f; // px/sec
        [SerializeField] private Vector2 _initialDirection = new Vector2(1f, 1f);
        [SerializeField] private bool _randomizeInitialDirection = true;
        [SerializeField] private bool _useUnscaledTime = true;

        [Header("Bounce FX")]
        [SerializeField] private float _bounceDampen = 1f; // 反射後の速度係数（1で完全反射）

        private RectTransform _rectTransform;
        private RectTransform _parentRectTransform;
        private Vector2 _velocity;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            if (_rectTransform.parent is RectTransform pr)
            {
                _parentRectTransform = pr;
            }

            Vector2 dir = _initialDirection.sqrMagnitude < 0.0001f ? new Vector2(1f, 1f) : _initialDirection;
            if (_randomizeInitialDirection)
            {
                float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
                dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            }
            _velocity = dir.normalized * _speed;
        }

        private void Update()
        {
            if (_rectTransform == null || _parentRectTransform == null) return;

            float dt = _useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;

            // 現在位置を更新
            Vector2 pos = _rectTransform.anchoredPosition;
            pos += _velocity * dt;

            // 親の矩形（ローカル座標系）
            Rect parentRect = _parentRectTransform.rect;

            // 自身の半サイズ（スケール非考慮のシンプル版。通常のUIスケール前提）
            Vector2 size = _rectTransform.rect.size;
            Vector2 pivot = _rectTransform.pivot;
            float halfW = size.x * 0.5f;
            float halfH = size.y * 0.5f;

            // 中央アンカー前提の境界（親ローカル中心原点）
            float minX = -parentRect.width * 0.5f + halfW;
            float maxX = parentRect.width * 0.5f - halfW;
            float minY = -parentRect.height * 0.5f + halfH;
            float maxY = parentRect.height * 0.5f - halfH;

            // X反射
            if (pos.x < minX)
            {
                pos.x = minX;
                _velocity.x = -_velocity.x * Mathf.Clamp01(_bounceDampen);
            }
            else if (pos.x > maxX)
            {
                pos.x = maxX;
                _velocity.x = -_velocity.x * Mathf.Clamp01(_bounceDampen);
            }

            // Y反射
            if (pos.y < minY)
            {
                pos.y = minY;
                _velocity.y = -_velocity.y * Mathf.Clamp01(_bounceDampen);
            }
            else if (pos.y > maxY)
            {
                pos.y = maxY;
                _velocity.y = -_velocity.y * Mathf.Clamp01(_bounceDampen);
            }

            _rectTransform.anchoredPosition = pos;
        }

        /// <summary>
        /// 外部から速度や方向を設定したい場合
        /// </summary>
        public void SetVelocity(Vector2 velocity)
        {
            _velocity = velocity;
        }

        /// <summary>
        /// スピードのみ変更
        /// </summary>
        public void SetSpeed(float speed)
        {
            _speed = Mathf.Max(0f, speed);
            _velocity = _velocity.normalized * _speed;
        }
    }
}


