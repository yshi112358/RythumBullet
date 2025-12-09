using UnityEngine;
using Project.Scene;

namespace Project.Sound.Music
{
    /// <summary>
    /// 音ゲーの音楽の管理
    /// </summary>
    public class MusicManager : MonoBehaviour
    {
        public static MusicManager Instance { get; private set; }

        [SerializeField] private AudioSource _audioSource;
        public AudioSource audioSource => _audioSource;

        private MusicData _musicData => SceneDataTransfer.Instance.selectedMusicData;
        public MusicData musicData => _musicData;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                if (_audioSource == null)
                {
                    _audioSource = GetComponent<AudioSource>();
                    if (_audioSource == null)
                    {
                        _audioSource = gameObject.AddComponent<AudioSource>();
                    }
                }
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void SetMusic(AudioClip music)
        {
            if (_audioSource == null)
            {
                _audioSource = GetComponent<AudioSource>();
                if (_audioSource == null)
                {
                    _audioSource = gameObject.AddComponent<AudioSource>();
                }
            }

            _audioSource.clip = music;
        }

        public void PlayMusic()
        {
            if (_musicData == null || _musicData.musicAudioClip == null)
            {
                return;
            }

            SetMusic(_musicData.musicAudioClip);

            _audioSource.Play();
        }
    }
}

