using System.Collections.Generic;
using UnityEngine;

namespace Project.Sound.SE
{
    /// <summary>
    /// Singletonにする
    /// </summary>
    public class SEManager : MonoBehaviour
    {
        public static SEManager Instance { get; private set; }

        private List<SEPlayer> _sePlayers;
        public IReadOnlyList<SEPlayer> sePlayers => _sePlayers;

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

        public SEPlayer GetSEPlayer(AudioClip se)
        {
            if (_sePlayers == null)
            {
                _sePlayers = new List<SEPlayer>();
            }

            // 既存のSEPlayerから同じクリップを持つものを探す
            foreach (var player in _sePlayers)
            {
                if (player != null && player.audioClip == se)
                {
                    return player;
                }
            }

            // なければ新規作成
            var go = new GameObject($"SEPlayer_{(se != null ? se.name : "None")}");
            go.transform.SetParent(transform);
            var newPlayer = go.AddComponent<SEPlayer>();
            if (se != null)
            {
                newPlayer.SetClip(se);
            }
            _sePlayers.Add(newPlayer);
            return newPlayer;
        }
    }
}

