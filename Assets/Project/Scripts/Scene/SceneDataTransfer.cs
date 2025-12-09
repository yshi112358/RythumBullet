using UnityEngine;
using Project.Sound.Music;
using Project.Score;

namespace Project.Scene
{
    public class SceneDataTransfer : MonoBehaviour
    {
        public static SceneDataTransfer Instance { get; private set; }

        [SerializeField] private MusicData _selectedMusicData;
        public MusicData selectedMusicData => _selectedMusicData;

        [SerializeField] private ScoreData _playedScoreData;
        public ScoreData playedScoreData => _playedScoreData;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }
        public void SetMusicData(MusicData musicData)
        {
            _selectedMusicData = musicData;
        }

        public void SetScoreData(ScoreData scoreData)
        {
            _playedScoreData = scoreData;
        }
    }
}

