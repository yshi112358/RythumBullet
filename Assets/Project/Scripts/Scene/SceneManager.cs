using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UniRx;

namespace Project.Scene
{
    public class SceneManager : MonoBehaviour
    {
        public static SceneManager Instance { get; private set; }

        private AsyncOperation _currentLoadingOperation;

        private ReactiveProperty<bool> _isLoaded = new ReactiveProperty<bool>(true);
        public ReadOnlyReactiveProperty<bool> isLoaded => _isLoaded.ToReadOnlyReactiveProperty();

        [SerializeField] private string _loadingSceneName = "Loading";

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

        /// <summary>
        /// シーンを非同期で読み込む
        /// </summary>
        /// <param name="sceneName">読み込むシーン名</param>
        public void LoadScene(string sceneName)
        {
            _isLoaded.Value = false;
            StartCoroutine(LoadMainSceneAdditiveThenUnloadPrevious(sceneName));
        }

        /// <summary>
        /// シーンを非同期で読み込み、進行状況を監視できるメソッド
        /// </summary>
        /// <param name="sceneName">読み込むシーン名</param>
        /// <param name="onProgress">進行状況のコールバック（0.0f～1.0f）</param>
        /// <param name="onComplete">読み込み完了時のコールバック</param>
        public void LoadScene(string sceneName, System.Action<float> onProgress = null, System.Action onComplete = null)
        {
            _isLoaded.Value = false;
            StartCoroutine(LoadMainSceneAdditiveThenUnloadPrevious(sceneName, onProgress, onComplete));
        }

        // 非同期ロードの全処理は本メソッドに集約する

        /// <summary>
        /// 目的のシーンをAdditiveで読み込み、アクティブ化後に直前のシーンをUnloadする
        /// </summary>
        private IEnumerator LoadMainSceneAdditiveThenUnloadPrevious(string sceneName, System.Action<float> onProgress = null, System.Action onComplete = null)
        {
            // 1) 現在のアクティブシーンを保持
            var previousActiveScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();

            // 2) Loadingシーンを（設定されていれば）Additiveで先にロード
            if (!string.IsNullOrEmpty(_loadingSceneName))
            {
                var loadLoading = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(_loadingSceneName, LoadSceneMode.Additive);
                while (!loadLoading.isDone)
                {
                    yield return null;
                }
                // 2.5) カメラスタックをLoading表示用に切り替え
                SceneCameraStack.SetCameraStack(previousActiveScene.name, _loadingSceneName);
                // 2.6) アニメーションの演出待機
                yield return new WaitForSecondsRealtime(2.5f);
            }

            // 4) 直前のシーンをUnload
            if (previousActiveScene.IsValid() && previousActiveScene.name != sceneName)
            {
                UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(previousActiveScene);
            }

            // 3) 目的のシーンをAdditiveで非同期ロード（進行状況コールバック）
            _currentLoadingOperation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            _currentLoadingOperation.allowSceneActivation = true;
            while (!_currentLoadingOperation.isDone)
            {
                float progress = _currentLoadingOperation.progress;
                onProgress?.Invoke(progress);
                yield return null;
            }

            // 5) 読み込んだシーンをアクティブ化
            var loadedScene = UnityEngine.SceneManagement.SceneManager.GetSceneByName(sceneName);
            if (loadedScene.IsValid())
            {
                UnityEngine.SceneManagement.SceneManager.SetActiveScene(loadedScene);
            }
            // 6) カメラスタックを新シーン基準に再構成（LoadingをOverlayとして残す場合）
            if (previousActiveScene.IsValid() && loadedScene.IsValid())
            {
                SceneCameraStack.SetCameraStack(loadedScene.name, _loadingSceneName);
            }



            // 7) 完了コールバックと状態更新
            onComplete?.Invoke();
            _isLoaded.Value = true;
        }

        /// <summary>
        /// 現在の読み込み操作を取得（進行状況の監視に使用）
        /// </summary>
        public AsyncOperation GetCurrentLoadingOperation()
        {
            return _currentLoadingOperation;
        }

        /// <summary>
        /// Loading シーンをアンロードする
        /// </summary>
        public AsyncOperation UnloadLoadingScene()
        {
            if (string.IsNullOrEmpty(_loadingSceneName)) return null;

            var loadingScene = UnityEngine.SceneManagement.SceneManager.GetSceneByName(_loadingSceneName);
            if (loadingScene.IsValid() && loadingScene.isLoaded)
            {
                return UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(loadingScene);
            }

            return null;
        }
    }
}

