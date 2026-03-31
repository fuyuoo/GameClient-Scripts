using UnityEngine;

namespace GameFramework.Base
{
    public abstract class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>
    {
        private static T s_Inst;
        private bool isDisposing = false;

        /// <summary>
        /// Indicates whether or not there is an existing instance of the singleton.
        /// </summary>
        public static bool HaveInst => s_Inst != null;

        /// <summary>
        /// Stores the instance of the singleton.
        /// </summary>
        public static T Inst
        {
            get
            {
                if (s_Inst == null)
                {
                    s_Inst = FindInst() ?? CreateNewSingleton();
                }

                return s_Inst;
            }
        }

        private static T FindInst()
        {
            return FindObjectOfType<T>();
        }

        /// <summary>
        /// Retrieves the name of the object.
        /// </summary>
        /// <returns>Returns the name of the object.</returns>
        protected virtual string GetGameObjectName() => typeof(T).Name;

        static T CreateNewSingleton()
        {
            var go = new GameObject();

            if (Application.isPlaying)
            {
                DontDestroyOnLoad(go);
                go.hideFlags = HideFlags.DontSave;
            }
            else
            {
                go.hideFlags = HideFlags.HideAndDontSave;
            }

            var instance = go.AddComponent<T>();
            go.name = instance.GetGameObjectName();
            return instance;
        }

        private void Awake()
        {
            if (s_Inst != null && s_Inst != this)
            {
                DestroyImmediate(gameObject);
                return;
            }

            s_Inst = this as T;
            OnInit();
        }

        protected virtual void OnDestroy()
        {
            if (s_Inst == this)
            {
                s_Inst.Dispose(false);
            }
        }

        public void Destroy()
        {
            Dispose();
        }
        
        protected void Dispose(bool needDestroyGameObject = true)
        {
            if (isDisposing)
            {
                return;
            }
            isDisposing = true;
            OnDispose();
            if (needDestroyGameObject && s_Inst.gameObject != null)
            {
                DestroyImmediate(s_Inst.gameObject);
            }

            s_Inst = null;
        }

        protected virtual void OnDispose()
        {
        }

        protected virtual void OnInit()
        {
        }
    }
}
