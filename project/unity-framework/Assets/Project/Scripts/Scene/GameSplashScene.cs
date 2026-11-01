using System.Collections;
using UnityEngine;

namespace Monet5379
{
    public sealed class GameSplashScene : MonoBehaviour, IGameSceneEntry
    {
        [SerializeField] private float _transitionDelaySeconds = 1f;

        private Coroutine _transitionCoroutine;

        public void OnEnter()
        {
            if (_transitionCoroutine != null)
            {
                StopCoroutine(_transitionCoroutine);
            }

            _transitionCoroutine = StartCoroutine(CoTransitionAfterDelay());
        }

        private void OnDestroy()
        {
            if (_transitionCoroutine != null)
            {
                StopCoroutine(_transitionCoroutine);
                _transitionCoroutine = null;
            }
        }

        private IEnumerator CoTransitionAfterDelay()
        {
            float delay = Mathf.Max(0f, _transitionDelaySeconds);
            if (delay > 0f)
            {
                yield return new WaitForSeconds(delay);
            }

            _transitionCoroutine = null;
            GameApp.GoTo(GameSceneNames.Title);
        }
    }
}
