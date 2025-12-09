using UnityEngine;
using Project.Note.Interface;
using Project.Score;

namespace Project.Note
{
    public class ChargeNote : MonoBehaviour, INoteInteractive
    {
        [SerializeField] private int _scoreDownAmount;
        public int scoreDownAmount => _scoreDownAmount;

        [SerializeField] private int _scoreUpAmount;
        public int scoreUpAmount => _scoreUpAmount;

        [SerializeField] private float _timeOnMusic;
        public float timeOnMusic => _timeOnMusic;

        [SerializeField] private float _timeToJudge;
        public float timeToJudge => _timeToJudge;

        [SerializeField] private float _gapTimeJust;
        public float gapTimeJust => _gapTimeJust;

        [SerializeField] private float _gapTimeGood;
        public float gapTimeGood => _gapTimeGood;

        [SerializeField] private float _gapTimeMiss;
        public float gapTimeMiss => _gapTimeMiss;

        public void JudgeNote()
        {
            // TODO: 実装
        }

        public void IncreaseScore(int score)
        {
            ScoreManager.Instance.scoreData.IncreaseScore(score);
        }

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

