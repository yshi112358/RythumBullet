using UnityEngine;
using UnityEngine.UI;
using Project.Sound.Music;

namespace Project.Score.UI
{
    public class ScoreMusicProgressBar : MonoBehaviour
    {
        [SerializeField] private Slider _slider;
        [SerializeField] private float _endThreshold = 0.01f; // 終端判定のしきい値（秒）

        private bool _completed = false;

        public Slider slider => _slider != null ? _slider : (_slider = GetComponent<Slider>());

        private void Awake()
        {
            if (slider != null)
            {
                // 正規化値で表示 (0.0 - 1.0)
                slider.minValue = 0f;
                slider.maxValue = 1f;

                slider.wholeNumbers = false;
            }
        }

        private void Update()
        {
            if (_completed)
            {
                if (slider != null)
                {
                    slider.value = 1f;
                }
                return;
            }

            var mm = MusicManager.Instance;
            if (mm == null || mm.audioSource == null || mm.audioSource.clip == null)
            {
                return;
            }

            var source = mm.audioSource;
            float length = source.clip.length;
            float time = source.time;

            if (length <= 0f)
            {
                slider.value = 0f;
                return;
            }

            float normalized = Mathf.Clamp01(time / length);

            // 終端到達を一度だけ検知
            if ((!source.isPlaying && time >= length - _endThreshold) || normalized >= 1f - Mathf.Epsilon)
            {
                CompleteOnce();
                return;
            }

            slider.value = normalized;
        }

        private void CompleteOnce()
        {
            if (_completed)
            {
                return;
            }

            _completed = true;
            if (slider != null)
            {
                slider.value = 1f;
            }
        }
    }
}


