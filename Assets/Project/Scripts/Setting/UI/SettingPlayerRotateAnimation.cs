using UnityEngine;

namespace Project.Setting.UI
{
    /// <summary>
    /// UIオブジェクトを一定速度で回転させるだけのアニメーション
    /// RectTransform でも通常の Transform でも動作します。
    /// </summary>
    public class SettingPlayerRotateAnimation : MonoBehaviour
    {
        [Header("Rotation Settings")]
        [SerializeField] private float _degreesPerSecond = 90f; // 1秒あたりの回転角度（度）
        [SerializeField] private Vector3 _axis = new Vector3(0f, 0f, 1f); // 回転軸（デフォルトはZ軸）
        [SerializeField] private bool _clockwise = true; // 時計回り
        [SerializeField] private bool _useUnscaledTime = true; // ポーズ中も回転させたい場合は true

        private void Update()
        {
            float dt = _useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            float sign = _clockwise ? -1f : 1f; // UIはZ+が反時計回りのため、時計回りはマイナス
            float angle = _degreesPerSecond * dt * sign;

            transform.Rotate(_axis.normalized, angle, Space.Self);
        }
    }
}


