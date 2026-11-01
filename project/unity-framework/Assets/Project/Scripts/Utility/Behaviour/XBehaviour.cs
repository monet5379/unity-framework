using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace Monet5379
{
    public class XBehaviour : MonoBehaviour
    {
        private bool _isDestroyed;

        protected bool IsDestroyed => _isDestroyed;

        public virtual bool ActiveInHierarchy
        {
            get
            {
                if (!this)
                {
                    return false;
                }

                return gameObject.activeInHierarchy;
            }
        }

        public virtual void AutoGetComponents()
        {
        }

#if UNITY_EDITOR
        public void SetGameObjectName(string name)
        {
            if (this)
            {
                gameObject.name = name;
            }
        }
#endif

        private void OnDisable()
        {
            OnDisabled();
            StopAllCoroutines();
        }

        protected virtual void OnDisabled()
        {
        }

        private void OnDestroy()
        {
            _isDestroyed = true;
        }

        public Coroutine StartXCoroutine(IEnumerator routine)
        {
            if (ActiveInHierarchy)
            {
                return StartCoroutine(routine);
            }

            return null;
        }

        public void StopXCoroutine(ref Coroutine coroutine)
        {
            if (coroutine != null)
            {
                StopCoroutine(coroutine);
            }

            coroutine = null;
        }
    }
}
