using UnityEngine;

namespace Components
{
    public class ScalePulser : MonoBehaviour
    {
        private float _defaultScale = 1f;
        private float _minScale = 0.8f;
        private float _maxScale = 1.2f;
        private float _pulseSpeed = 1f;
        
        private const float ThreshHold = 0.15f;
        
        private float _scale;
        private bool _up = true;

        public void Configure(ScalePulserSettings settings)
        {
            _defaultScale = settings.defaultScale;
            _minScale = settings.minScale;
            _maxScale = settings.maxScale;
            _pulseSpeed = settings.scalePulseSpeed;          
        }
        
        public void Enable()
        {
            this.enabled = true;
            _scale = _defaultScale;
        }       

        public void Disable()
        {
            transform.localScale = Vector3.one * _defaultScale;
            this.enabled = false;
        }
        
        private void Start()
        {
            _scale = Random.Range(_minScale, _maxScale);
        }       
        
        private void Update()
        {
            if (_up)
            {
                _scale = Mathf.Lerp(_scale, _maxScale, Time.deltaTime * _pulseSpeed);
                if (_scale >= _maxScale - ThreshHold) 
                    _up = false;
            }
            else
            {
                _scale = Mathf.Lerp(_scale, _minScale, Time.deltaTime * _pulseSpeed);
                if (_scale <= _minScale + ThreshHold) 
                    _up = true;               
            }
            transform.localScale = Vector3.one * _scale;           
        }
    }
    
    [System.Serializable]
    public class ScalePulserSettings
    {
        [SerializeField] [Range(0.1f, 10)] public float defaultScale = 1f;
        [SerializeField] [Range(0.1f, 10)] public float minScale = 6f;
        [SerializeField] [Range(0.1f, 10)] public float maxScale = 10f;
        [SerializeField] [Range(0.1f, 10)] public float scalePulseSpeed = 5f;
    }   
}
