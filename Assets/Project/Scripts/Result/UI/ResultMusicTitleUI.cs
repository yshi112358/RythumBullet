using UnityEngine;
using TMPro;
using Project.Scene;
using Project.Sound.Music;

namespace Project.Result.UI
{
    public class ResultMusicTitleUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _musicName;
        public TextMeshProUGUI musicName => _musicName != null ? _musicName : (_musicName = GetComponent<TextMeshProUGUI>());

        private void Start()
        {
            var transfer = SceneDataTransfer.Instance;
            if (musicName == null)
            {
                return;
            }

            if (transfer != null && transfer.selectedMusicData != null)
            {
                musicName.text = transfer.selectedMusicData.musicName;
            }
        }
    }
}

