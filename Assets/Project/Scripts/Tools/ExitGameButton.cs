using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Project.Tools
{
    /// <summary>
    /// ボタン押下でゲームを終了する
    /// </summary>
    public class ExitGameButton : MonoBehaviour
    {
        /// <summary>
        /// UIのOnClickから呼び出してください
        /// </summary>
        public void OnExitButtonClicked()
        {
#if UNITY_EDITOR
            // エディタでは再生停止
            EditorApplication.isPlaying = false;
#else
            // ビルド後はアプリ終了
            Application.Quit();
#endif
        }
    }
}


