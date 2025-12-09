using UnityEngine;
using TMPro;
using UniRx;
using Project.Score;

namespace Project.Score.UI
{
    /// <summary>
    /// スコアUI更新クラス
    /// UniRxでスコアデータの変化を監視し、UIを自動更新
    /// </summary>
    public class ScoreUI : MonoBehaviour
    {
        [Header("スコア表示")]
        [SerializeField] private TextMeshProUGUI _scoreText;

        [Header("コンボ表示")]
        [SerializeField] private TextMeshProUGUI _comboText;

        [Header("精度表示")]
        [SerializeField] private TextMeshProUGUI _justDisplay;
        [SerializeField] private TextMeshProUGUI _goodDisplay;
        [SerializeField] private TextMeshProUGUI _missDisplay;

        [Header("追加スコア表示（一時的に表示する）")]
        [SerializeField] private TextMeshProUGUI _addScoreText;

        private void Start()
        {
            if (ScoreManager.Instance == null)
            {
                Debug.LogError("ScoreManager.Instance is null!");
                return;
            }

            var scoreData = ScoreManager.Instance.scoreData;

            // スコア更新
            scoreData.score.Subscribe(score =>
            {
                if (_scoreText != null)
                {
                    _scoreText.text = $"{score} pt";
                }
            }).AddTo(this);

            // コンボ更新
            scoreData.combo.Subscribe(combo =>
            {
                if (_comboText != null)
                {
                    _comboText.text = combo.ToString();
                }
            }).AddTo(this);

            // 精度表示更新
            scoreData.just.Subscribe(just =>
            {
                if (_justDisplay != null)
                {
                    _justDisplay.text = just.ToString();
                }
            }).AddTo(this);

            scoreData.good.Subscribe(good =>
            {
                if (_goodDisplay != null)
                {
                    _goodDisplay.text = good.ToString();
                }
            }).AddTo(this);

            scoreData.miss.Subscribe(miss =>
            {
                if (_missDisplay != null)
                {
                    _missDisplay.text = miss.ToString();
                }
            }).AddTo(this);
        }

        /// <summary>
        /// 追加スコアを一時的に表示（将来の機能拡張用）
        /// </summary>
        public void ShowAddScore(int addScore)
        {
            if (_addScoreText != null)
            {
                _addScoreText.text = $"+{addScore} pt";
            }
        }
    }
}

