using UnityEngine;

namespace Project.Score
{
    /// <summary>
    /// Singletonにする
    /// </summary>
    public class ScoreManager : MonoBehaviour
    {
        public static ScoreManager Instance { get; private set; }

        private ScoreData _scoreData = new ScoreData();
        public ScoreData scoreData => _scoreData;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void ExportScoreData()
        {
            // TODO: 実装
        }
    }
}

