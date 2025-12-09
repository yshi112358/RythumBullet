using UnityEngine;
using UniRx;

namespace Project.Setting
{
    /// <summary>
    /// ゲーム設定を管理するSingleton
    /// PlayerPrefsを使用して設定を永続化
    /// </summary>
    public class SettingManager : MonoBehaviour
    {
        public static SettingManager Instance { get; private set; }

        private const string PLAYER_PREFS_KEY_TIME_OFFSET = "GameSetting_TimeOffset";
        private const string PLAYER_PREFS_KEY_MOUSE_SENSITIVITY = "GameSetting_MouseSensitivity";

        private ReactiveProperty<Setting> _currentSetting = new ReactiveProperty<Setting>(Setting.Default);
        public ReadOnlyReactiveProperty<Setting> currentSetting => _currentSetting.ToReadOnlyReactiveProperty();

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);

                // PlayerPrefsから設定を読み込む
                LoadSettings();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// PlayerPrefsから設定を読み込む
        /// </summary>
        private void LoadSettings()
        {
            var setting = new Setting
            {
                timeOffset = PlayerPrefs.GetFloat(PLAYER_PREFS_KEY_TIME_OFFSET, 0f),
                mouseSensitivity = PlayerPrefs.GetFloat(PLAYER_PREFS_KEY_MOUSE_SENSITIVITY, 1f)
            };

            _currentSetting.Value = setting;
        }

        /// <summary>
        /// 設定をPlayerPrefsに保存
        /// </summary>
        private void SaveSettings()
        {
            var setting = _currentSetting.Value;
            PlayerPrefs.SetFloat(PLAYER_PREFS_KEY_TIME_OFFSET, setting.timeOffset);
            PlayerPrefs.SetFloat(PLAYER_PREFS_KEY_MOUSE_SENSITIVITY, Mathf.Max(0.01f, setting.mouseSensitivity));
            PlayerPrefs.Save();
        }

        /// <summary>
        /// タイミングオフセットを設定
        /// </summary>
        public void SetTimeOffset(float timeOffset)
        {
            var setting = _currentSetting.Value.Clone();
            setting.timeOffset = timeOffset;
            _currentSetting.Value = setting;
            SaveSettings();
        }

        /// <summary>
        /// 現在のタイミングオフセットを取得
        /// </summary>
        public float GetTimeOffset()
        {
            return _currentSetting.Value.timeOffset;
        }

        /// <summary>
        /// マウス感度を設定（最小0.01）
        /// </summary>
        public void SetMouseSensitivity(float sensitivity)
        {
            var setting = _currentSetting.Value.Clone();
            setting.mouseSensitivity = Mathf.Max(0.01f, sensitivity);
            _currentSetting.Value = setting;
            SaveSettings();
        }

        /// <summary>
        /// 現在のマウス感度を取得
        /// </summary>
        public float GetMouseSensitivity()
        {
            return Mathf.Max(0.01f, _currentSetting.Value.mouseSensitivity);
        }

        /// <summary>
        /// 設定をリセット（デフォルト値に戻す）
        /// </summary>
        public void ResetToDefault()
        {
            _currentSetting.Value = Setting.Default;
            SaveSettings();
        }
    }
}

