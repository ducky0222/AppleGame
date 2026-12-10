using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _01._Scripts
{
    public class AppleSlot : MonoBehaviour
    {
        #region Constants and Fields

        [Header("사과 이미지"), SerializeField] private Image _appleImage;
        [SerializeField] private Image _tipImage;
        [Header("사과 숫자"), SerializeField] private TextMeshProUGUI _numberText;
        [Header("Easing 이펙트용"), SerializeField] private AppleTweener _appleTweener;
        private RectTransform _gridRectTransform;
        private UIIconOutline _iconOutline;
        private static int _prevRandom;

        #endregion

        #region Public Properties and Operators

        public int Number { get; private set; }
        public RectTransform RectTrans { get; private set; }
        public bool IsCleared { get; private set; }

        #endregion

        #region Methods

        public void Init(int number)
        {
            Number = number;
            _numberText.text = number.ToString();
            _appleImage.enabled = true;
            _tipImage.enabled = true;
            _numberText.enabled = true;
            _iconOutline.enabled = false;
        }

        public void SetHighlight(bool isSelected)
        {
            if (IsCleared) return;
            _iconOutline.enabled = isSelected;
        }

        public void PlayEffect()
        {
            int random;
            do
            {
                random = Random.Range(-1, 2);
            } while (random == _prevRandom);

            Vector2 from = RectTrans.position;
            var to = from + new Vector2(random * Random.Range(_gridRectTransform.sizeDelta.x * 0.5f,
                    _gridRectTransform.sizeDelta.x), -_gridRectTransform.sizeDelta.y);
            _appleTweener.Play(from, to, null, ClearApple);
            _prevRandom = random;
        }

        public void ClearApple()
        {
            IsCleared = true;
            Number = 0;
            _appleImage.enabled = false;
            _tipImage.enabled = false;
            _numberText.enabled = false;
            _iconOutline.enabled = false;
        }

        public void RaycastDisable()
        {
            _appleImage.raycastTarget = false;
            _tipImage.raycastTarget = false;
        }

        #endregion

        #region MonoBehaviour Methods

        private void Awake()
        {
            _iconOutline = _appleImage.gameObject.GetComponent<UIIconOutline>();
            RectTrans = GetComponent<RectTransform>();
            _gridRectTransform = transform.parent.gameObject.GetComponent<RectTransform>();
        }

        #endregion
    }
}
