using UnityEngine;
using TMPro;
using Project.Scene;

namespace Project.Score.UI
{
    public class ScoreMusicNameUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _musicNameText;
        public TextMeshProUGUI musicNameText => _musicNameText != null ? _musicNameText : (_musicNameText = GetComponent<TextMeshProUGUI>());

        private void Start()
        {
            var transfer = SceneDataTransfer.Instance;
            if (musicNameText == null)
            {
                return;
            }

            if (transfer != null && transfer.selectedMusicData != null)
            {
                musicNameText.text = transfer.selectedMusicData.musicName;
            }
        }
    }
}


