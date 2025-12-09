using UnityEngine;
using UniRx;
using UniRx.Triggers;
using Project.Note.Bullet.Abstract;

namespace Project.Note.Bullet
{
    /// <summary>
    /// InteractiveBullet の弾のコンポーネント（親の BaseBulletRoot を参照して汎用化）
    /// マーカーに向かって移動する弾の動作を管理
    /// </summary>
    public class InteractiveBulletMove : BaseBulletMove
    {
        /// <summary>
        /// 親からの距離倍率（）
        /// </summary>
        [SerializeField] private float _distanceRatio = 10f;

        private void Start()
        {
            InitializeBullet();
            this.UpdateAsObservable().Subscribe(_ => MoveBulletToParent()).AddTo(this);
        }

        private void InitializeBullet()
        {
            // 親から一定距離に初期配置
            if (ComputeInitialPositionFromParent(_distanceRatio))
            {
                // 親オブジェクト（0,0方向）に向かって飛ぶ設定
                SetDirectionToParent();

                // 速度を計算（親から初期位置までの距離 ÷ 判定時間）
                float distanceToParent = Vector2.Distance(transform.position, _targetPos);
                float judgeTime = (_bulletRoot != null && _bulletRoot.timeToJudge > 0f) ? _bulletRoot.timeToJudge : 1f;
                _speed = distanceToParent / judgeTime;
            }
            else
            {
                // 親がない場合はエラー
                Debug.LogError($"InteractiveBulletMove '{gameObject.name}' does not have a parent INoteBase. Destroying bullet.");
                Destroy(gameObject);
                return;
            }
        }

        /// <summary>
        /// 弾を親方向へ移動
        /// </summary>
        private void MoveBulletToParent()
        {
            // ターゲット（親）に到達したら消える
            bool reached = StepMoveTowardsTarget(Time.deltaTime);
        }
    }
}
