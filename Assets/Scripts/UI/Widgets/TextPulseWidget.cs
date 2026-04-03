using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace UI.Widgets
{
    public class TextPulseWidget : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] [Range(0.1f, 2)] private float baseScale = 1;
        [SerializeField] [Range(0.1f, 2)] private float grownScale = 1.4f;
        [SerializeField] [Range(0.1f, 3)] private float animationTime = 1;
        [SerializeField] [Range(0.1f, 1f)] private float fadeOutTime = 0.2f;
        
        [Header("References")]
        [SerializeField] private TMP_Text label;
        [SerializeField] private CanvasGroup canvas;
        
        private Coroutine _coroutine;

        public void PulseText(string text)
        {
            PulseTexts(new List<string> { text });
        }
        
        public void PulseTexts(List<string> texts)
        {
            if (_coroutine != null)
                StopCoroutine(_coroutine);
            _coroutine = StartCoroutine(PulseTextsCoroutine(texts));
        }

        private IEnumerator PulseTextsCoroutine(List<string> texts)
        {
            float timeBeforeFadeOut = animationTime - fadeOutTime;
            
            foreach (var text in texts)
            {
                //Set up and configure bas variables then start scaling
                label.transform.localScale = Vector3.one * baseScale;
                label.text = text;
                canvas.alpha = 1;
                label.transform.DOScale(grownScale, animationTime);
                
                yield return new WaitForSeconds(timeBeforeFadeOut);
                
                canvas.DOFade(0, fadeOutTime);
                
                yield return new WaitForSeconds(fadeOutTime);
            }
        }
    }
}