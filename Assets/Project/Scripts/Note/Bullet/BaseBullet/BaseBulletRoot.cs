using UnityEngine;
using Project.Note.Interface;
using Project.Score;

namespace Project.Note.Bullet.Abstract
{
    /// <summary>
    /// 弾系ノートの共通ベース。INoteBase を実装し、基本のスコア/時間/破棄を提供。
    /// </summary>
    public abstract class BaseBulletRoot : MonoBehaviour, INoteBase
    {
        [Header("スコア設定")]
        [SerializeField] protected int _scoreDownAmount = 10;

        [Header("判定タイミング設定")]
        /// <summary>
        /// ノーツが音楽的に存在するべき時間（秒）
        /// </summary>
        [SerializeField] protected float _timeOnMusic = 5f;
        /// <summary>
        /// ノーツを生成してからの表示時間（秒）
        /// </summary>
        [SerializeField] protected float _timeToJudge = 3f;

        // INoteBase 実装（デフォルト動作。派生で必要に応じて override 可）
        public virtual int scoreDownAmount => _scoreDownAmount;
        public virtual float timeOnMusic => _timeOnMusic;
        public virtual float timeToJudge => _timeToJudge;

        /// <summary>
        /// スコアを減らす
        /// </summary>
        public virtual void DecreaseScore(int score)
        {
            ScoreManager.Instance.scoreData.DecreaseScore(score);
            ScoreManager.Instance.scoreData.ResetCombo();
        }

        /// <summary>
        /// ノーツを破棄する
        /// </summary>
        public virtual void CompleteNote()
        {
            Destroy(gameObject);
        }
    }
}


