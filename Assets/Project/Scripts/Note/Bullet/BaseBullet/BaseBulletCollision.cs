using UnityEngine;
using UniRx;
using UniRx.Triggers;
using Project.Player;
using Project.Note.Interface;

namespace Project.Note.Bullet.Abstract
{
    /// <summary>
    /// ノート弾用の当たり判定共通基底
    /// </summary>
    public abstract class BaseBulletCollision : MonoBehaviour
    {
        protected INoteBase _bulletRoot => GetComponentInParent<INoteBase>();

        protected virtual void Start()
        {
            if (_bulletRoot == null)
            {
                Debug.LogWarning($"BaseBulletCollision: Parent INoteBase not found in '{gameObject.name}'");
                return;
            }

            this.OnTriggerEnter2DAsObservable()
                .Where(collision => collision.gameObject.CompareTag("Player"))
                .Select(collision => collision.gameObject.GetComponent<PlayerCollisionManager>())
                .Subscribe(player => OnPlayerEnter(player))
                .AddTo(this);
        }

        /// <summary>
        /// プレイヤー進入時の処理（派生クラスで実装）
        /// </summary>
        protected abstract void OnPlayerEnter(PlayerCollisionManager player);
    }
}


