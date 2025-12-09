## Player 処理の流れ

このドキュメントでは、`Assets/Project/Scripts/Player/Player.cs` の処理を NoteProcessingFlow.md と同様の構成で説明します。

### 概要
- **目的**: プレイヤーの移動（マウス/ゲームパッド）、射撃（連射管理）、ブリンク、照準更新を統合制御。
- **主な外部依存**:
  - `UnityEngine.InputSystem`（Gamepad 入力）
  - `Physics2D.Raycast`（照準位置決め）
  - `PlayerBulletManager`, `PlayerBullet`（弾のプーリング）
  - `Resources/Reticle`（照準プレハブ）

---

## 1. 準備（フィールド・設定値）
- **移動境界**: `upperRight`, `lowerLeft` — 画面内の移動範囲を制限。
- **入力管理**: マウス座標（スクリーン/ワールド）と前フレーム値、`Gamepad.current` を参照する `gamepad`。
- **移動・射撃パラメータ**: `deadzone`, `playerSpeed`, `bulletSpeed`, `shootInterval`, `shootTimer`。
- **照準関連**: `RayOrigin`（レイ発射起点）, `Reticle`（未設定なら `Resources.Load("Reticle")` で生成）。
- **ブリンク（移動ノーツ）**: `isMoveNoteMoving`, `blinkAcceleration`, `blinkVelocity`, `initialAcceleration`, `initialVelocity`, `count`。

```8:26:Assets/Project/Scripts/Player/Player.cs
public Vector2 upperRight, lowerLeft;//画面内外の境界
//mouse操作
private Camera cam;
private Vector2 MousePos;
private Vector3 WorldMousePos;
private Vector3 previousWorldMousePos;
//gamepad操作
[HideInInspector]
UnityEngine.InputSystem.Gamepad gamepad;
private Vector3 previousWorldPlayerPos;
[HideInInspector]
public float deadzone;
public float playerSpeed;
public float bulletSpeed;
public float shootInterval;
    
public Transform RayOrigin;
public GameObject Reticle;
float shootTimer = 0f;
```

## 2. 初期化（Start）
- カメラとマウス座標の初期化。
- ゲームパッド移動用の前フレーム自機座標の初期化。
- `Reticle` が未割当なら `Resources/Reticle` から生成。

```33:46:Assets/Project/Scripts/Player/Player.cs
void Start()
{
    //mouse操作
    cam = Camera.main;
    WorldMousePos = transform.position;
    previousWorldMousePos = WorldMousePos;
    //gamepad操作
    previousWorldPlayerPos = transform.position;
    if (Reticle == null)
    {
        Reticle = Instantiate((GameObject)Resources.Load("Reticle"));
    }
}
```

## 3. 入力と移動

### 3-1. マウス移動（PlayerMoveMouse）
- マウスのワールド座標変化量（現在−前フレーム）を自機座標に加算。
- ブリンク中は無効化。
- x/y それぞれ境界内に収まる場合のみ座標を更新。

```47:65:Assets/Project/Scripts/Player/Player.cs
void PlayerMoveMouse()
{
    if (isMoveNoteMoving) return;
    Vector2 pos = transform.position;
    Vector2 nextPlayerPos = transform.position + WorldMousePos - previousWorldMousePos;
    if (nextPlayerPos == pos) return;
    //x軸でのオーバーを防ぐ
    if (nextPlayerPos.x >= lowerLeft.x && nextPlayerPos.x <= upperRight.x)
    {
        pos.x = nextPlayerPos.x;
        transform.position = pos;
    }
    //y軸でのオーバーを防ぐ
    if (nextPlayerPos.y >= lowerLeft.y && nextPlayerPos.y <= upperRight.y)
    {
        pos.y = nextPlayerPos.y;
        transform.position = pos;
    }
}
```

### 3-2. ゲームパッド移動（PlayerMoveGamepad）
- `leftStick` 入力を取得し、`deadzone` 未満は無視。
- `leftTrigger` 押下中は速度 0.5 倍に減速。
- `playerSpeed × deltaTime` を用いた積分で次位置を算出し、境界チェック後に更新。
- ブリンク中は無効化。

```66:88:Assets/Project/Scripts/Player/Player.cs
void PlayerMoveGamepad()
{
    if (isMoveNoteMoving) return;
    Vector3 pos = transform.position;
    Vector3 stickDirection;
    float reduce = 1f;
    if (gamepad != null) stickDirection = gamepad.leftStick.ReadValue();
    else return;
    if (stickDirection.magnitude < deadzone) return;
    if (gamepad.leftTrigger.isPressed) reduce = 0.5f;
    Vector3 nextPlayerPos = stickDirection.normalized * playerSpeed * reduce * Time.deltaTime  + previousWorldPlayerPos;
    if (nextPlayerPos == pos) return;
    if (nextPlayerPos.x >= lowerLeft.x && nextPlayerPos.x <= upperRight.x)
    {
        pos.x = nextPlayerPos.x;
        transform.position = pos;
    }
    if (nextPlayerPos.y >=  lowerLeft.y && nextPlayerPos.y <= upperRight.y)
    {
        pos.y = nextPlayerPos.y;
        transform.position = pos;
    }
}
```

## 4. 照準更新（ReticleMove）
- `RayOrigin` から上方向に 2D レイキャスト。
- ヒットなし: 自機の x ＋ 画面上端 y に照準を配置。
- 敵（`tag == "Enemy"`）にヒット: その敵の y 高さに照準を配置。
- 敵以外にヒット: 画面上端に配置。

```89:108:Assets/Project/Scripts/Player/Player.cs
void ReticleMove()
{ 
    RaycastHit2D hit = Physics2D.Raycast(RayOrigin.transform.position, Vector2.up);
    if (hit.collider == null)
    { 
        Vector2 reticlePos = new Vector2(transform.position.x, upperRight.y);
        Reticle.transform.position = reticlePos;
        return;
    }
    
    if (hit.collider.gameObject.CompareTag("Enemy"))
    {
        Vector2 reticlePos = new Vector2(transform.position.x, hit.collider.gameObject.transform.position.y);
        Reticle.transform.position = reticlePos;
    }
    else
    { 
        Vector2 reticlePos = new Vector2(transform.position.x, upperRight.y);
        Reticle.transform.position = reticlePos;
    }
}
```

## 5. ブリンク（Blink）
- 現在の `blinkVelocity` で位置を更新し、`blinkAcceleration` で速度を減衰。
- 境界外に出る軸はその軸のみ元の座標を維持して補正。
- `count >= (int)(initialVelocity / initialAcceleration)` で完了し、`isMoveNoteMoving = false`。

```110:132:Assets/Project/Scripts/Player/Player.cs
void Blink()
{ 
    Vector2 nextPlayerPos = (Vector2)transform.position + blinkVelocity * Time.deltaTime;
    if (!(nextPlayerPos.x >= lowerLeft.x && nextPlayerPos.x <= upperRight.x))
    {
        nextPlayerPos.x = transform.position.x;
    }

    if (!(nextPlayerPos.y >= lowerLeft.y && nextPlayerPos.y <= upperRight.y))
    { 
        nextPlayerPos.y = transform.position.y;
    }
    
    transform.position = nextPlayerPos;
    blinkVelocity -= blinkAcceleration;
    count++;
    if (count >= (int)(initialVelocity/initialAcceleration))
    {
        Debug.Log("a");
        count = 0;
        isMoveNoteMoving = false;
    }
}
```

ブリンク開始トリガ（Update 内）:
```181:189:Assets/Project/Scripts/Player/Player.cs
if (Input.GetMouseButtonDown(1) && !isMoveNoteMoving)
{
    float deg = 0;
    blinkVelocity = new Vector2(Mathf.Cos(deg * Mathf.Deg2Rad), Mathf.Sin(deg * Mathf.Deg2Rad));
    blinkVelocity *= initialVelocity;
    blinkAcceleration = new Vector2(Mathf.Cos(deg * Mathf.Deg2Rad), Mathf.Sin(deg * Mathf.Deg2Rad));
    blinkAcceleration *= initialAcceleration;
    isMoveNoteMoving = true;
}
```

## 6. 射撃（Shoot と連射管理）
- `PlayerBulletManager.PBMInstance.GetBullet()` で弾をプールから取得。
- 弾の位置を自機位置、回転を Z=90° に設定。
- `PlayerBullet` に `bulletSpeed` を渡し、`DeleteIn(1f)` で一定時間後にプール返却。

```133:143:Assets/Project/Scripts/Player/Player.cs
void Shoot()
{
    GameObject bullet = PlayerBulletManager.PBMInstance.GetBullet();
    bullet.transform.position = transform.position;
    bullet.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
    PlayerBullet PB = bullet.GetComponent<PlayerBullet>();
    //PB.RB.linearVelocity = new Vector2(0f, bulletSpeed);//rigidbodyで動かす
    PB.bulletSpeed = bulletSpeed;
    //敵にぶつからなかったら引数の秒数の後poolに戻す
    PB.DeleteIn(1f);
}
```

連射管理（Update 内）:
```161:179:Assets/Project/Scripts/Player/Player.cs
//shoot
if (gamepad != null)
{
    if (gamepad.rightTrigger.isPressed) shootTimer += Time.deltaTime;
    if (shootTimer >= shootInterval)
    {
        Shoot();
        shootTimer = 0f;
    }
}
else
{
    if (Input.GetMouseButton(0)) shootTimer += Time.deltaTime;
    if (shootTimer >= shootInterval)
    {
        Shoot();
        shootTimer = 0f;
    }
}
```

## 7. メインループ（Update）
- 入力ソース切替:
  - ゲームパッドがあれば `PlayerMoveGamepad()` 実行し、`previousWorldPlayerPos` を更新。
  - なければマウス座標を更新し、左クリック押下中に `PlayerMoveMouse()`。
- 連射間隔管理:
  - Pad: 右トリガー押下中に `shootTimer` 加算、`shootInterval` 到達で `Shoot()`。
  - Mouse: 左クリック押下中に `shootTimer` 加算、同様に射撃。
- ブリンク開始:
  - 右クリック押下 かつ 非ブリンク中に、`initialVelocity`/`initialAcceleration` からベクトルを初期化して開始。
- ブリンク更新と照準更新:
  - `isMoveNoteMoving` 中は `Blink()` を毎フレーム実行。
  - 最後に `ReticleMove()` を実行。

```144:196:Assets/Project/Scripts/Player/Player.cs
void Update()
{
    gamepad = Gamepad.current;
    if (gamepad != null)
    {
        PlayerMoveGamepad();
        previousWorldPlayerPos = transform.position;
    }
    else
    {
        //gamepadがなかったらmouse操作
        MousePos = Input.mousePosition;
        WorldMousePos = Camera.main.ScreenToWorldPoint(MousePos);
        if (Input.GetMouseButton(0)) PlayerMoveMouse();
        previousWorldMousePos = WorldMousePos;
    }

    // 射撃（上記セクション 6 を参照）

    if (isMoveNoteMoving)
    {
        Blink();
    }
    ReticleMove();
}
```

---

---

## 8. 設定・使用上のメモ
- シーン内のプレイヤーに対し、`upperRight` / `lowerLeft` を画面境界に合わせて設定してください。
- `RayOrigin` は自機の上方向にレイを撃ちたい位置（スプライト上端など）を指定します。
- `Reticle` を事前にアサインしない場合、`Resources/Reticle` という名前でプリファブを `Resources` フォルダに用意してください。
- 敵オブジェクトには `Enemy` タグを付与することで照準追従が有効になります。

## 9. 変更影響範囲
- 弾周りは `PlayerBulletManager` / `PlayerBullet` 実装に依存します。
- 入力は `Unity Input System` を使用しているため、同パッケージの有効化が必要です。



---

## 関数詳細

### Start()
- **役割**: 入力・座標の初期化、照準の生成。
- **引数/戻り値**: なし / なし
- **呼び出し元**: Unity ライフサイクル（開始時）
- **副作用**:
  - `cam`, `WorldMousePos`, `previousWorldMousePos`, `previousWorldPlayerPos` を初期化
  - `Reticle` 未設定なら `Resources/Reticle` から `Instantiate`
- **注意点**:
  - `Resources` フォルダに `Reticle` プリファブが必要。

### PlayerMoveMouse()
- **役割**: マウス移動による自機位置の更新。
- **引数/戻り値**: なし / なし
- **前提条件**: `isMoveNoteMoving == false`
- **処理フロー**:
  1. `nextPlayerPos = transform.position + (WorldMousePos - previousWorldMousePos)`
  2. x 軸が境界内なら `pos.x` を更新
  3. y 軸が境界内なら `pos.y` を更新
  4. `transform.position = pos`
- **エッジケース**:
  - マウスが静止（差分ゼロ）の場合は早期 return。
  - 境界外へ出る方向成分は無視される。

### PlayerMoveGamepad()
- **役割**: ゲームパッド（左スティック）による自機位置の更新。
- **引数/戻り値**: なし / なし
- **前提条件**: `gamepad != null`, `isMoveNoteMoving == false`
- **処理フロー**:
  1. `stickDirection = gamepad.leftStick.ReadValue()`
  2. `magnitude < deadzone` なら return
  3. `reduce = gamepad.leftTrigger.isPressed ? 0.5f : 1f`
  4. `nextPlayerPos = normalized(stick) * playerSpeed * reduce * dt + previousWorldPlayerPos`
  5. x/y それぞれ境界内なら更新し `transform.position` を適用
- **注意点**:
  - `previousWorldPlayerPos` は `Update()` で毎フレーム更新される（積分の基準）。

### ReticleMove()
- **役割**: 上方向レイによる照準位置の自動決定。
- **引数/戻り値**: なし / なし
- **処理フロー**:
  1. `hit = Physics2D.Raycast(RayOrigin.position, Vector2.up)`
  2. `hit == null` → `(x: 自機, y: 上端)`
  3. `hit.tag == Enemy` → `(x: 自機, y: 敵の y)`
  4. それ以外 → `(x: 自機, y: 上端)`
- **副作用**: `Reticle.transform.position` を変更
- **注意点**:
  - 敵は `Enemy` タグ必須。
  - `RayOrigin` の位置が照準の決定に影響。

### Blink()
- **役割**: 等加速度での短時間ダッシュ（ブリンク）更新。
- **引数/戻り値**: なし / なし
- **前提条件**: `isMoveNoteMoving == true`
- **処理フロー**:
  1. `next = current + blinkVelocity * dt`
  2. x/y それぞれ境界外になる場合はその軸のみ現値維持
  3. `transform.position = next`
  4. `blinkVelocity -= blinkAcceleration`
  5. `count++` → `count >= (int)(initialVelocity/initialAcceleration)` で終了（`isMoveNoteMoving=false`）
- **注意点**:
  - `initialVelocity` と `initialAcceleration` の比がフレーム数の上限。
  - 減速方向ベクトルは開始時に角度 `deg` から決定（現行は 0° 固定）。

### Shoot()
- **役割**: 弾をプールから取得して発射設定。
- **引数/戻り値**: なし / なし
- **処理フロー**:
  1. `bullet = PlayerBulletManager.PBMInstance.GetBullet()`
  2. 位置 = 自機位置、回転 = Z:90°
  3. `PlayerBullet` コンポーネントに `bulletSpeed` を設定
  4. `DeleteIn(1f)` を呼び出し、ヒットしない場合の寿命管理
- **注意点**:
  - 発射方向は `PlayerBullet` 実装に依存（ここでは速度のみ設定）。
  - プールが枯渇した場合の挙動は `PlayerBulletManager` 側に依存。

### Update()
- **役割**: 毎フレームの入力処理、射撃間隔、ブリンク・照準更新の統括。
- **主な処理**:
  - 入力源切替: `gamepad` の有無で `PlayerMoveGamepad`/`PlayerMoveMouse`
  - 射撃タイマー: 入力押下中に `shootTimer += dt` → 閾値で `Shoot()`
  - ブリンク開始: 右クリックで速度・加速度を初期化して開始
  - ブリンク更新: `isMoveNoteMoving` 中のみ `Blink()`
  - 照準更新: 毎フレーム末尾で `ReticleMove()`
- **注意点**:
  - マウス移動は「左クリック押下中」のみ反映（現仕様）。
  - Gamepad を優先し、未接続時のみマウス処理にフォールバック。

