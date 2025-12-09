using UnityEngine;
using UniRx;
using Project.Note.Interface;
using Project.Score;

namespace Project.Player
{
    /// <summary>
    /// NormalNoteなどの当たっただけでスコアが減るものなどの処理をする
    /// </summary>
    public class PlayerAttacked : MonoBehaviour
    {
        [Header("被弾演出設定")]
        [SerializeField] private float _invincibleDuration = 1.5f;
        [SerializeField] private float _blinkInterval = 0.1f;

        private PlayerCollisionManager _playerCollisionManager => GetComponent<PlayerCollisionManager>();
        private SpriteRenderer _spriteRenderer;
        private bool _isInvincible;

        private void Start()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        /// <summary>
        /// 外部から点滅処理を開始するメソッド
        /// </summary>
        public void StartBlink()
        {
            if (!_isInvincible)
            {
                StartCoroutine(BlinkCoroutine());
            }
        }

        private System.Collections.IEnumerator BlinkCoroutine()
        {
            _isInvincible = true;
            float endTime = Time.time + _invincibleDuration;

            // SpriteRenderer が無い場合は早期リターン（無敵時間だけ付与）
            if (_spriteRenderer == null)
            {
                while (Time.time < endTime) yield return null;
                _isInvincible = false;
                yield break;
            }

            bool visible = true;
            while (Time.time < endTime)
            {
                visible = !visible;
                _spriteRenderer.enabled = visible;
                yield return new WaitForSeconds(_blinkInterval);
            }
            _spriteRenderer.enabled = true;
            _isInvincible = false;
        }
    }
}

