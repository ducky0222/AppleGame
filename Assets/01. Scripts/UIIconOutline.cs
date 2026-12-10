using UnityEngine;
using UnityEngine.UI;

namespace _01._Scripts
{
    [ExecuteAlways]
    [RequireComponent(typeof(Image))]
    public class UIIconOutline : MonoBehaviour
    {
        [Header("Outline Properties")]
        [SerializeField] private Color _outlineColor = Color.white;
        [Range(0f, 100f)]
        [SerializeField] private float _outlineWidth = 3f;
        [Range(0.01f, 1f)]
        [SerializeField] private float _outlineSoftness = 0.2f;

        private Image _targetImage;
        private Material _instanceMaterial;

        private static readonly int _OutlineColorID = Shader.PropertyToID("_OutlineColor");
        private static readonly int _OutlineWidthID = Shader.PropertyToID("_OutlineWidth");
        private static readonly int _OutlineSoftnessID = Shader.PropertyToID("_OutlineSoftness");

        public Color OutlineColor
        {
            get => _outlineColor;
            set { _outlineColor = value; UpdateMaterial(); }
        }

        public float OutlineWidth
        {
            get => _outlineWidth;
            set { _outlineWidth = value; UpdateMaterial(); }
        }

        private void OnEnable()
        {
            _targetImage = GetComponent<Image>();
            SetupMaterial();
            UpdateMaterial();
        }

        private void OnValidate()
        {
            if (_targetImage == null) _targetImage = GetComponent<Image>();
            if (_instanceMaterial == null) SetupMaterial();
            UpdateMaterial();
        }

        private void SetupMaterial()
        {
            Shader shader = Shader.Find("Custom/UI_IconOutline");
            if (shader == null)
            {
                Debug.LogError("Custom/UI_IconOutline 셰이더를 찾을 수 없습니다.");
                return;
            }

            if (_instanceMaterial == null)
            {
                _instanceMaterial = new Material(shader)
                {
                    hideFlags = HideFlags.HideAndDontSave
                };
            }
            _targetImage.material = _instanceMaterial;
        }

        private void UpdateMaterial()
        {
            if (_instanceMaterial == null) return;

            _instanceMaterial.SetColor(_OutlineColorID, _outlineColor);
            _instanceMaterial.SetFloat(_OutlineWidthID, _outlineWidth);
            _instanceMaterial.SetFloat(_OutlineSoftnessID, _outlineSoftness);
        }

        private void OnDisable()
        {
            if (_targetImage != null)
            {
                _targetImage.material = null;
            }
        }

        private void OnDestroy()
        {
            if (_instanceMaterial != null)
            {
                if (Application.isPlaying) Destroy(_instanceMaterial);
                else DestroyImmediate(_instanceMaterial);
            }
        }
    }
}
