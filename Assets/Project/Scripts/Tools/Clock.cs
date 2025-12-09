using UnityEngine;
using TMPro;
using UniRx;

namespace Project.Tools
{
    /// <summary>
    /// ゲーム内時間を分:秒:ミリ秒形式で表示する
    /// </summary>
    public class Clock : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _timeText;

        private void Start()
        {
            // GameManagerが存在しない場合は警告
            if (Project.Game.GameManager.Instance == null)
            {
                Debug.LogWarning("GameManagerが見つかりません");
                return;
            }

            // elapsedTimeOnMusicの変更を購読して表示を更新
            Project.Game.GameManager.Instance.elapsedTimeOnMusic
                .Subscribe(time => UpdateTimeDisplay(time))
                .AddTo(this);
        }

        /// <summary>
        /// 時間を分:秒:ミリ秒形式で表示を更新
        /// </summary>
        /// <param name="time">経過時間（秒）</param>
        private void UpdateTimeDisplay(float time)
        {
            if (_timeText == null) return;

            int minutes = Mathf.FloorToInt(time / 60f);
            int seconds = Mathf.FloorToInt(time % 60f);
            int milliseconds = Mathf.FloorToInt((time % 1f) * 1000f);

            _timeText.text = $"{minutes:D2}:{seconds:D2}:{milliseconds:D3}";
        }
    }
}

