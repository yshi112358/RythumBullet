using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Project.Setting;

namespace Project.Setting.UI
{
    /// <summary>
    /// 設定メニューUI
    /// </summary>
    public class SettingMenuUI : MonoBehaviour
    {
        [Header("UI Elements")]
        [SerializeField] private Slider _timeOffsetSlider;
        [SerializeField] private TextMeshProUGUI _timeOffsetValueText;
        [SerializeField] private Button _resetOffsetButton;
        [SerializeField] private Button _resetSensitivityButton;
        [SerializeField] private Button _closeButton;

        [Header("Setting")]
        [SerializeField] private float _timeOffsetMin = -0.5f; // -500ms
        [SerializeField] private float _timeOffsetMax = 0.5f;   // +500ms

        [Header("Mouse Sensitivity")]
        [SerializeField] private Slider _mouseSensitivitySlider;
        [SerializeField] private TextMeshProUGUI _mouseSensitivityValueText;
        [SerializeField] private float _mouseSensitivityMin = 0.1f;
        [SerializeField] private float _mouseSensitivityMax = 5f;

        private void Start()
        {
            InitializeUI();
            LoadCurrentSettings();
            SetupEventListeners();
        }

        /// <summary>
        /// UIを初期化
        /// </summary>
        private void InitializeUI()
        {
            if (_timeOffsetSlider != null)
            {
                _timeOffsetSlider.minValue = _timeOffsetMin;
                _timeOffsetSlider.maxValue = _timeOffsetMax;
            }

            if (_mouseSensitivitySlider != null)
            {
                _mouseSensitivitySlider.minValue = _mouseSensitivityMin;
                _mouseSensitivitySlider.maxValue = _mouseSensitivityMax;
                _mouseSensitivitySlider.wholeNumbers = false;
            }
        }

        /// <summary>
        /// 現在の設定を読み込んでUIに反映
        /// </summary>
        private void LoadCurrentSettings()
        {
            if (SettingManager.Instance == null)
            {
                Debug.LogWarning("SettingManager.Instance is null");
                return;
            }

            var setting = SettingManager.Instance.currentSetting.Value;

            if (_timeOffsetSlider != null)
            {
                _timeOffsetSlider.value = setting.timeOffset;
                UpdateTimeOffsetText(setting.timeOffset);
            }

            if (_mouseSensitivitySlider != null)
            {
                _mouseSensitivitySlider.value = setting.mouseSensitivity;
                UpdateMouseSensitivityText(setting.mouseSensitivity);
            }
        }

        /// <summary>
        /// イベントリスナーを設定
        /// </summary>
        private void SetupEventListeners()
        {
            if (_timeOffsetSlider != null)
            {
                _timeOffsetSlider.onValueChanged.AddListener(OnTimeOffsetChanged);
            }

            if (_mouseSensitivitySlider != null)
            {
                _mouseSensitivitySlider.onValueChanged.AddListener(OnMouseSensitivityChanged);
            }

            if (_resetOffsetButton != null)
            {
                _resetOffsetButton.onClick.AddListener(OnResetOffsetButtonClicked);
            }

            if (_resetSensitivityButton != null)
            {
                _resetSensitivityButton.onClick.AddListener(OnResetSensitivityButtonClicked);
            }

            if (_closeButton != null)
            {
                _closeButton.onClick.AddListener(OnCloseButtonClicked);
            }
        }

        /// <summary>
        /// タイミングオフセットスライダーの値変更時
        /// </summary>
        private void OnTimeOffsetChanged(float value)
        {
            if (SettingManager.Instance == null) return;

            SettingManager.Instance.SetTimeOffset(value);
            UpdateTimeOffsetText(value);
        }

        /// <summary>
        /// マウス感度スライダーの値変更時
        /// </summary>
        private void OnMouseSensitivityChanged(float value)
        {
            if (SettingManager.Instance == null) return;

            SettingManager.Instance.SetMouseSensitivity(value);
            UpdateMouseSensitivityText(value);
        }

        /// <summary>
        /// タイミングオフセットの表示テキストを更新
        /// </summary>
        private void UpdateTimeOffsetText(float value)
        {
            if (_timeOffsetValueText != null)
            {
                // ミリ秒で表示
                int ms = Mathf.RoundToInt(value * 1000f);
                _timeOffsetValueText.text = $"{ms:+#;-#;0}ms";
            }
        }

        /// <summary>
        /// マウス感度の表示テキストを更新
        /// </summary>
        private void UpdateMouseSensitivityText(float value)
        {
            if (_mouseSensitivityValueText != null)
            {
                _mouseSensitivityValueText.text = $"x{value:0.00}";
            }
        }

        /// <summary>
        /// リセットボタンクリック時
        /// </summary>
        private void OnResetOffsetButtonClicked()
        {
            if (SettingManager.Instance == null) return;

            SettingManager.Instance.SetTimeOffset(0f);
            if (_timeOffsetSlider != null)
            {
                _timeOffsetSlider.value = 0f;
                UpdateTimeOffsetText(0f);
            }
        }

        private void OnResetSensitivityButtonClicked()
        {
            if (SettingManager.Instance == null) return;

            SettingManager.Instance.SetMouseSensitivity(1f);
            if (_mouseSensitivitySlider != null)
            {
                _mouseSensitivitySlider.value = 1f;
                UpdateMouseSensitivityText(1f);
            }
        }

        /// <summary>
        /// 閉じるボタンクリック時
        /// </summary>
        private void OnCloseButtonClicked()
        {
            gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            // イベントリスナーを解除
            if (_timeOffsetSlider != null)
            {
                _timeOffsetSlider.onValueChanged.RemoveListener(OnTimeOffsetChanged);
            }

            if (_mouseSensitivitySlider != null)
            {
                _mouseSensitivitySlider.onValueChanged.RemoveListener(OnMouseSensitivityChanged);
            }

            if (_resetOffsetButton != null)
            {
                _resetOffsetButton.onClick.RemoveListener(OnResetOffsetButtonClicked);
            }

            if (_resetSensitivityButton != null)
            {
                _resetSensitivityButton.onClick.RemoveListener(OnResetSensitivityButtonClicked);
            }

            if (_closeButton != null)
            {
                _closeButton.onClick.RemoveListener(OnCloseButtonClicked);
            }
        }
    }
}

