using UnityEngine;
using Project.Sound.Interface;

namespace Project.Sound.BGM
{
    public class BGMPlayer : MonoBehaviour, ISoundPlayable
    {
        private AudioSource _audioSource;
        public AudioSource audioSource => _audioSource;

        [SerializeField] private AudioClip _audioClip;
        public AudioClip audioClip => _audioClip;

        private Coroutine _fadeCoroutine;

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

            _audioSource.loop = true;
            _audioSource.playOnAwake = false;
        }

        public void SetClip(AudioClip clip)
        {
            _audioClip = clip;
            if (_audioSource != null)
            {
                _audioSource.clip = clip;
            }
        }

        public void FadeOutBGM()
        {
            if (_fadeCoroutine != null) StopCoroutine(_fadeCoroutine);
            _fadeCoroutine = StartCoroutine(FadeVolume(1f, 0f, 0.5f));
        }

        public void FadeInBGM()
        {
            if (_fadeCoroutine != null) StopCoroutine(_fadeCoroutine);
            _fadeCoroutine = StartCoroutine(FadeVolume(0f, 1f, 0.5f));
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

        private System.Collections.IEnumerator FadeVolume(float from, float to, float duration)
        {
            if (_audioSource == null) yield break;
            float elapsed = 0f;
            _audioSource.volume = from;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                _audioSource.volume = Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / duration));
                yield return null;
            }
            _audioSource.volume = to;
        }
    }
}

