using UnityEngine;

namespace Project.Result.UI
{
    public class ResultMaxLoopUI : MonoBehaviour
    {
        [SerializeField] private RectTransform _itemA;
        [SerializeField] private RectTransform _itemB;
        [SerializeField] private float _speed = 120f; // 右方向(px/sec)
        [SerializeField] private float _gap = 60f;    // 並び間隔

        private RectTransform _parentRt;
        private float _aWidth;
        private float _bWidth;
        [SerializeField] private float _extraMargin = 16f; // 画面外に抜けたと見なす追加マージン

        private void Awake()
        {
            _parentRt = GetComponent<RectTransform>();
        }

        private void Start()
        {
            UpdateItemWidths();
            PlaceInitial();
        }

        private void Update()
        {
            if (_itemA == null || _itemB == null || _parentRt == null) return;

            float dt = Time.unscaledDeltaTime;
            Vector2 a = _itemA.anchoredPosition;
            Vector2 b = _itemB.anchoredPosition;
            a.x += _speed * dt;
            b.x += _speed * dt;

            float halfParent = _parentRt.rect.width * 0.5f;

            // 右端を完全に抜けたら（右端=中心+幅/2 より右へ、右端側にも余白を考慮）
            if ((a.x + (_aWidth * 0.5f)) > (halfParent + _extraMargin))
            {
                a.x = b.x - (_bWidth * 0.5f) - _gap - (_aWidth * 0.5f);
            }
            if ((b.x + (_bWidth * 0.5f)) > (halfParent + _extraMargin))
            {
                b.x = a.x - (_aWidth * 0.5f) - _gap - (_bWidth * 0.5f);
            }

            _itemA.anchoredPosition = a;
            _itemB.anchoredPosition = b;
        }

        private void OnRectTransformDimensionsChange()
        {
            // 親サイズやテキスト変更時の再計算
            UpdateItemWidths();
        }

        private void UpdateItemWidths()
        {
            if (_itemA != null)
            {
                _aWidth = _itemA.rect.width * _itemA.lossyScale.x;
            }
            if (_itemB != null)
            {
                _bWidth = _itemB.rect.width * _itemB.lossyScale.x;
            }
        }

        private void PlaceInitial()
        {
            if (_itemA == null || _itemB == null || _parentRt == null) return;

            float halfParent = _parentRt.rect.width * 0.5f;
            // 初期位置: A を親左外、B を A の更に左側に配置
            Vector2 a = _itemA.anchoredPosition;
            Vector2 b = _itemB.anchoredPosition;
            a.x = -halfParent - (_aWidth * 0.5f) - _extraMargin;
            b.x = a.x - (_aWidth * 0.5f) - _gap - (_bWidth * 0.5f);
            _itemA.anchoredPosition = a;
            _itemB.anchoredPosition = b;
        }
    }
}

