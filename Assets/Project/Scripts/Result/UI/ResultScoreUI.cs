using UnityEngine;
using TMPro;
using Project.Scene;
using Project.Score;

namespace Project.Result.UI
{
    public class ResultScoreUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _scoreText;
        public TextMeshProUGUI scoreText => _scoreText != null ? _scoreText : (_scoreText = GetComponent<TextMeshProUGUI>());

        [SerializeField] private TextMeshProUGUI _justText;
        public TextMeshProUGUI justText => _justText;

        [SerializeField] private TextMeshProUGUI _goodText;
        public TextMeshProUGUI goodText => _goodText;

        [SerializeField] private TextMeshProUGUI _missText;
        public TextMeshProUGUI missText => _missText;

        private void Start()
        {
            var transfer = SceneDataTransfer.Instance;
            if (transfer == null || transfer.playedScoreData == null)
            {
                if (scoreText != null)
                {
                    scoreText.text = "0";
                }
                if (justText != null) justText.text = "0";
                if (goodText != null) goodText.text = "0";
                if (missText != null) missText.text = "0";
                return;
            }

            ScoreData data = transfer.playedScoreData;
            if (scoreText != null)
            {
                scoreText.text = data.score.Value.ToString();
            }

            if (justText != null)
            {
                justText.text = data.just.Value.ToString();
            }

            if (goodText != null)
            {
                goodText.text = data.good.Value.ToString();
            }

            if (missText != null)
            {
                missText.text = data.miss.Value.ToString();
            }
        }

    }
}

