using UnityEngine;
using UniRx;
using System;

namespace Project.Score
{
    [Serializable]
    public class ScoreData
    {
        // private field
        [SerializeField] private ReactiveProperty<int> _score = new ReactiveProperty<int>(0);
        [SerializeField] private ReactiveProperty<int> _combo = new ReactiveProperty<int>(0);
        [SerializeField] private ReactiveProperty<int> _maxCombo = new ReactiveProperty<int>(0);
        [SerializeField] private ReactiveProperty<int> _miss = new ReactiveProperty<int>(0);
        [SerializeField] private ReactiveProperty<int> _good = new ReactiveProperty<int>(0);
        [SerializeField] private ReactiveProperty<int> _just = new ReactiveProperty<int>(0);

        // public property
        public ReadOnlyReactiveProperty<int> score => _score.ToReadOnlyReactiveProperty();
        public ReadOnlyReactiveProperty<int> combo => _combo.ToReadOnlyReactiveProperty();
        public ReadOnlyReactiveProperty<int> maxCombo => _maxCombo.ToReadOnlyReactiveProperty();
        public ReadOnlyReactiveProperty<int> miss => _miss.ToReadOnlyReactiveProperty();
        public ReadOnlyReactiveProperty<int> good => _good.ToReadOnlyReactiveProperty();
        public ReadOnlyReactiveProperty<int> just => _just.ToReadOnlyReactiveProperty();

        public void IncreaseScore(int score)
        {
            _score.Value += score;
        }

        public void DecreaseScore(int score)
        {
            _score.Value -= score;
        }

        public void IncreaseCombo()
        {
            _combo.Value++;

            // 最大コンボ更新
            if (_maxCombo.Value < _combo.Value)
            {
                _maxCombo.Value = _combo.Value;
            }
        }

        public void ResetCombo()
        {
            _combo.Value = 0;
        }

        public void IncreaseMiss()
        {
            _miss.Value++;
        }

        public void IncreaseGood()
        {
            _good.Value++;
        }

        public void IncreaseJust()
        {
            _just.Value++;
        }

        /// <summary>
        /// 全てのスコアデータをリセット
        /// </summary>
        public void ResetAll()
        {
            _score.Value = 0;
            _combo.Value = 0;
            _maxCombo.Value = 0;
            _miss.Value = 0;
            _good.Value = 0;
            _just.Value = 0;
        }
    }
}

