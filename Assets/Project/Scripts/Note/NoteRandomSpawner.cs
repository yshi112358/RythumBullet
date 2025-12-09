using UnityEngine;
using Project.Note.Bullet;

namespace Project.Note
{
    /// <summary>
    /// NormalBulletをランダムな位置と角度で自動生成するSpawner
    /// </summary>
    public class NoteRandomSpawner : MonoBehaviour
    {
        [Header("プレハブ設定")]
        [SerializeField] private GameObject _normalBulletPrefab;
        
        [Header("自動生成設定")]
        [SerializeField] private bool _autoSpawn = true;
        [SerializeField] private float _startDelay = 0f;
        [SerializeField] private float _spawnInterval = 2f;
        
        [Header("生成位置設定")]
        [SerializeField] private float _spawnZ = 0f;
        [SerializeField] private float _spawnMargin = 1f; // 画面端からのマージン
        
        [Header("ターゲット設定")]
        [SerializeField] private Transform _targetTransform; // ターゲット位置（プレイヤーなど）
        [SerializeField] private bool _usePlayerAsTarget = true; // プレイヤーを自動検索
        [SerializeField] private Vector3 _targetPosition = Vector3.zero; // ターゲット位置（固定の場合）
        
        [Header("生成範囲設定")]
        [SerializeField] private bool _spawnFromScreenEdge = true; // 画面端から生成
        [SerializeField] private float _randomRadius = 10f; // ランダム半径（画面端を使用しない場合）
        
        private Camera _mainCamera;
        private Transform _playerTransform;

        private void Awake()
        {
            _mainCamera = Camera.main;
            if (_mainCamera == null)
            {
                Debug.LogWarning("NoteRandomSpawner: Main Camera が見つかりません。");
            }

            if (_usePlayerAsTarget)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    _playerTransform = player.transform;
                }
                else
                {
                    Debug.LogWarning("NoteRandomSpawner: Player タグのオブジェクトが見つかりません。");
                }
            }

            if (_targetTransform == null && !_usePlayerAsTarget)
            {
                Debug.LogWarning("NoteRandomSpawner: ターゲットが設定されていません。");
            }
        }

        private void Start()
        {
            if (_autoSpawn)
            {
                InvokeRepeating(nameof(SpawnRandomNormalBullet), _startDelay, _spawnInterval);
            }
        }

        private void OnDisable()
        {
            CancelInvoke(nameof(SpawnRandomNormalBullet));
        }

        /// <summary>
        /// ランダムな位置にNormalBulletを生成
        /// </summary>
        public void SpawnRandomNormalBullet()
        {
            if (_normalBulletPrefab == null)
            {
                Debug.LogWarning("NoteRandomSpawner: NormalBulletプレハブが設定されていません。");
                return;
            }

            // ターゲット位置を決定（親の位置 = 弾が向かう先）
            Vector3 targetPos = GetTargetPosition();
            
            // ランダムな生成位置を決定（子の初期位置 = 弾の生成元）
            Vector3 spawnPos = GetRandomSpawnPosition();
            
            // プレハブを生成（親をターゲット位置に配置）
            GameObject bulletRootObj = Instantiate(_normalBulletPrefab, targetPos, Quaternion.identity);
            bulletRootObj.name = _normalBulletPrefab.name + "_inst";
            
            // NormalBulletRootを取得
            NormalBulletRoot bulletRoot = bulletRootObj.GetComponent<NormalBulletRoot>();
            if (bulletRoot == null)
            {
                Debug.LogError("NoteRandomSpawner: NormalBulletRootコンポーネントが見つかりません。");
                Destroy(bulletRootObj);
                return;
            }

            // 子のNormalBulletMoveを取得（通常は子オブジェクトにある）
            NormalBulletMove bulletMove = bulletRootObj.GetComponentInChildren<NormalBulletMove>();
            if (bulletMove != null)
            {
                // 親からランダムな生成位置への方向を計算
                Vector3 directionFromParent = (spawnPos - targetPos).normalized;
                
                // 子の初期位置を設定
                // NormalBulletMoveのInitializeBulletでComputeInitialPositionFromParentが呼ばれると、
                // 親から子への方向にdistanceRatio（デフォルト10f）分離れた位置に移動される
                // そのため、生成位置に近づけるために、親から生成位置方向に距離倍率分離れた位置に子を配置する
                // ただし、生成位置が距離倍率より遠い場合は、生成位置に近い位置に配置する
                Transform bulletMoveTransform = bulletMove.transform;
                
                // NormalBulletMoveのデフォルトのdistanceRatio（10f）
                float distanceRatio = 10f;
                float distanceFromParent = Vector3.Distance(spawnPos, targetPos);
                
                // 生成位置が距離倍率より遠い場合は、生成位置に近い位置に配置
                // そうでない場合は、距離倍率分離れた位置に配置（ComputeInitialPositionFromParentで調整される）
                float targetDistance = Mathf.Max(distanceRatio, distanceFromParent);
                Vector3 childInitialPos = targetPos + directionFromParent * targetDistance;
                
                bulletMoveTransform.position = childInitialPos;
                
                // Start()が呼ばれると、InitializeBullet()内でComputeInitialPositionFromParentが呼ばれ、
                // 親から現在の方向（子の位置方向 = 生成位置方向）にdistanceRatio分離れた位置に移動される
                // これにより、生成位置に近い位置から親に向かって移動が開始される
            }
        }

        /// <summary>
        /// ターゲット位置を取得
        /// </summary>
        private Vector3 GetTargetPosition()
        {
            if (_usePlayerAsTarget && _playerTransform != null)
            {
                return _playerTransform.position;
            }
            
            if (_targetTransform != null)
            {
                return _targetTransform.position;
            }
            
            return _targetPosition;
        }

        /// <summary>
        /// ランダムな生成位置を取得
        /// </summary>
        private Vector3 GetRandomSpawnPosition()
        {
            if (_spawnFromScreenEdge && _mainCamera != null)
            {
                return GetRandomScreenEdgePosition();
            }
            else
            {
                return GetRandomRadiusPosition();
            }
        }

        /// <summary>
        /// 画面端のランダム位置を取得
        /// </summary>
        private Vector3 GetRandomScreenEdgePosition()
        {
            // spawnZ におけるスクリーン四隅を計算
            float distance = Mathf.Abs(_mainCamera.transform.position.z - _spawnZ);
            Vector3 bottomLeft = _mainCamera.ScreenToWorldPoint(new Vector3(0f, 0f, distance));
            Vector3 topRight = _mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, distance));

            float left = bottomLeft.x;
            float right = topRight.x;
            float bottom = bottomLeft.y;
            float top = topRight.y;

            Vector3 pos = Vector3.zero;
            int side = Random.Range(0, 4);
            
            switch (side)
            {
                case 0: // 左端
                    pos.x = left - _spawnMargin;
                    pos.y = Random.Range(bottom, top);
                    break;
                case 1: // 右端
                    pos.x = right + _spawnMargin;
                    pos.y = Random.Range(bottom, top);
                    break;
                case 2: // 上端
                    pos.y = top + _spawnMargin;
                    pos.x = Random.Range(left, right);
                    break;
                case 3: // 下端
                    pos.y = bottom - _spawnMargin;
                    pos.x = Random.Range(left, right);
                    break;
            }
            
            pos.z = _spawnZ;
            return pos;
        }

        /// <summary>
        /// ターゲット位置を中心としたランダム半径位置を取得
        /// </summary>
        private Vector3 GetRandomRadiusPosition()
        {
            Vector3 targetPos = GetTargetPosition();
            float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            float radius = Random.Range(_randomRadius * 0.5f, _randomRadius);
            
            Vector3 pos = targetPos + new Vector3(
                Mathf.Cos(angle) * radius,
                Mathf.Sin(angle) * radius,
                _spawnZ
            );
            
            return pos;
        }

        /// <summary>
        /// 外部から自動生成を開始
        /// </summary>
        public void StartAutoSpawn()
        {
            CancelInvoke(nameof(SpawnRandomNormalBullet));
            InvokeRepeating(nameof(SpawnRandomNormalBullet), 0f, _spawnInterval);
        }

        /// <summary>
        /// 外部から自動生成を停止
        /// </summary>
        public void StopAutoSpawn()
        {
            CancelInvoke(nameof(SpawnRandomNormalBullet));
        }
    }
}

