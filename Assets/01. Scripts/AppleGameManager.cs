using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace _01._Scripts
{
    public class AppleGameManager : MonoBehaviour
    {
        #region Constants and Fields

        [Header("보드 생성 설정"), SerializeField] private Transform _boardGrid;
        [SerializeField] private GameObject _applePrefab;
        [SerializeField] private int _columnns = 17;
        [SerializeField] private int _rows = 10;
        [Header("UI Canvas"), SerializeField] private Canvas _rootCanvas;
        [Header("점수"), SerializeField] private TextMeshProUGUI _scoreText;
        [Header("드래그 시 선택 박스"), SerializeField] private Image _selectBoxImg;
        [SerializeField] private Color _selectedColor = Color.yellow;
        [SerializeField] private Color _isTenColor = Color.red;
        [SerializeField] private float _alpha = 0.128f;
        [Header("시간 타이머"), SerializeField] private Slider _timeSlider;
        [Header("종료 연출"), SerializeField] private GameObject _final;
        [SerializeField] private TextMeshProUGUI _finalScoreTxt;
        [SerializeField] private GameObject _selectBox;

        private readonly List<AppleSlot> _allApples = new();
        private readonly List<AppleSlot> _selectedApples = new();

        private InputAction _pointerPosAction;
        private InputAction _clickAction;
        private Vector2 _dragStartPos;
        private bool _isDragging;
        private RectTransform _dragRect;
        private int _score;
        private readonly StringBuilder _scoreTxtBuilder = new();
        private float _timer;
        private const float _TIME_OVER_LIMIT = 120f;
        private bool _isTimeOver;
        private bool _isGameOver;
        private bool _hasMadeTen;

        #endregion

        #region Methods

        public void RestartGame()
        {
            var count = _allApples.Count;
            for (var i = 0; i < count; i++) Destroy(_allApples[i].gameObject);
            _allApples.Clear();
            _selectedApples.Clear();
            _isTimeOver = false;
            _isGameOver = false;
            _timer = 0f;
            _score = 0;
            GenerateBoard();
            UpdateScore();
            _final.SetActive(false);
            _dragRect.sizeDelta = Vector2.zero;
            _selectBox.SetActive(true);
        }

        private void GenerateBoard()
        {
            var total = _columnns * _rows;

            for (var i = 0; i < total; i++)
            {
                var apple = Instantiate(_applePrefab, _boardGrid).GetComponent<AppleSlot>();
                apple.Init(Random.Range(1, 10));
                _allApples.Add(apple);
            }
        }

        private void OnDragStart(InputAction.CallbackContext context)
        {
            if (_isGameOver) return;
            _dragStartPos = _pointerPosAction.ReadValue<Vector2>();
            _isDragging = true;
            _dragRect.SetAsLastSibling();
            _dragRect.sizeDelta = Vector2.zero;
            _selectBoxImg.gameObject.SetActive(true);
        }

        private void OnDragEnd(InputAction.CallbackContext context)
        {
            if (!_isDragging || _isGameOver) return;
            _dragRect.gameObject.SetActive(false);
            _isDragging = false;

            var count = _selectedApples.Count;


            if (_hasMadeTen)
            {
                _score += count;
                UpdateScore();
                for (var i = 0; i < count; i++) _selectedApples[i].PlayEffect();
            }
            else
            {
                for (var i = 0; i < count; i++) _selectedApples[i].SetHighlight(false);
            }
            _selectedApples.Clear();
        }

        private void UpdateSelectedApples(Rect selectedRect)
        {
            _selectedApples.Clear();
            var count = _allApples.Count;
            var uiCam = _rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _rootCanvas.worldCamera;
            for (var i = 0; i < count; i++)
            {
                var apple = _allApples[i];
                if (apple.IsCleared) continue;
                var appleScreenPos = RectTransformUtility.WorldToScreenPoint(uiCam, apple.RectTrans.position);
                var isInside = selectedRect.Contains(appleScreenPos);
                apple.SetHighlight(isInside);
                if (isInside)
                {
                    _selectedApples.Add(apple);
                }
            }

            UpdateDragBoxColor();
        }

        private void UpdateDragBoxColor()
        {
            if (_selectedApples.Count > 0)
            {
                _selectBoxImg.color = _selectedColor;

                var sum = 0;
                var selectedCount = _selectedApples.Count;
                for (var i = 0; i < selectedCount; i++) sum += _selectedApples[i].Number;
                if (sum == 10)
                {
                    _selectBoxImg.color = _isTenColor;
                    _hasMadeTen = true;
                }
                else
                {
                    _selectBoxImg.color = _selectedColor;
                    _hasMadeTen = false;
                }
            }
            else _selectBoxImg.color = _selectedColor;
        }

        private void UpdateScore()
        {
            _scoreTxtBuilder.AppendFormat("{0:n0}", _score);
            _scoreText.text = _scoreTxtBuilder.ToString();
            _scoreTxtBuilder.Clear();
        }

        private void UpdateTimer()
        {
            if (_isTimeOver) return;

            if (_timer >= _TIME_OVER_LIMIT)
            {
                _isTimeOver = true;
                return;
            }

            _timeSlider.value = 1f - (_timer / _TIME_OVER_LIMIT);
            _timer += Time.deltaTime;
        }

        private void WhenGameFinish()
        {
            _isGameOver = true;
            _final.SetActive(true);
            _finalScoreTxt.text = $"{_score:n0}";
            _dragRect.sizeDelta = Vector2.zero;
            _isDragging = false;
            _selectBox.SetActive(false);
            var count = _allApples.Count;
            for (var i = 0; i < count; i++) _allApples[i].RaycastDisable();
            var selectedCount = _selectedApples.Count;
            for (var i = 0; i < selectedCount; i++) _selectedApples[i].SetHighlight(false);
        }

        #endregion

        #region MonoBehaviour Methods

        private void Awake()
        {
            var mouseControl = InputSystem.actions.FindActionMap("MouseControl");
            _pointerPosAction = mouseControl.FindAction("PointerPosition");
            _clickAction = mouseControl.FindAction("LeftClick");
            _dragRect = _selectBoxImg.GetComponent<RectTransform>();
            _selectBoxImg.gameObject.SetActive(false);
            _isTenColor.a = _alpha;
            _selectedColor.a = _alpha;
            _final.SetActive(false);
        }

        private void OnEnable()
        {
            _clickAction.started += OnDragStart;
            _clickAction.canceled += OnDragEnd;
        }

        private void OnDisable()
        {
            _clickAction.started -= OnDragStart;
            _clickAction.canceled -= OnDragEnd;
        }

        private void Start()
        {
            GenerateBoard();
            UpdateScore();
        }

        private void Update()
        {
            if (_isTimeOver)
            {
                if (_isGameOver) return;
                WhenGameFinish();
            }

            UpdateTimer();

            if (!_isDragging) return;

            var curPointerPos = _pointerPosAction.ReadValue<Vector2>();
            var min = Vector2.Min(_dragStartPos, curPointerPos);
            var max = Vector2.Max(_dragStartPos, curPointerPos);
            var selectedRect = Rect.MinMaxRect(min.x, min.y, max.x, max.y);

            RectTransformUtility.ScreenPointToWorldPointInRectangle(_dragRect, _dragStartPos,
                null, out var dragRectStart);
            RectTransformUtility.ScreenPointToWorldPointInRectangle(_dragRect, curPointerPos,
                null, out var dragRectEnd);

            min = Vector2.Min(dragRectStart, dragRectEnd);
            max = Vector2.Max(dragRectStart, dragRectEnd);

            var center = (min + max) * 0.5f;
            _dragRect.position = center;
            _dragRect.sizeDelta = max - min;
            _dragRect.position = selectedRect.center;
            _dragRect.sizeDelta = selectedRect.size;

            UpdateSelectedApples(selectedRect);
        }

        #endregion
    }
}
