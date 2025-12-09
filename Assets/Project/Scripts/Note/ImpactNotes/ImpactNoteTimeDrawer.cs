using UnityEngine;
using UniRx;
using UniRx.Triggers;
using Project.Note.Interface;

namespace Project.Note
{
    /// <summary>
    /// ImpactNoteの時間表示を管理するクラス
    /// 円のスケールで残り時間を表現
    /// </summary>
    public class ImpactNoteTimeDrawer : MonoBehaviour
    {
        private Vector3 _initialScale; // 初期スケール
        [SerializeField] private float _initialScaleRatio;
        [SerializeField] private float _targetScaleRatio;
        private float _shrinkSpeed; // 縮む速度（1秒あたりの縮む割合）

        private INoteInteractive _impactNoteRoot => GetComponentInParent<INoteInteractive>();

        private void Start()
        {
            InitializeCircle();
            this.UpdateAsObservable().Subscribe(_ => ShrinkCircle()).AddTo(this);
        }

        private void InitializeCircle()
        {
            _initialScale = new Vector3(_initialScaleRatio, _initialScaleRatio, 1);
            transform.localScale = _initialScale;
            _shrinkSpeed = (_initialScaleRatio - _targetScaleRatio) / _impactNoteRoot.timeToJudge;
        }

        /// <summary>
        /// 円を縮める
        /// </summary>
        private void ShrinkCircle()
        {
            if (_shrinkSpeed <= 0) return;

            // 現在のスケールから縮む速度分を引く
            Vector3 currentScale = transform.localScale;
            float shrinkAmount = _shrinkSpeed * Time.deltaTime;

            Vector3 newScale = currentScale - new Vector3(shrinkAmount, shrinkAmount, 0f);

            // 0以下になったら0にして終了
            if (newScale.x <= _targetScaleRatio || newScale.y <= _targetScaleRatio)
                return;

            transform.localScale = newScale;
        }
    }
}

