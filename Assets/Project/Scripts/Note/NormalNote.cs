using UnityEngine;
using Project.Note.Interface;
using Project.Score;

namespace Project.Note
{
    public class NormalNote : MonoBehaviour, INoteBase
    {
        private int _scoreDownAmount;
        public int scoreDownAmount => _scoreDownAmount;
        private float _timeToJudge;
        public float timeToJudge => _timeToJudge;

        private float _timeOnMusic;
        public float timeOnMusic => _timeOnMusic;

        public void DecreaseScore(int score)
        {
            ScoreManager.Instance.scoreData.DecreaseScore(score);
        }

        public void CompleteNote()
        {
            Destroy(gameObject);
        }
    }
}

