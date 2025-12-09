using UnityEngine;
using Project.Setting.UI;

namespace Project.Setting.UI
{
    /// <summary>
    /// 設定メニューを開くボタン
    /// </summary>
    public class SettingButton : MonoBehaviour
    {
        [SerializeField] private GameObject _settingMenuPanel;

        public void OnClick()
        {
            if (_settingMenuPanel != null)
            {
                _settingMenuPanel.SetActive(true);
            }
            else
            {
                Debug.LogWarning("SettingMenuPanel is not assigned to SettingButton");
            }
        }
    }
}

