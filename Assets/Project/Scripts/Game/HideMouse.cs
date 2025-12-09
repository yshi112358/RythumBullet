using UnityEngine;
using Project.Sound.Music;

namespace Project.Game
{
    public class HideMouse : MonoBehaviour
    {
        [SerializeField] private float _endThreshold = 0.01f; // 曲終端判定のしきい値（秒）

        private bool _restored = false;

        private void OnEnable()
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }

        private void OnDisable()
        {
            // 念のため復元
            RestoreCursor();
        }

        private void Update()
        {
            if (_restored)
            {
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
                return;
            }

            if (!source.isPlaying && time >= length - _endThreshold)
            {
                RestoreCursor();
            }
        }

        private void RestoreCursor()
        {
            if (_restored)
            {
                return;
            }
            _restored = true;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }
}


