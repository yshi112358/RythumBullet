# 音楽システム フローチャート

## 1. クラス構造と関係性

```mermaid
graph TB
    %% データクラス
    MusicData[MusicData<br/>ScriptableObject<br/>- musicName<br/>- musicBPM<br/>- musicAudioClip<br/>- musicNotesManager]
    
    %% インターフェース
    ISoundPlayable[ISoundPlayable<br/>Interface<br/>+ PlaySound<br/>+ StopSound<br/>+ audioSource<br/>+ audioClip]
    
    %% ゲーム音楽システム
    MusicManager[MusicManager<br/>Singleton<br/>+ SetMusicData<br/>+ SetMusic<br/>+ PlayMusic<br/>+ audioSource]
    MusicPlayer[MusicPlayer<br/>ISoundPlayable実装<br/>+ PlaySound<br/>+ StopSound]
    
    %% BGMシステム
    BGMManager[BGMManager<br/>Singleton<br/>+ GetBGMPlayer<br/>+ ChangeBGM<br/>+ PlayBGM<br/>+ StopBGM]
    BGMPlayer[BGMPlayer<br/>ISoundPlayable実装<br/>+ PlaySound<br/>+ StopSound<br/>+ FadeInBGM<br/>+ FadeOutBGM]
    
    %% SEシステム
    SEManager[SEManager<br/>Singleton<br/>+ GetSEPlayer]
    SEPlayer[SEPlayer<br/>ISoundPlayable実装<br/>+ PlaySound<br/>+ StopSound]
    
    %% シーン間データ転送
    SceneDataTransfer[SceneDataTransfer<br/>+ SetMusicData<br/>+ selectedMusicData]
    
    %% ゲーム管理
    GameManager[GameManager<br/>+ elapsedTimeOnMusic<br/>ReadOnlyReactiveProperty]
    
    %% ノート管理
    NoteActivationOnMusic[NoteActivationOnMusic<br/>音楽進行に合わせて<br/>ノートをアクティベート]
    
    %% 関係性
    MusicData -->|使用| MusicManager
    MusicManager -->|管理| MusicPlayer
    MusicPlayer -.->|実装| ISoundPlayable
    BGMPlayer -.->|実装| ISoundPlayable
    SEPlayer -.->|実装| ISoundPlayable
    BGMManager -->|管理| BGMPlayer
    SEManager -->|管理| SEPlayer
    SceneDataTransfer -->|転送| MusicData
    MusicManager -->|参照| GameManager
    GameManager -->|通知| NoteActivationOnMusic
    
    style MusicData fill:#E8F5E9
    style ISoundPlayable fill:#FFF3E0
    style MusicManager fill:#E3F2FD
    style BGMManager fill:#E3F2FD
    style SEManager fill:#E3F2FD
    style GameManager fill:#F3E5F5
```

## 2. ゲーム音楽再生フロー（MusicManager）

```mermaid
flowchart TD
    Start([ゲーム開始]) --> SelectScene[ステージ選択シーン]
    
    SelectScene --> SelectMusic{SelectMusicButton<br/>クリック}
    SelectMusic -->|MusicDataを選択| SetTransfer[SceneDataTransfer<br/>.SetMusicData]
    
    SetTransfer -->|MusicData保存| LoadGame[ゲームシーンへ遷移]
    
    LoadGame -->|SceneManager.LoadScene| LoadingScene[Loadingシーン表示]
    LoadingScene -->|3秒待機| LoadGameScene[ゲームシーン読み込み]
    
    LoadGameScene --> GameStart[ゲームシーン開始]
    
    GameStart --> GetMusicData{SceneDataTransfer<br/>.selectedMusicData取得}
    
    GetMusicData -->|MusicData取得| SetMusicData[MusicManager.Instance<br/>.SetMusicData]
    
    SetMusicData -->|_musicData保存| SetAudio[MusicManager.SetMusic<br/>AudioClip設定]
    
    SetAudio -->|audioSource.clip設定| PlayMusic[MusicManager.PlayMusic<br/>音楽再生開始]
    
    PlayMusic -->|audioSource.Play| StartGameManager[GameManager.Start<br/>elapsedTimeOnMusic開始]
    
    StartGameManager -->|Time.deltaTime加算| SyncTime{音楽再生時間と<br/>同期処理}
    
    SyncTime -->|AudioSource.time参照| UpdateTime[GameManager.Update<br/>elapsedTimeOnMusic更新]
    
    UpdateTime --> ActivateNotes{NoteActivationOnMusic<br/>ノートアクティベート判定}
    
    ActivateNotes -->|timeOnMusic到達| ActivateChild[子ノートを<br/>アクティベート]
    
    ActivateChild --> GameLoop{ゲームループ}
    
    GameLoop -->|音楽終了| EndGame([ゲーム終了])
    GameLoop -->|ポーズ| PauseMusic[MusicManager<br/>audioSource.Pause]
    GameLoop -->|通常ループ| UpdateTime
    
    PauseMusic -->|再開入力| ResumeMusic[MusicManager<br/>audioSource.UnPause]
    ResumeMusic --> GameLoop
    
    EndGame --> StopMusic[MusicManager<br/>audioSource.Stop]
    StopMusic --> ResultScene[結果シーンへ遷移]
    
    style Start fill:#C8E6C9
    style EndGame fill:#FFCDD2
    style PlayMusic fill:#BBDEFB
    style ActivateChild fill:#FFF9C4
    style PauseMusic fill:#FFE0B2
```

## 3. BGM管理フロー（BGMManager）

```mermaid
flowchart TD
    Start([シーン開始]) --> CheckBGM{そのシーン用の<br/>BGMが必要?}
    
    CheckBGM -->|No| End([処理終了])
    CheckBGM -->|Yes| GetPlayer[BGMManager.GetBGMPlayer<br/>AudioClip指定]
    
    GetPlayer --> CheckPlayer{該当BGMPlayer<br/>存在?}
    
    CheckPlayer -->|存在しない| CreatePlayer[新規BGMPlayer作成<br/>AudioSource取得/設定<br/>AudioClip設定]
    CheckPlayer -->|既に存在| UseExisting[既存のBGMPlayer取得]
    
    CreatePlayer --> ChangeBGM[BGMManager.ChangeBGM<br/>BGM変更処理]
    UseExisting --> ChangeBGM
    
    ChangeBGM --> CheckCurrent{現在BGM<br/>再生中?}
    
    CheckCurrent -->|再生中| FadeOut[現在のBGM<br/>FadeOutBGM実行]
    CheckCurrent -->|停止中| SetClip[新しいAudioClip設定]
    
    FadeOut --> WaitFade[フェードアウト<br/>完了待機]
    WaitFade --> StopCurrent[現在のBGM停止]
    StopCurrent --> SetClip
    
    SetClip -->|audioSource.clip設定| FadeIn[新しいBGM<br/>FadeInBGM実行]
    
    FadeIn --> PlayBGM[BGMManager.PlayBGM<br/>BGM再生開始]
    
    PlayBGM -->|audioSource.Play| Loop[ループ再生中]
    
    Loop --> SceneChange{シーン遷移?}
    
    SceneChange -->|No| Loop
    SceneChange -->|Yes| CheckNewBGM{新しいシーンに<br/>BGM必要?}
    
    CheckNewBGM -->|同じBGM| Loop
    CheckNewBGM -->|異なるBGM| ChangeBGM
    CheckNewBGM -->|BGM不要| StopBGM[BGMManager.StopBGM<br/>BGM停止]
    
    StopBGM -->|audioSource.Stop| End
    
    style Start fill:#C8E6C9
    style End fill:#FFCDD2
    style PlayBGM fill:#BBDEFB
    style FadeOut fill:#FFF9C4
    style FadeIn fill:#FFF9C4
    style Loop fill:#E1BEE7
```

## 4. 効果音再生フロー（SEManager）

```mermaid
flowchart TD
    Start([効果音再生要求]) --> GetSEPlayer[SEManager.GetSEPlayer<br/>AudioClip指定]
    
    GetSEPlayer --> CheckPlayer{該当SEPlayer<br/>存在?}
    
    CheckPlayer -->|存在しない| CreatePlayer[新規SEPlayer作成]
    CheckPlayer -->|既に存在| UsePlayer[既存のSEPlayer取得]
    
    CreatePlayer --> InitPlayer[SEPlayer初期化<br/>AudioSource取得<br/>AudioClip設定]
    UsePlayer --> CheckPlaying{現在再生中?}
    
    InitPlayer --> PlaySE[SEPlayer.PlaySound<br/>PlayOneShot実行]
    
    CheckPlaying -->|再生中| PlaySE2[PlayOneShot実行<br/>同時再生可能]
    CheckPlaying -->|停止中| PlaySE
    
    PlaySE -->|audioSource.PlayOneShot| CheckMultiple{同時再生<br/>必要?}
    PlaySE2 --> CheckMultiple
    
    CheckMultiple -->|単発再生| End([処理終了])
    CheckMultiple -->|連続再生| AddPlayer[複数のSEPlayerを<br/>作成して管理]
    
    AddPlayer --> PlaySE
    
    style Start fill:#C8E6C9
    style End fill:#FFCDD2
    style PlaySE fill:#BBDEFB
    style PlaySE2 fill:#BBDEFB
    style CheckMultiple fill:#FFF9C4
```

## 5. 統合シーケンスフロー（シーン選択→ゲームプレイ）

```mermaid
sequenceDiagram
    participant User as ユーザー
    participant SelectBtn as SelectMusicButton
    participant Transfer as SceneDataTransfer
    participant SceneMgr as SceneManager
    participant MusicMgr as MusicManager
    participant GameMgr as GameManager
    participant Notes as NoteActivationOnMusic
    participant Audio as AudioSource
    
    User->>SelectBtn: 音楽選択ボタンクリック
    SelectBtn->>Transfer: SetMusicData(MusicData)
    Transfer->>Transfer: _selectedMusicData保存
    Note over Transfer: MusicData保存完了
    
    User->>SceneMgr: LoadScene("ゲームシーン")
    SceneMgr->>SceneMgr: LoadingシーンAdditiveロード
    SceneMgr->>SceneMgr: 3秒待機
    SceneMgr->>SceneMgr: ゲームシーンAdditiveロード
    SceneMgr->>SceneMgr: 前シーンアンロード
    
    Note over GameMgr: ゲームシーン開始
    GameMgr->>Transfer: selectedMusicData取得
    Transfer-->>GameMgr: MusicData返却
    
    GameMgr->>MusicMgr: SetMusicData(MusicData)
    MusicMgr->>MusicMgr: _musicData保存
    
    GameMgr->>MusicMgr: SetMusic(AudioClip)
    MusicMgr->>Audio: audioSource.clip設定
    
    GameMgr->>MusicMgr: PlayMusic()
    MusicMgr->>Audio: audioSource.Play()
    Audio-->>MusicMgr: 再生開始
    
    GameMgr->>GameMgr: elapsedTimeOnMusic初期化
    
    loop ゲームループ
        Audio->>MusicMgr: audioSource.time更新
        MusicMgr->>GameMgr: 時間同期
        GameMgr->>GameMgr: elapsedTimeOnMusic更新
        
        GameMgr->>Notes: elapsedTimeOnMusic通知
        Notes->>Notes: タイミング判定
        alt ノートアクティベートタイミング
            Notes->>Notes: 子ノートをアクティベート
        end
    end
    
    Note over MusicMgr: 音楽終了またはゲーム終了
    GameMgr->>MusicMgr: StopMusic()
    MusicMgr->>Audio: audioSource.Stop()
    Audio-->>MusicMgr: 停止完了
    
    GameMgr->>SceneMgr: 結果シーンへ遷移
```

## 6. ポーズ時の音楽処理フロー

```mermaid
flowchart TD
    GameLoop([ゲームループ中]) --> PauseInput{ポーズ入力検知<br/>ESCキー等}
    
    PauseInput -->|入力あり| GamePause[GamePause処理開始]
    PauseInput -->|入力なし| GameLoop
    
    GamePause --> PauseMusic[MusicManager<br/>audioSource.Pause]
    
    PauseMusic -->|音楽一時停止| PauseTime[Time.timeScale = 0<br/>ゲーム時間停止]
    
    PauseTime -->|時間停止| PauseGameMgr[GameManager<br/>Update停止]
    
    PauseGameMgr --> ShowPauseUI[ポーズUI表示]
    
    ShowPauseUI --> ResumeInput{再開入力検知<br/>ESCまたは再開ボタン}
    
    ResumeInput -->|再開| ResumeTime[Time.timeScale = 1<br/>ゲーム時間再開]
    ResumeInput -->|終了| ConfirmExit{終了確認}
    
    ResumeTime -->|時間再開| ResumeMusic[MusicManager<br/>audioSource.UnPause]
    
    ResumeMusic -->|音楽再開| HidePauseUI[ポーズUI非表示]
    
    HidePauseUI --> ResumeGameMgr[GameManager<br/>Update再開]
    
    ResumeGameMgr --> GameLoop
    
    ConfirmExit -->|確認| StopMusic[MusicManager<br/>audioSource.Stop]
    ConfirmExit -->|キャンセル| ShowPauseUI
    
    StopMusic -->|音楽停止| ReturnTitle[タイトルシーンへ遷移]
    
    style GameLoop fill:#C8E6C9
    style PauseMusic fill:#FFF9C4
    style ResumeMusic fill:#BBDEFB
    style StopMusic fill:#FFCDD2
    style ShowPauseUI fill:#FFE0B2
```

## 7. ゲーム開始時の詳細フロー

```mermaid
flowchart TD
    Start([ゲームシーン開始]) --> InitScene[シーン初期化処理]
    
    InitScene --> CheckMusicMgr{MusicManager.Instance<br/>存在確認}
    
    CheckMusicMgr -->|存在しない| Error[エラー: MusicManagerが見つかりません]
    CheckMusicMgr -->|存在| CheckGameMgr{GameManager.Instance<br/>存在確認}
    
    CheckGameMgr -->|存在しない| Error2[エラー: GameManagerが見つかりません]
    CheckGameMgr -->|存在| GetSceneData{SceneDataTransfer<br/>取得}
    
    GetSceneData -->|取得成功| GetMusicData[selectedMusicData取得]
    GetSceneData -->|取得失敗| Error3[エラー: 音楽データ未設定]
    
    GetMusicData -->|MusicData存在| ValidateData{MusicData<br/>検証}
    GetMusicData -->|MusicData NULL| Error3
    
    ValidateData -->|AudioClip NULL| Error4[エラー: AudioClip未設定]
    ValidateData -->|有効| SetMusicData[MusicManager.SetMusicData]
    
    SetMusicData --> SetAudioClip[MusicManager.SetMusic<br/>audioSource.clip設定]
    
    SetAudioClip --> CheckAudioSource{AudioSource<br/>確認}
    
    CheckAudioSource -->|NULL| Error5[エラー: AudioSource未設定]
    CheckAudioSource -->|存在| InitAudio[AudioSource初期化<br/>音量設定等]
    
    InitAudio --> PlayMusic[MusicManager.PlayMusic<br/>audioSource.Play]
    
    PlayMusic --> StartTimer[GameManager<br/>elapsedTimeOnMusic開始]
    
    StartTimer --> SyncCheck{時間同期<br/>確認}
    
    SyncCheck -->|同期OK| ActivateSystem[NoteActivationOnMusic<br/>システム有効化]
    SyncCheck -->|同期失敗| RetrySync[時間同期再試行]
    
    RetrySync --> SyncCheck
    
    ActivateSystem --> GameReady([ゲーム準備完了])
    
    Error --> End([処理終了])
    Error2 --> End
    Error3 --> End
    Error4 --> End
    Error5 --> End
    
    style Start fill:#C8E6C9
    style GameReady fill:#C8E6C9
    style Error fill:#FFCDD2
    style Error2 fill:#FFCDD2
    style Error3 fill:#FFCDD2
    style Error4 fill:#FFCDD2
    style Error5 fill:#FFCDD2
    style PlayMusic fill:#BBDEFB
    style ActivateSystem fill:#FFF9C4
```

## 8. 実装優先順位フロー

```mermaid
flowchart TD
    Start([実装開始]) --> Phase1[Phase 1: 基本実装<br/>必須機能]
    
    Phase1 --> MusicPlayer[MusicPlayer実装<br/>- PlaySound<br/>- StopSound<br/>- AudioSource初期化]
    
    MusicPlayer --> MusicMgr[MusicManager実装<br/>- SetMusic<br/>- PlayMusic<br/>- AudioSource管理]
    
    MusicMgr --> SceneData[SceneDataTransfer連携<br/>- MusicData取得<br/>- MusicData設定]
    
    SceneData --> GameStart[ゲーム開始処理<br/>- MusicManager初期化<br/>- MusicData読み込み]
    
    GameStart --> Check1{Phase 1<br/>動作確認}
    
    Check1 -->|OK| Phase2[Phase 2: 同期実装]
    Check1 -->|NG| Fix1[バグ修正]
    Fix1 --> Check1
    
    Phase2 --> TimeSync[GameManagerと<br/>MusicManagerの時間同期<br/>- elapsedTimeOnMusic<br/>- AudioSource.time]
    
    TimeSync --> NotesActivate[NoteActivationOnMusic<br/>音楽同期確認<br/>- ノートアクティベート<br/>- タイミング精度]
    
    NotesActivate --> Check2{Phase 2<br/>動作確認}
    
    Check2 -->|OK| Phase3[Phase 3: SE/BGM実装]
    Check2 -->|NG| Fix2[バグ修正]
    Fix2 --> Check2
    
    Phase3 --> SEImpl[SEPlayer/SEManager実装<br/>- PlaySound<br/>- GetSEPlayer<br/>- 同時再生対応]
    
    SEImpl --> BGMImpl[BGMPlayer/BGMManager実装<br/>- GetBGMPlayer<br/>- ChangeBGM<br/>- PlayBGM/StopBGM]
    
    BGMImpl --> Check3{Phase 3<br/>動作確認}
    
    Check3 -->|OK| Phase4[Phase 4: 機能追加]
    Check3 -->|NG| Fix3[バグ修正]
    Fix3 --> Check3
    
    Phase4 --> Pause[ポーズ機能実装<br/>- GamePause<br/>- 音楽一時停止/再開]
    
    Pause --> FadeInOut[フェードイン/アウト実装<br/>- BGMPlayer.FadeInBGM<br/>- BGMPlayer.FadeOutBGM<br/>- クロスフェード]
    
    FadeInOut --> Check4{Phase 4<br/>動作確認}
    
    Check4 -->|OK| Complete([実装完了])
    Check4 -->|NG| Fix4[バグ修正]
    Fix4 --> Check4
    
    style Phase1 fill:#FFE4B5
    style Phase2 fill:#E0FFFF
    style Phase3 fill:#F0E68C
    style Phase4 fill:#DDA0DD
    style Complete fill:#C8E6C9
    style Check1 fill:#FFF9C4
    style Check2 fill:#FFF9C4
    style Check3 fill:#FFF9C4
    style Check4 fill:#FFF9C4
```
