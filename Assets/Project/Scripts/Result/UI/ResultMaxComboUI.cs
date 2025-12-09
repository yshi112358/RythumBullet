using UnityEngine;
using TMPro;
using Project.Scene;
using Project.Score;

namespace Project.Result.UI
{
    public class ResultMaxComboUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _maxComboText;
        public TextMeshProUGUI maxComboText => _maxComboText != null ? _maxComboText : (_maxComboText = GetComponent<TextMeshProUGUI>());

        private void Start()
        {
            var transfer = SceneDataTransfer.Instance;
            if (transfer == null || transfer.playedScoreData == null)
            {
                if (maxComboText != null)
                {
                    maxComboText.text = "0";
                }
                return;
            }

            ScoreData data = transfer.playedScoreData;
            if (maxComboText != null)
            {
                maxComboText.text = data.maxCombo.Value.ToString();
            }
        }
    }
}

