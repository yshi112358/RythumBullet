using UnityEngine;
using Project.Input;
using UniRx;
using System;
using System.Collections;

namespace Project.Player.Bullet
{
    public class PlayerBulletShoot : MonoBehaviour
    {
        private IInputEventProvider _inputEventProvider;
        public IInputEventProvider inputEventProvider => _inputEventProvider;

        [SerializeField] private float _bulletSpeed = 10f;
        [SerializeField] private float _shootInterval = 0.1f;

        private IDisposable _shootPressedSubscription;
        private IDisposable _shootReleasedSubscription;
        private IDisposable _shootTimerSubscription;
        private IDisposable _updateSubscription;

        void Start()
        {
            // PlayerInteract と同様に、1フレーム遅らせてから購読初期化
            StartCoroutine(InitializeInputSubscription());
        }

        private IEnumerator InitializeInputSubscription()
        {
            // 1フレーム待機して InputManager の Start を待つ
            yield return null;

            if (InputManager.Instance != null && InputManager.Instance.CurrentProvider != null)
            {
                _inputEventProvider = InputManager.Instance.CurrentProvider;

                // 射撃ボタンが押されている間、一定間隔で射撃
                _shootPressedSubscription = _inputEventProvider.IsShootPressed
                    .DistinctUntilChanged()
                    .Where(isPressed => isPressed)
                    .Subscribe(_ => OnShootPressed())
                    .AddTo(this);
                _shootReleasedSubscription = _inputEventProvider.IsShootPressed
                    .Skip(1)
                    .DistinctUntilChanged()
                    .Where(isPressed => !isPressed)
                    .Subscribe(_ => OnShootReleased())
                    .AddTo(this);

                Debug.Log("PlayerShoot: input subscription initialized successfully");
            }
            else
            {
                Debug.LogError("PlayerShoot: InputManager.Instance or CurrentProvider is null");
            }
        }

        private void OnShootPressed()
        {
            _shootTimerSubscription = Observable.Interval(TimeSpan.FromSeconds(_shootInterval))
                .Subscribe(_ => Shoot())
                .AddTo(this);
        }
        private void OnShootReleased()
        {
            _shootTimerSubscription?.Dispose();
        }

        private void Shoot()
        {
            GameObject bullet = PlayerBulletManager.PBMInstance.GetBullet();
            bullet.transform.position = transform.position;
            bullet.transform.rotation = Quaternion.Euler(0f, 0f, 90f);

            var bulletComponent = bullet.GetComponent<PlayerBulletRoot>();
            bulletComponent.bulletSpeed = _bulletSpeed;

            // 敵にぶつからなかったら引数の秒数の後poolに戻す
            bulletComponent.DeleteIn(1f);
        }

        void OnDestroy()
        {
            _shootPressedSubscription?.Dispose();
            _shootReleasedSubscription?.Dispose();
            _shootTimerSubscription?.Dispose();
            _updateSubscription?.Dispose();
        }
    }
}

