using UnityEngine;
using Project.Sound.Interface;

namespace Project.Sound.Music
{
    [RequireComponent(typeof(AudioSource))]
    public class MusicPlayer : MonoBehaviour, ISoundPlayable
    {
        private AudioSource _audioSource;
        public AudioSource audioSource => _audioSource;

        private AudioClip _audioClip;
        public AudioClip audioClip => _audioClip;

        private void Awake()
        {
            if (_audioSource == null)
            {
                _audioSource = GetComponent<AudioSource>();
                if (_audioSource == null)
                {
                    _audioSource = gameObject.AddComponent<AudioSource>();
                }
            }
        }

        public void SetClip(AudioClip clip)
        {
            _audioClip = clip;
            if (_audioSource != null)
            {
                _audioSource.clip = clip;
            }
        }

        public void PlaySound()
        {
            if (_audioSource == null)
            {
                _audioSource = GetComponent<AudioSource>();
                if (_audioSource == null)
                {
                    _audioSource = gameObject.AddComponent<AudioSource>();
                }
            }

            if (_audioSource.clip == null && _audioClip != null)
            {
                _audioSource.clip = _audioClip;
            }

            if (_audioSource.clip == null)
            {
                return;
            }

            _audioSource.Play();
        }

        public void StopSound()
        {
            if (_audioSource == null) return;
            _audioSource.Stop();
        }
    }
}

