using UnityEngine;
using Project.Scene;

namespace Project.Result
{
    /// <summary>
    /// 1回目: ThankYouCard を表示、2回目: タイトルに戻る
    /// </summary>
    public class ResultFinishButton : MonoBehaviour
    {
        [SerializeField] private GameObject _thankYouCard;
        [SerializeField] private string _titleSceneName = "Title";

        private bool _thankYouShown = false;

        public void OnButtonClick()
        {
            if (!_thankYouShown)
            {
                if (_thankYouCard != null)
                {
                    _thankYouCard.SetActive(true);
                }
                _thankYouShown = true;
                return;
            }

            // 2回目以降はタイトルへ遷移
            SceneManager.Instance.LoadScene(_titleSceneName);
        }
    }
}

