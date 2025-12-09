using UnityEngine;
using System.Collections;
using UniRx;
using UniRx.Triggers;
using Project.Sound.Music;
using Project.Scene;
using Project.Setting;
using Project.Score;

namespace Project.Game
{
    /// <summary>
    /// 音ゲーの進行を管理する
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] private float _gameStartDelay = 3f; // ゲーム開始までの待機時間（秒）

        private ReactiveProperty<float> _elapsedTimeOnMusic = new ReactiveProperty<float>(0f);
        public ReadOnlyReactiveProperty<float> elapsedTimeOnMusic => _elapsedTimeOnMusic.ToReadOnlyReactiveProperty();

        private ReactiveProperty<bool> _isGameStarted = new ReactiveProperty<bool>(false);
        public ReadOnlyReactiveProperty<bool> isGameStarted => _isGameStarted.ToReadOnlyReactiveProperty();

        private bool _hasRequestedResultScene = false;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            // 3秒待ってからゲームを開始
            StartCoroutine(GameStartCoroutine());
        }

        private IEnumerator GameStartCoroutine()
        {
            // 指定秒数待機
            yield return new WaitForSecondsRealtime(_gameStartDelay);

            // ゲーム開始フラグを立てる
            _isGameStarted.Value = true;

            // 音楽を再生開始
            if (MusicManager.Instance.musicData != null && MusicManager.Instance.musicData.musicAudioClip != null)
            {
                MusicManager.Instance.PlayMusic();
            }
            else
            {
                Debug.LogError("GameManager: MusicManager.Instance.musicData.musicAudioClip is null");
            }

            // 経過時間の更新を開始（音楽の再生時間と同期）
            this.UpdateAsObservable()
                .Where(_ => _isGameStarted.Value)
                .Subscribe(_ =>
                {
                    float timeOffset = SettingManager.Instance != null
                        ? SettingManager.Instance.GetTimeOffset()
                        : 0f;

                    if (MusicManager.Instance != null && MusicManager.Instance.audioSource != null && MusicManager.Instance.audioSource.isPlaying)
                    {
                        // 音楽の再生時間と同期（timeOffsetは適用しない。NoteActivationOnMusic側で適用）
                        _elapsedTimeOnMusic.Value = MusicManager.Instance.audioSource.time;
                    }
                    else
                    {
                        // 音楽が再生されていない場合は経過時間を加算
                        _elapsedTimeOnMusic.Value += Time.deltaTime;
                    }
                })
                .AddTo(this);

            // 楽曲再生終了を検知してリザルトシーンへ遷移
            this.UpdateAsObservable()
                .Where(_ => _isGameStarted.Value)
                .Where(_ => !_hasRequestedResultScene)
                .Where(_ => MusicManager.Instance != null && MusicManager.Instance.audioSource != null)
                .Where(_ =>
                {
                    var src = MusicManager.Instance.audioSource;
                    if (src.clip == null)
                    {
                        return false;
                    }
                    // isPlaying が false かつ 再生時間がクリップ長相当になっている（停止やループ誤検知を避けるための小さな許容）
                    return !src.isPlaying && src.time >= src.clip.length - 0.01f;
                })
                .First()
                .Subscribe(_ =>
                {
                    _hasRequestedResultScene = true;
                    SceneDataTransfer.Instance.SetScoreData(ScoreManager.Instance.scoreData);
                    Project.Scene.SceneManager.Instance.LoadScene("Result");
                })
                .AddTo(this);
        }
    }
}

