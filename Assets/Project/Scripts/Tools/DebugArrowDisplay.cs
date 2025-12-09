using UnityEngine;

namespace Project.Tools
{
    /// <summary>
    /// デバッグ用：ある座標からある座標に矢印を表示する
    /// </summary>
    public class DebugArrowDisplay : MonoBehaviour
    {
        [Header("矢印設定")]
        /// <summary>
        /// 矢印の始点のTransform（SerializeFieldで初期化可能）
        /// </summary>
        [SerializeField] private Transform _startTransform;

        /// <summary>
        /// 矢印の終点のTransform（SerializeFieldで初期化可能）
        /// </summary>
        [SerializeField] private Transform _endTransform;

        /// <summary>
        /// 矢印の色
        /// </summary>
        [SerializeField] private Color _arrowColor = Color.red;

        /// <summary>
        /// 矢印の太さ
        /// </summary>
        [SerializeField] private float _arrowWidth = 0.1f;

        /// <summary>
        /// 矢印を表示するかどうか
        /// </summary>
        [SerializeField] private bool _showArrow = true;

        /// <summary>
        /// 矢印の始点のTransformを設定
        /// </summary>
        public Transform startTransform
        {
            get => _startTransform;
            set => _startTransform = value;
        }

        /// <summary>
        /// 矢印の終点のTransformを設定
        /// </summary>
        public Transform endTransform
        {
            get => _endTransform;
            set => _endTransform = value;
        }

        /// <summary>
        /// 矢印の色を設定
        /// </summary>
        public Color arrowColor
        {
            get => _arrowColor;
            set => _arrowColor = value;
        }

        /// <summary>
        /// 矢印を表示するかどうかを設定
        /// </summary>
        public bool showArrow
        {
            get => _showArrow;
            set => _showArrow = value;
        }

        private void OnDrawGizmos()
        {
            if (!_showArrow) return;

            // Transformが設定されていない場合は描画しない
            if (_startTransform == null || _endTransform == null) return;

            // 始点と終点の位置を取得
            Vector3 startPos = _startTransform.position;
            Vector3 endPos = _endTransform.position;

            // 始点と終点が同じ場合は描画しない
            if (startPos == endPos) return;

            // 矢印の色を設定
            Gizmos.color = _arrowColor;

            // メインラインを描画
            Gizmos.DrawLine(startPos, endPos);

            // 矢印の先端を描画
            DrawArrowHead(startPos, endPos);
        }

        /// <summary>
        /// 矢印の先端を描画
        /// </summary>
        private void DrawArrowHead(Vector3 start, Vector3 end)
        {
            Vector3 direction = (end - start).normalized;
            Vector3 perpendicular = new Vector3(-direction.y, direction.x, 0f);

            // 矢印のサイズ
            float arrowHeadSize = _arrowWidth * 2f;

            // 矢印の先端の3つの頂点を計算
            Vector3 arrowTip = end;
            Vector3 arrowBase = end - direction * arrowHeadSize;
            Vector3 arrowLeft = arrowBase + perpendicular * arrowHeadSize * 0.5f;
            Vector3 arrowRight = arrowBase - perpendicular * arrowHeadSize * 0.5f;

            // 矢印の先端を描画
            Gizmos.DrawLine(arrowTip, arrowLeft);
            Gizmos.DrawLine(arrowTip, arrowRight);
            Gizmos.DrawLine(arrowLeft, arrowRight);
        }

        /// <summary>
        /// 実行時に矢印の位置を更新する
        /// </summary>
        public void UpdateArrow(Transform start, Transform end)
        {
            _startTransform = start;
            _endTransform = end;
        }
    }
}

