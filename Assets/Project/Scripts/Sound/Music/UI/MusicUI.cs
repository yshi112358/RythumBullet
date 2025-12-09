using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace Project.Sound.Music.UI
{
    public class MusicUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _musicNameText;
        [SerializeField] private TextMeshProUGUI _musicBPMText;
        [SerializeField] private TextMeshProUGUI _musicAuthorText;
        [SerializeField] private Slider _musicSlider;
    }
}

