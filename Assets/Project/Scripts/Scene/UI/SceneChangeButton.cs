using UnityEngine;
using UnityEngine.UI;
using Project.Scene;

namespace Project.Scene.UI
{
    /// <summary>
    /// ボタンにアタッチしてシーンを切り替えるスクリプト
    /// 自動で Button.onClick に購読を追加/解除します。
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class SceneChangeButton : MonoBehaviour
    {
        [Header("Scene Settings")]
        [SerializeField] private string _sceneName;

        [Header("Options")]
        [SerializeField] private bool _useCustomSceneManager = true; // true: Project.Scene.SceneManager を使用

        private Button _button;

        private void Awake()
        {
            _button = GetComponent<Button>();
        }

        private void OnEnable()
        {
            if (_button != null)
            {
                _button.onClick.AddListener(OnClicked);
            }

        }

        private void OnDisable()
        {
            if (_button != null)
            {
                _button.onClick.RemoveListener(OnClicked);
            }

        }

        private void OnClicked()
        {
            if (string.IsNullOrEmpty(_sceneName))
            {
                Debug.LogWarning($"SceneChangeButton: シーン名が設定されていません ({gameObject.name})");
                return;
            }

            if (_useCustomSceneManager && SceneManager.Instance != null)
            {
                // カスタムの非同期シーンローダーを使用（Loading演出付き）
                SceneManager.Instance.LoadScene(_sceneName);
            }
            else
            {
                // フォールバックとして標準APIで遷移
                UnityEngine.SceneManagement.SceneManager.LoadScene(_sceneName);
            }
        }

        // インスペクター上で SceneNameAttribute により選択します
    }
}


