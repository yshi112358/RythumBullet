using UnityEngine;
using Project.Note.Interface;
using Project.Score;
using System;
using System.Collections;
using UniRx;
using UniRx.Triggers;
using Project.Player;
using Project.Game;
using UnityEngine.Events;

namespace Project.Note
{
    /// <summary>
    /// ImpactNote全体を管理するクラス
    /// NoteManager.csなしで独立動作可能
    /// </summary>
    public class ImpactNoteRoot : MonoBehaviour, INoteInteractive
    {
        [Header("スコア設定")]
        [SerializeField] private int _scoreDownAmount = 10;
        [SerializeField] private int _scoreUpAmount = 100;

        [Header("判定タイミング設定")]
        /// <summary>
        /// ノーツが生成されるべき時間（秒）
        /// </summary>
        [SerializeField] private float _timeOnMusic = 5f;
        /// <summary>
        /// ノーツを生成してからの判定時間（秒）
        /// timeOnMusic - timeToJudgeがこのノーツが生成されるべき時間になる
        /// </summary>
        [SerializeField] private float _timeToJudge = 3f;
        /// <summary>
        /// Just判定の時間差（秒）
        /// </summary>
        [SerializeField] private float _gapTimeJust = 0.1f;
        /// <summary>
        /// Good判定の時間差（秒）
        /// </summary>
        [SerializeField] private float _gapTimeGood = 0.2f;
        /// <summary>
        /// Miss判定の時間差（秒）
        /// </summary>
        [SerializeField] private float _gapTimeMiss = 0.3f;

        // INoteInteractive の実装
        public int scoreDownAmount => _scoreDownAmount;
        public int scoreUpAmount => _scoreUpAmount;
        public float timeOnMusic => _timeOnMusic;
        public float timeToJudge => _timeToJudge;
        public float gapTimeJust => _gapTimeJust;
        public float gapTimeGood => _gapTimeGood;
        public float gapTimeMiss => _gapTimeMiss;

        /// <summary>
        /// ノーツが生成されてからの時間（秒）
        /// </summary>
        private float _elapsedTime = 0f;
        /// <summary>
        /// ノーツが判定されたかどうか
        /// </summary>
        private bool _isJudged = false;

        [SerializeField] private GameObject _effectPrefab;

        private void Start()
        {
            Game.GameManager.Instance.elapsedTimeOnMusic
                .Where(elapsedTime => elapsedTime >= _timeOnMusic)
                .First()
                .Subscribe(_ => CompleteNote()).AddTo(this);
            // 時間経過を監視
            this.UpdateAsObservable().Subscribe(_ => { _elapsedTime += Time.deltaTime; }).AddTo(this);
            InitializeCollision();
        }

        private void InitializeCollision()
        {
            IDisposable playerInteractSubscription = null;
            this.OnTriggerEnter2DAsObservable()
                .Where(collision => collision.gameObject.CompareTag("Player"))
                .Select(collision => collision.gameObject.GetComponent<PlayerCollisionManager>())
                .Subscribe(player =>
                {
                    playerInteractSubscription = player.playerInteract.isInteracting
                        .Where(isInteracting => isInteracting)
                        .Subscribe(_ => JudgeNote()).AddTo(this);
                }).AddTo(this);
            this.OnTriggerExit2DAsObservable()
                .Where(collision => collision.gameObject.CompareTag("Player"))
                .Subscribe(_ =>
                {
                    playerInteractSubscription?.Dispose();
                }).AddTo(this);

        }
        public void DecreaseScore(int score)
        {
            ScoreManager.Instance.scoreData.DecreaseScore(score);
            ScoreManager.Instance.scoreData.ResetCombo();
            Debug.Log($"Score decreased by {score}");
        }

        public void IncreaseScore(int score)
        {
            ScoreManager.Instance.scoreData.IncreaseScore(score);
            ScoreManager.Instance.scoreData.IncreaseCombo();
            Debug.Log($"Score increased by {score}");
        }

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


        private void JudgeJustNote()
        {
            Debug.Log("🎯 Just Hit!");
            ScoreManager.Instance.scoreData.IncreaseJust();
            IncreaseScore(_scoreUpAmount);
            ShowEffect();
            CompleteNote();
        }

        private void JudgeGoodNote()
        {
            Debug.Log("🟢 Good Hit!");
            ScoreManager.Instance.scoreData.IncreaseGood();
            IncreaseScore((int)(_scoreUpAmount * 0.8f));
            ShowEffect();
            CompleteNote();
        }

        private void JudgeMissNote()
        {
            Debug.Log("❌ Miss!");
            ScoreManager.Instance.scoreData.IncreaseMiss();
            DecreaseScore(_scoreDownAmount);
            CompleteNote();
        }

        /// <summary>
        /// ノーツ完了処理
        /// </summary>
        public void CompleteNote()
        {
            // 一定時間後に破棄
            Destroy(gameObject);
        }

        private void ShowEffect()
        {
            GameObject effect = Instantiate(_effectPrefab, transform.position, Quaternion.identity);
            Destroy(effect, 1.0f);
        }
    }
}

