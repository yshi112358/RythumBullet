using System.Collections.Generic;
using UnityEngine;

namespace Project.Sound.BGM
{
    /// <summary>
    /// AudioSourceは基本的に1つだけ使用。クロスフェードする時に.appendで追加
    /// </summary>
    public class BGMManager : MonoBehaviour
    {
        public static BGMManager Instance { get; private set; }

        private List<BGMPlayer> _bgmPlayers;
        public IReadOnlyList<BGMPlayer> bgmPlayers => _bgmPlayers;

        private AudioClip _currentClip;
        public AudioClip currentClip => _currentClip;

        private BGMPlayer _currentPlayer;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public BGMPlayer GetBGMPlayer(AudioClip bgm)
        {
            if (_bgmPlayers == null)
            {
                _bgmPlayers = new List<BGMPlayer>();
            }

            foreach (var player in _bgmPlayers)
            {
                if (player != null && player.audioClip == bgm)
                {
                    return player;
                }
            }

            var go = new GameObject($"BGMPlayer_{(bgm != null ? bgm.name : "None")}");
            go.transform.SetParent(transform);
            var newPlayer = go.AddComponent<BGMPlayer>();
            if (bgm != null)
            {
                newPlayer.SetClip(bgm);
            }
            _bgmPlayers.Add(newPlayer);
            return newPlayer;
        }

        public void ChangeBGM(AudioClip bgm)
        {
            if (bgm == _currentClip && _currentPlayer != null)
            {
                return; // 同一BGMなら何もしない
            }

            // 既存プレイヤーをフェードアウト
            if (_currentPlayer != null)
            {
                _currentPlayer.FadeOutBGM();
            }

            // 新しいプレイヤーに切替
            var nextPlayer = GetBGMPlayer(bgm);
            _currentPlayer = nextPlayer;
            _currentClip = bgm;

            if (_currentPlayer != null)
            {
                _currentPlayer.FadeInBGM();
                _currentPlayer.PlaySound();
            }
        }

        public void PlayBGM()
        {
            if (_currentPlayer == null)
            {
                return;
            }
            _currentPlayer.PlaySound();
        }

        public void StopBGM()
        {
            if (_currentPlayer == null)
            {
                return;
            }
            _currentPlayer.StopSound();
        }
    }
}

