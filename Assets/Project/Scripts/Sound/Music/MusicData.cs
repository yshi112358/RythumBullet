using UnityEngine;

namespace Project.Sound.Music
{
    [CreateAssetMenu(fileName = "MusicData", menuName = "Project/Sound/Music/MusicData")]
    public class MusicData : ScriptableObject
    {
        [SerializeField] private string _musicName;
        public string musicName => _musicName;

        [SerializeField] private int _musicBPM;
        public int musicBPM => _musicBPM;

        [SerializeField] private string _musicAuthor;
        public string musicAuthor => _musicAuthor;

        [SerializeField] private GameObject _musicNotesManager;
        public GameObject musicNotesManager => _musicNotesManager;

        [SerializeField] private AudioClip _musicAudioClip;
        public AudioClip musicAudioClip => _musicAudioClip;
    }
}

