using System;
using System.Collections;
using UnityEngine;

namespace _01._Scripts
{
    public class AppleTweener : MonoBehaviour
    {
        #region Constants and Fields
        [SerializeField] private AnimationCurve _xCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
        [SerializeField] private AnimationCurve _yCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
        [SerializeField] private float _duration = 1f;

        private RectTransform _rectTransform;
        private Vector2 _from;
        private Vector2 _to;
        private Action _onFinish;

        #endregion

        #region Methods

        public void Play()
        {
            StopAllCoroutines();
            StartCoroutine(CoPlayTween());
        }

        public void Play(Vector2 from, Vector2 to, float? duration, Action onFinish = null)
        {
            _from = from;
            _to = to;
            _onFinish = onFinish;
            if (duration != null) _duration = (float)duration;
            Play();
        }

        private IEnumerator CoPlayTween()
        {
            var timer = 0f;
            while (true)
            {
                if (timer > _duration)
                {
                    _onFinish?.Invoke();
                    yield break;
                }

                var xValue = _xCurve.Evaluate(timer);
                var yValue = _yCurve.Evaluate(timer);
                var xPos = _from * (1f - xValue) + _to * xValue;
                var yPos = _from * (1f - yValue) + _to * yValue;

                _rectTransform.position = new Vector2(xPos.x, yPos.y);
                timer += Time.deltaTime / _duration;
                yield return null;
            }
        }

        #endregion

        #region MonoBehaviour Methods

        private void Start()
        {
            _rectTransform = GetComponent<RectTransform>();
        }

        #endregion
    }
}
