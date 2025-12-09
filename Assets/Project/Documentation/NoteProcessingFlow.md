# Note処理の流れ

このドキュメントでは、ゲーム内のNote（ノーツ）がどのような順番で処理されるかを説明します。

## 全体の流れ

Noteの処理は以下の順番で行われます：

1. **準備段階**：ノーツの配置と設定
2. **アクティベーション**：音楽に合わせてノーツが出現
3. **移動・更新**：ノーツが移動や更新処理を行う
4. **衝突判定**：プレイヤーとの衝突を検出
5. **判定・スコア処理**：ノーツの種類に応じた判定とスコア更新
6. **クリーンアップ**：ノーツの削除

---

## 1. 準備段階（ノーツの配置と設定）

### 1-1. ノーツの配置
- Unityエディタでノーツのプレハブをシーンに配置
- 各ノーツには `INoteBase` または `INoteInteractive` インターフェースを実装したコンポーネントが付いている
- ノーツの親オブジェクトに `NoteActivationOnMusic` コンポーネントが付いている

### 1-2. ノーツのパラメータ設定
各ノーツには以下の情報が設定されています：

**基本パラメータ（INoteBase）**
- `timeOnMusic`：ノーツが音楽的に存在するべき時間（秒）
- `timeToJudge`：ノーツが表示されてから判定されるまでの時間（秒）
- `scoreDownAmount`：スコア減少量

**インタラクティブパラメータ（INoteInteractive）**
- `scoreUpAmount`：スコア増加量
- `gapTimeJust`：Just判定の時間差（秒）
- `gapTimeGood`：Good判定の時間差（秒）
- `gapTimeMiss`：Miss判定の時間差（秒）

### 1-3. ゲーム開始の準備
```51:62:Assets/Project/Scripts/Game/GameManager.cs
        private IEnumerator GameStartCoroutine()
        {
            // 指定秒数待機
            yield return new WaitForSecondsRealtime(_gameStartDelay);

            // ゲーム開始フラグを立てる
            _isGameStarted.Value = true;

            // 音楽を再生開始
            if (MusicManager.Instance.musicData != null && MusicManager.Instance.musicData.musicAudioClip != null)
            {
                MusicManager.Instance.PlayMusic(MusicManager.Instance.musicData.musicAudioClip);
            }
```

- GameManagerが3秒待機後、音楽を再生開始
- `elapsedTimeOnMusic`（音楽の経過時間）の更新を開始

---

## 2. アクティベーション（ノーツの出現）

### 2-1. アクティベーションのタイミング計算
```30:34:Assets/Project/Scripts/Note/NoteActivationOnMusic.cs
                    // それぞれのノーツのタイミングでアクティベート
                    // timeOffsetを適用: プラス値はノートを早く（音楽が遅れている）、マイナス値はノートを遅く（音楽が進んでいる）
                    float timeOffset = SettingManager.Instance != null
                        ? SettingManager.Instance.GetTimeOffset()
                        : 0f;
                    float activationTime = noteBase.timeOnMusic - noteBase.timeToJudge - timeOffset;
```

- 各ノーツの `activationTime` = `timeOnMusic - timeToJudge - timeOffset`
- これにより、判定タイミングの `timeToJudge` 秒前にノーツが出現する

### 2-2. アクティベーションの実行
```37:40:Assets/Project/Scripts/Note/NoteActivationOnMusic.cs
                    Project.Game.GameManager.Instance.elapsedTimeOnMusic
                        .Where(elapsedTime => elapsedTime >= activationTime && !_activatedIndices.Contains(index))
                        .Subscribe(_ => ActivateChild(child, index))
                        .AddTo(this);
```

- `elapsedTimeOnMusic` が `activationTime` に達したら、そのノーツをアクティブ化
- ノーツは最初は非アクティブで存在しているため、アクティブ化すると画面に表示される

```54:60:Assets/Project/Scripts/Note/NoteActivationOnMusic.cs
        private void ActivateChild(Transform child, int index)
        {
            _activatedIndices.Add(index);
            child.gameObject.SetActive(true);

            Debug.Log($"{gameObject.name}: Activated child {child.name} at time {_noteBases[index].timeOnMusic - _noteBases[index].timeToJudge}");
        }
```

---

## 3. 移動・更新（ノーツの動作）

### 3-1. ノーツの種類による違い

ノーツには大きく2種類の弾があります：
- **NormalBullet**：通常弾（`INoteBase` を持つノーツ）
- **InteractiveBullet**：インタラクティブ弾（`INoteInteractive` を持つノーツ）

**NormalBullet（通常弾）の場合**
```38:55:Assets/Project/Scripts/Note/Bullet/NormalBullet/NormalBulletMove.cs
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
```

- 初期化時に親（マーカー）までの距離を計算
- 速度 = 距離 ÷ `timeToJudge` で、正確に `timeToJudge` 秒後にマーカーに到達するように調整
- 毎フレーム親の方向に移動

**InteractiveBullet（インタラクティブ弾）の場合**
```25:45:Assets/Project/Scripts/Note/Bullet/InteractiveBullet/InteractiveBulletMove.cs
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
```

- NormalBulletと同様に親（ImpactNoteやChainNote）に向かって移動
- 速度計算はNormalBulletと同じ：距離 ÷ `timeToJudge`
- **重要な違い**：親に到達したら自動的に消える（画面外判定なし）

**InteractiveBulletが親から取得する情報**
```10:15:Assets/Project/Scripts/Note/Bullet/InteractiveBullet/InteractiveBulletRoot.cs
    public class InteractiveBulletRoot : BaseBulletRoot
    {
        // 親のINoteInteractiveからscoreDownAmountを取得してoverride
        public override int scoreDownAmount => GetComponentInParent<INoteInteractive>()?.scoreDownAmount ?? 0;
        public override float timeToJudge => GetComponentInParent<INoteInteractive>()?.timeToJudge ?? 0f;
    }
```

- 親の `INoteInteractive` から `scoreDownAmount` と `timeToJudge` を取得
- ImpactNoteやChainNoteなどのインタラクティブノーツの子として動作

**ImpactNote（衝突ノーツ）の場合**
- 基本的に移動しないが、時間経過を監視
```58:59:Assets/Project/Scripts/Note/ImpactNotes/ImpactNoteRoot.cs
        /// <summary>
        /// ノーツが生成されてからの時間（秒）
```

### 3-2. NormalBulletとInteractiveBulletの違い

| 項目 | NormalBullet | InteractiveBullet |
|------|-------------|-------------------|
| **親ノーツ** | NormalNote系 | ImpactNote, ChainNote系 |
| **移動方法** | 親に向かって移動 | 親に向かって移動（同様） |
| **削除タイミング** | 画面外に出たら消える | 親に到達したら消える |
| **親通過判定** | 通過後も画面外まで存在 | 親到達で即座に削除 |
| **使用用途** | 避けるノーツ | タイミングよく判定するノーツ |

### 3-3. 画面外判定（NormalBulletのみ）
```88:116:Assets/Project/Scripts/Note/Bullet/NormalBullet/NormalBulletMove.cs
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
```

- 親を通過した後、画面外に出たら破棄される

---

## 4. 衝突判定（プレイヤーとの接触検出）

### 4-1. 衝突の検出
```22:38:Assets/Project/Scripts/Player/PlayerCollisionManager.cs
        private void Start()
        {
            this.OnCollisionEnter2DAsObservable()
                .Where(collision => collision.gameObject.CompareTag("Note"))
                .Subscribe(collision =>
            {
                if (collision.gameObject.TryGetComponent<INoteInteractive>(out var noteInteractive)) _noteInteractives.Add(noteInteractive);
                else if (collision.gameObject.TryGetComponent<INoteBase>(out var noteBase)) _noteBases.Add(noteBase);
            });
            this.OnCollisionExit2DAsObservable()
                .Where(collision => collision.gameObject.CompareTag("Note"))
                .Subscribe(collision =>
                {
                    if (collision.gameObject.TryGetComponent<INoteInteractive>(out var noteInteractive)) _noteInteractives.Remove(noteInteractive);
                    else if (collision.gameObject.TryGetComponent<INoteBase>(out var noteBase)) _noteBases.Remove(noteBase);
                });
        }
```

- プレイヤーがノーツに衝突すると、`PlayerCollisionManager` がノーツをリストに追加
- ノーツの種類によって `noteBases` または `noteInteractives` に分類される

### 4-2. ノーツの種類による違い

**NormalBullet（通常弾）**
- `INoteBase` を実装
- プレイヤーに当たると即座にスコア減少

**InteractiveBullet（インタラクティブ弾）**
```17:21:Assets/Project/Scripts/Note/Bullet/InteractiveBullet/InteractiveBulletCollision.cs
        protected override void OnPlayerEnter(PlayerCollisionManager player)
        {
            _bulletRoot.DecreaseScore(_bulletRoot.scoreDownAmount);
            _bulletRoot.CompleteNote();
        }
```

- **衝突時の処理**：NormalBulletと同様に、プレイヤーに当たると即座にスコア減少
- ただし、親ノーツ（ImpactNoteやChainNote）が正しいタイミングで判定されれば、親ノーツの判定が優先される
- ImpactNoteやChainNoteの子として機能し、視覚的なタイミングを提供する

**ImpactNote（衝突ノーツ）**
- `INoteInteractive` を実装
- プレイヤーが上にいて、**入力操作**を行った時に判定

---

## 5. 判定・スコア処理

### 5-1. NormalBullet（通常弾）の処理
```17:21:Assets/Project/Scripts/Note/Bullet/NormalBullet/NormalBulletCollision.cs
        protected override void OnPlayerEnter(PlayerCollisionManager player)
        {
            _bulletRoot.DecreaseScore(_bulletRoot.scoreDownAmount);
            _bulletRoot.CompleteNote();
        }
```

- プレイヤーに衝突した瞬間に以下を実行：
  1. スコア減少
  2. コンボリセット
  3. ノーツ削除

### 5-2. ImpactNote（衝突ノーツ）の処理

**衝突検出後の処理**
```78:86:Assets/Project/Scripts/Note/ImpactNotes/ImpactNoteRoot.cs
            this.OnTriggerEnter2DAsObservable()
                .Where(collision => collision.gameObject.CompareTag("Player"))
                .Select(collision => collision.gameObject.GetComponent<PlayerCollisionManager>())
                .Subscribe(player =>
                {
                    playerInteractSubscription = player.playerInteract.isInteracting
                        .Where(isInteracting => isInteracting)
                        .Subscribe(_ => JudgeNote()).AddTo(this);
                }).AddTo(this);
```

- プレイヤーが衝突範囲に入ると、入力操作を監視開始

**判定処理**
```109:133:Assets/Project/Scripts/Note/ImpactNotes/ImpactNoteRoot.cs
        public void JudgeNote()
        {
            if (_isJudged) return;
            _isJudged = true;

            float timeDiff = _elapsedTime - _timeToJudge;
            float absTimeDiff = Mathf.Abs(timeDiff);

            if (absTimeDiff <= _gapTimeJust)
            {
                JudgeJustNote();
            }
            else if (absTimeDiff <= _gapTimeGood)
            {
                JudgeGoodNote();
            }
            else if (absTimeDiff <= _gapTimeMiss)
            {
                JudgeMissNote();
            }
            else
            {
                _isJudged = false;
            }
        }
```

- ノーツが表示されてからの時間（`_elapsedTime`）と判定時間（`_timeToJudge`）の差を計算
- 時間差に応じて Just / Good / Miss のいずれかを判定

**判定結果による処理**
```136:158:Assets/Project/Scripts/Note/ImpactNotes/ImpactNoteRoot.cs
        private void JudgeJustNote()
        {
            Debug.Log("🎯 Just Hit!");
            ScoreManager.Instance.scoreData.IncreaseJust();
            IncreaseScore(_scoreUpAmount);
            CompleteNote();
        }

        private void JudgeGoodNote()
        {
            Debug.Log("🟢 Good Hit!");
            ScoreManager.Instance.scoreData.IncreaseGood();
            IncreaseScore((int)(_scoreUpAmount * 0.8f));
            CompleteNote();
        }

        private void JudgeMissNote()
        {
            Debug.Log("❌ Miss!");
            ScoreManager.Instance.scoreData.IncreaseMiss();
            DecreaseScore(_scoreDownAmount);
            CompleteNote();
        }
```

- **Just判定**：フルスコア + コンボ増加
- **Good判定**：80%スコア + コンボ増加
- **Miss判定**：スコア減少 + コンボリセット

### 5-3. タイムアウト処理
```66:69:Assets/Project/Scripts/Note/ImpactNotes/ImpactNoteRoot.cs
            Game.GameManager.Instance.elapsedTimeOnMusic
                .Where(elapsedTime => elapsedTime >= _timeOnMusic)
                .First()
                .Subscribe(_ => CompleteNote()).AddTo(this);
```

- 音楽の経過時間が `timeOnMusic` に達しても判定されていない場合は自動削除

---

## 6. クリーンアップ（ノーツの削除）

### 6-1. 削除タイミング
- プレイヤーに衝突した後（NormalBullet）
- 判定処理完了後（ImpactNote）
- 画面外に出た後（NormalBullet）
- タイムアウト後（ImpactNote）

### 6-2. 削除処理
```42:45:Assets/Project/Scripts/Note/Bullet/BaseBullet/BaseBulletRoot.cs
        public virtual void CompleteNote()
        {
            Destroy(gameObject);
        }
```

- `CompleteNote()` メソッドでノーツを削除

---

## まとめ

Note処理の流れを図示すると以下のようになります：

```
準備段階
  ↓
ノーツ配置・設定
  ↓
音楽開始（GameManager）
  ↓
アクティベーション（NoteActivationOnMusic）
  ├─ timeOnMusic - timeToJudge - timeOffset のタイミングで出現
  ↓
移動・更新（各ノーツのUpdate）
  ├─ NormalBullet: 親に向かって移動
  ├─ InteractiveBullet: 親に向かって移動（親到達で削除）
  └─ ImpactNote: 時間経過を監視
  ↓
衝突判定（PlayerCollisionManager）
  ├─ NormalBullet → noteBases に追加
  ├─ InteractiveBullet → noteBases に追加
  └─ ImpactNote → noteInteractives に追加
  ↓
判定・スコア処理
  ├─ NormalBullet: 即座にスコア減少
  └─ ImpactNote: 入力で Just/Good/Miss 判定
  ↓
クリーンアップ（CompleteNote）
  ↓
ノーツ削除（Destroy）
```

---

## 重要な概念

### timeOnMusic と timeToJudge の関係
- `timeOnMusic`：ノーツが音楽的に存在するべき時間（音楽の再生時間との対応）
- `timeToJudge`：ノーツが表示されてから判定されるまでの時間
- ノーツは `timeOnMusic - timeToJudge - timeOffset` のタイミングで出現
- 判定は `timeOnMusic` のタイミングで行われる（入力があった場合）

### ノーツの種類

1. **NormalBullet（通常弾）**
   - `INoteBase` を実装
   - 当たるとスコア減少
   - 親（マーカー）に向かって移動
   - 画面外に出たら削除

2. **InteractiveBullet（インタラクティブ弾）**
   - ImpactNoteやChainNoteの子として動作
   - 親に向かって移動し、親に到達したら削除
   - プレイヤーに当たるとスコア減少
   - 視覚的なタイミング提供が主な役割

3. **ImpactNote（衝突ノーツ）**
   - `INoteInteractive` を実装
   - InteractiveBulletを子として持つ
   - 入力操作で判定
   - Just/Good/Miss の判定あり

### 時間同期の仕組み
- `GameManager.elapsedTimeOnMusic` が音楽の再生時間を提供
- すべてのノーツはこの時間に基づいて動作
- `SettingManager.GetTimeOffset()` でタイミング調整が可能

---

## 補足：プログラミング初心者向けの説明

### イベント駆動型プログラミング
このゲームでは、UniRxというライブラリを使用して「イベント駆動型」のプログラミングを行っています。これは「何かが起こったら何かをする」という考え方です。

例：
- 「音楽の時間が〇〇秒になったら → ノーツを出現させる」
- 「プレイヤーが衝突範囲に入ったら → 入力操作を監視する」
- 「画面外に出たら → ノーツを削除する」

### インターフェース（契約）
ノーツには `INoteBase` や `INoteInteractive` という「契約」があります。これは「このノーツは必ず◯◯という機能を持っている」という約束です。

例えば：
- `INoteBase`：すべてのノーツが持つべき基本機能
  - `scoreDownAmount`：スコア減少量
  - `timeOnMusic`：音楽上の時間
  - `CompleteNote()`：ノーツを削除する機能

- `INoteInteractive`：入力判定が必要なノーツ
  - `JudgeNote()`：判定する機能
  - `gapTimeJust` など：判定タイミングの設定

このように契約があることで、コードが「このノーツが持っている機能を呼び出すだけ」で動作するようになります。

---

## 補足：InteractiveBulletについて

### InteractiveBulletとは
`InteractiveBullet` は、**ImpactNoteやChainNoteなどのインタラクティブノーツの子要素**として存在する弾です。

### NormalBulletとの違い
- **親ノーツ**：InteractiveBulletは `INoteInteractive` を持つノーツ（ImpactNote、ChainNoteなど）の子
- **削除タイミング**：NormalBulletは画面外に出るまで削除されないが、InteractiveBulletは親に到達したら即座に削除される
- **役割**：ImpactNoteやChainNoteのタイミングを視覚的に示すため、親ノーツに向かって移動する

### InteractiveBulletの動作イメージ

```
InteractiveBulletの動作フロー：

1. ImpactNote/ChainNoteが出現
   ↓
2. InteractiveBulletが親から一定距離離れた場所から親に向かって飛ぶ
   ↓
3. 親（ImpactNote/ChainNote）に到達
   ↓
4. InteractiveBulletが削除される
   ↓
5. プレイヤーは適切なタイミングで入力判定を行う（ImpactNoteの場合）
```

このように、InteractiveBulletは「いつ判定するべきか」を視覚的に伝える役割を担っています。プレイヤーはInteractiveBulletが親ノーツに到達したタイミングで入力をすることで、Just判定を狙うことができます。

