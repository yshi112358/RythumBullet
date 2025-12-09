using UnityEngine;
using Project.Note.Interface;

namespace Project.Note.Bullet.Abstract
{
    /// <summary>
    /// ノート弾の共通移動ロジック
    /// </summary>
    public abstract class BaseBulletMove : MonoBehaviour
    {
        // 継承先で再利用する移動パラメータ
        protected float _speed;
        protected Vector3 _direction;
        protected Vector3 _targetPos;
        protected INoteBase _bulletRoot => GetComponentInParent<INoteBase>();

        /// <summary>
        /// 親から現在の方向へ距離倍率分だけ離した初期位置に移動
        /// </summary>
        protected bool ComputeInitialPositionFromParent(float distanceRatio)
        {
            Transform parent = transform.parent;
            if (parent == null) return false;

            Vector3 vectorFromParent = transform.position - parent.position;
            if (vectorFromParent.sqrMagnitude < 1e-6f)
            {
                // 親と同位置の場合は上方向にずらす
                vectorFromParent = Vector3.up;
            }
            transform.position = parent.position + vectorFromParent.normalized * distanceRatio;
            return true;
        }

        /// <summary>
        /// 親の位置へ向かう方向を設定し、ターゲットを親位置に設定
        /// </summary>
        protected void SetDirectionToParent()
        {
            Transform parent = transform.parent;
            if (parent == null) return;

            Vector3 parentPos = parent.position;
            Vector3 selfPos = transform.position;
            Vector3 dir = parentPos - selfPos;
            if (dir != Vector3.zero)
            {
                SetDirection(dir.normalized, parentPos);
            }
        }

        /// <summary>
        /// 移動方向とターゲットを設定し、見た目の向きを更新
        /// </summary>
        protected void SetDirection(Vector3 dir, Vector3 target)
        {
            _direction = dir;
            _targetPos = target;

            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle + 90f);
        }

        /// <summary>
        /// 1フレーム分移動。ターゲットを通過したらtrueを返す。
        /// 通過時に位置をターゲットにクランプする。
        /// </summary>
        protected bool StepMoveTowardsTarget(float deltaTime)
        {
            if (_direction == Vector3.zero) return false;

            Vector3 newPos = transform.position + _direction * _speed * deltaTime;
            bool passed = Vector3.Dot(_targetPos - transform.position, newPos - transform.position) <= 0f;
            if (passed)
            {
                transform.position = _targetPos;
                return true;
            }

            transform.position = newPos;
            return false;
        }
    }
}


