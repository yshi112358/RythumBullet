using UnityEngine;
using TMPro;
using Project.Sound.Music;

namespace Project.Select.UI
{
    public class SelectMusicButtonUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _musicName;
        [SerializeField] private MusicData _musicData;
        public MusicData musicData => _musicData;
    }
}

