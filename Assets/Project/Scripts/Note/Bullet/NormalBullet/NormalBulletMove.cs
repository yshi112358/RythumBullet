using UnityEngine;
using UniRx;
using UniRx.Triggers;
using Project.Note.Interface;
using Project.Note.Bullet.Abstract;

namespace Project.Note.Bullet
{
    /// <summary>
    /// Normal系の弾のコンポーネント（親の BaseBulletRoot を参照して汎用化）
    /// マーカーに向かって移動し、画面外に出たら消える弾の動作を管理
    /// </summary>
    public class NormalBulletMove : BaseBulletMove
    {
        /// <summary>
        /// 親からの距離倍率
        /// </summary>
        [SerializeField] private float _distanceRatio = 10f;

        private Camera _mainCamera;
        private bool _isInitialized = false; // 初期化完了フラグ
        private bool _hasPassedParent = false; // 親を通過したかどうか
        private Vector3 _previousPosition; // 前フレームの位置

        private void Start()
        {
            InitializeBullet();
            this.UpdateAsObservable().Subscribe(_ => MoveBulletToParent()).AddTo(this);

            // カメラの参照を取得
            _mainCamera = Camera.main;
            if (_mainCamera == null)
            {
                Debug.LogWarning("NormalNoteBulletObj: Camera.main が見つかりません");
            }
        }

        private void InitializeBullet()
        {
            BaseBulletRoot root = GetComponentInParent<BaseBulletRoot>();

            if (root != null && ComputeInitialPositionFromParent(_distanceRatio))
            {
                // 親オブジェクトに向かって飛ぶ設定
                SetDirectionToParent();

                // 速度を計算（親から初期位置までの距離 ÷ 判定時間）
                float distanceToParent = Vector2.Distance(transform.position, _targetPos);
                float judgeTime = (root.timeToJudge > 0f) ? root.timeToJudge : 1f;
                _speed = distanceToParent / judgeTime;

                // 初期化完了
                _isInitialized = true;
                _previousPosition = transform.position;
            }
            else
            {
                // 親がない場合はエラー
                Debug.LogError($"NormalBulletMove '{gameObject.name}' does not have a parent BaseBulletRoot. Destroying bullet.");
                Destroy(gameObject);
                return;
            }
        }

        /// <summary>
        /// 弾を親方向へ移動
        /// </summary>
        private void MoveBulletToParent()
        {
            // 親を通過していない場合はターゲットへ移動
            if (!_hasPassedParent)
            {
                bool reached = StepMoveTowardsTarget(Time.deltaTime);
                // 親を通過したかどうかを更新
                // 通過判定がtrueになったフレームでは、StepMoveTowardsTargetが既に位置を_targetPosに設定しているので
                // このフレームでは追加移動は不要（次のフレームから移動を続ける）
                _hasPassedParent = reached;
            }
            else
            {
                // 親を通過した後は、同じ方向に移動し続ける
                // 通過判定がtrueになったフレームでは既に移動済みなので、次のフレームからここが実行される
                transform.position += _direction * _speed * Time.deltaTime;
            }

            // 画面外に出たら消える
            if (_mainCamera != null)
            {
                CheckIfOutOfBounds();
            }

            // 次フレーム用に現在の位置を保存
            _previousPosition = transform.position;
        }

        /// <summary>
        /// 画面外に出ているかチェックして、出ていたら破棄
        /// </summary>
        private void CheckIfOutOfBounds()
        {
            // 初期化が完了するまでチェックしない
            if (!_isInitialized) return;

            // 親を通過するまでは画面外判定を行わない
            if (!_hasPassedParent) return;

            Vector3 viewportPos = _mainCamera.WorldToViewportPoint(transform.position);

            // z が負（カメラの後ろ）なら無視
            if (viewportPos.z < 0f)
            {
                Debug.LogWarning($"[NormalNoteBulletObj] カメラの後ろにいます '{gameObject.name}', viewportPos={viewportPos}");
                return;
            }

            // 画面外判定（マージン 0.2f）
            float margin = 0.2f;
            if (viewportPos.x < -margin || viewportPos.x > 1f + margin ||
                viewportPos.y < -margin || viewportPos.y > 1f + margin)
            {
                Debug.LogWarning($"[NormalNoteBulletObj] 画面外に検出 '{gameObject.name}', viewportPos={viewportPos}, worldPos={transform.position}");
                _bulletRoot.CompleteNote();
            }
        }
    }
}

