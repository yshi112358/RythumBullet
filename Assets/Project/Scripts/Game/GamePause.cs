using UnityEngine;

namespace Project.Game
{
    /// <summary>
    /// ゲームのポーズを管理する
    /// </summary>
    public class GamePause : MonoBehaviour
    {
        public static GamePause Instance { get; private set; }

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

        private void Start()
        {
            // TODO: 実装
        }
    }
}

