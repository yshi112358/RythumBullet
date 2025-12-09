using UnityEngine;

namespace Project.Setting
{
    /// <summary>
    /// ゲーム設定を保持するクラス
    /// </summary>
    [System.Serializable]
    public class Setting
    {
        /// <summary>
        /// タイミングオフセット（秒）
        /// プラス値：ノートが早く出現（音楽が遅れている）
        /// マイナス値：ノートが遅く出現（音楽が進んでいる）
        /// </summary>
        [SerializeField] private float _timeOffset = 0f;
        public float timeOffset
        {
            get => _timeOffset;
            set => _timeOffset = value;
        }

        /// <summary>
        /// マウス感度（相対移動倍率）
        /// 1.0 が基準
        /// </summary>
        [SerializeField] private float _mouseSensitivity = 1f;
        public float mouseSensitivity
        {
            get => _mouseSensitivity;
            set => _mouseSensitivity = value;
        }

        /// <summary>
        /// デフォルト設定を取得
        /// </summary>
        public static Setting Default => new Setting
        {
            _timeOffset = 0f,
            _mouseSensitivity = 1f
        };

        /// <summary>
        /// 設定値をコピー
        /// </summary>
        public Setting Clone()
        {
            return new Setting
            {
                _timeOffset = this._timeOffset,
                _mouseSensitivity = this._mouseSensitivity
            };
        }
    }
}

