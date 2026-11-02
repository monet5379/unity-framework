using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.Events;

namespace Monet5379
{
    [RequireComponent(typeof(CanvasGroup))]
    public class UICanvasGroupFader : MonoBehaviour
    {
        public CanvasGroup CanvasGroup;

        public float FadeInDuration;
        public float FadeOutDuration;

        public float FadeInDelayTime;
        public float FadeOutDelayTime;

        TweenerCore<float, float, FloatOptions> _tweener;
        UnityAction _onCompleteCallback;
        Coroutine _delayCoroutine;

        void Awake()
        {
            if (CanvasGroup == null)
            {
                CanvasGroup = GetComponent<CanvasGroup>();
            }
        }

        void OnDisable()
        {
            if (_delayCoroutine != null)
            {
                StopCoroutine(_delayCoroutine);
                _delayCoroutine = null;
            }

            if (_tweener != null)
            {
                _tweener.Kill();
                _tweener = null;
            }
        }

        public void Show()
        {
            CanvasGroup.interactable = true;
            SetAlpha(1);
        }

        public void Hide()
        {
            CanvasGroup.interactable = false;
            SetAlpha(0);
        }

        public void SetAlpha(float alpha)
        {
            CanvasGroup.alpha = alpha;
        }

        public void SetCompleteCallback(UnityAction callback)
        {
            _onCompleteCallback = callback;
        }

        public void KillFade()
        {
            _tweener?.Kill();
        }

        public void KillFadeWithComplete()
        {
            _tweener?.Kill(true);
        }

        public void FadeIn()
        {
            StartFade(0f, 1f, FadeInDuration, FadeInDelayTime);
        }

        public void FadeOut()
        {
            StartFade(1f, 0f, FadeOutDuration, FadeOutDelayTime);
        }

        public void FadeInOut()
        {
            FadeIn(() =>
            {
                FadeOut(OnFadeComplete);
            });
        }

        public void FadeIn(TweenCallback onFadeComplete)
        {
            StartFade(0f, 1f, FadeInDuration, FadeInDelayTime, onFadeComplete);
        }

        public void FadeIn(TweenCallback onFadeDelay, TweenCallback onFadeComplete)
        {
            StartFade(0f, 1f, FadeInDuration, FadeInDelayTime, onFadeDelay, onFadeComplete);
        }

        public void FadeOut(TweenCallback onFadeComplete)
        {
            StartFade(1f, 0f, FadeOutDuration, FadeOutDelayTime, onFadeComplete);
        }

        void StartFade(float startAlpha, float targetAlpha, float duration, float delay, TweenCallback onDelay, TweenCallback onComplete)
        {
            if (CanvasGroup == null)
            {
                return;
            }

            CanvasGroup.alpha = startAlpha;

            _tweener?.Kill();
            _tweener = CreateAlphaTween(targetAlpha, duration);
            _tweener.SetUpdate(true);

            if (!Mathf.Approximately(0f, delay))
            {
                _tweener.SetDelay(delay);
                if (onDelay != null)
                {
                    _delayCoroutine = StartCoroutine(CoInvokeAfterRealtime(delay, onDelay));
                }
            }

            if (onComplete != null)
            {
                _tweener.OnComplete(onComplete);
            }
            else
            {
                _tweener.OnComplete(OnFadeComplete);
            }
        }

        void StartFade(float startAlpha, float targetAlpha, float duration, float delay, TweenCallback onComplete = null)
        {
            if (CanvasGroup == null)
            {
                return;
            }

            CanvasGroup.alpha = startAlpha;

            _tweener?.Kill();
            _tweener = CreateAlphaTween(targetAlpha, duration);
            _tweener.SetUpdate(true);

            if (!Mathf.Approximately(0f, delay))
            {
                _tweener.SetDelay(delay);
            }

            if (onComplete != null)
            {
                _tweener.OnComplete(onComplete);
            }
            else
            {
                _tweener.OnComplete(OnFadeComplete);
            }
        }

        TweenerCore<float, float, FloatOptions> CreateAlphaTween(float targetAlpha, float duration)
        {
            TweenerCore<float, float, FloatOptions> t = DOTween.To(
                () => CanvasGroup.alpha,
                x => CanvasGroup.alpha = x,
                targetAlpha,
                duration);
            t.SetTarget(CanvasGroup);
            return t;
        }

        static System.Collections.IEnumerator CoInvokeAfterRealtime(float delay, TweenCallback callback)
        {
            yield return new WaitForSecondsRealtime(delay);
            callback?.Invoke();
        }

        void OnFadeComplete()
        {
            _tweener = null;
            _onCompleteCallback?.Invoke();
        }
    }
}
