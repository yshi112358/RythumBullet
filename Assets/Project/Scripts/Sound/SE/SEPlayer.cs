using UnityEngine;
using Project.Sound.Interface;

namespace Project.Sound.SE
{
    /// <summary>
    /// SEPlayerひとつにつき一種類のAudioClipを設定。
    /// SEManagerから流したいAudioClipを指定することでSEPlayerを取得し音を再生する。
    /// 複数回音を鳴らすにはPlayOneShotメソッドを使用。
    /// </summary>
    public class SEPlayer : MonoBehaviour, ISoundPlayable
    {
        private AudioSource _audioSource;
        public AudioSource audioSource => _audioSource;

        [SerializeField] private AudioClip _audioClip;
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

            // 効果音は重ねて鳴ることが多いため
            _audioSource.playOnAwake = false;
        }

        public void SetClip(AudioClip clip)
        {
            _audioClip = clip;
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

            if (_audioClip != null)
            {
                _audioSource.PlayOneShot(_audioClip);
            }
        }

        public void StopSound()
        {
            if (_audioSource == null) return;
            _audioSource.Stop();
        }
    }
}

