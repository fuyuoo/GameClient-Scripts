using System;
using GameFramework.Base;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GameFramework.Logic
{
    public class InputSystemComponent : MonoSingleton<InputSystemComponent>
    {
        [SerializeField]
        private InputActionAsset m_ActionAsset;

        public bool IsPointerOverUI
        {
            get
            {
                var eventSystem = UnityEngine.EventSystems.EventSystem.current;
                return eventSystem != null && eventSystem.IsPointerOverGameObject();
            }
        }


        public void BindPerformed(string actionNameOrId, Action<InputAction.CallbackContext> bindAction)
        {
            m_ActionAsset.FindAction(actionNameOrId, true).performed += bindAction;
        }

        public void UnbindPerformed(string actionNameOrId, Action<InputAction.CallbackContext> bindAction)
        {
            m_ActionAsset.FindAction(actionNameOrId, true).performed -= bindAction;
        }

        public void BindStarted(string actionNameOrId, Action<InputAction.CallbackContext> bindAction)
        {
            m_ActionAsset.FindAction(actionNameOrId, true).started += bindAction;
        }

        public void UnbindStarted(string actionNameOrId, Action<InputAction.CallbackContext> bindAction)
        {
            m_ActionAsset.FindAction(actionNameOrId, true).started -= bindAction;
        }

        public void BindCanceled(string actionNameOrId, Action<InputAction.CallbackContext> bindAction)
        {
            m_ActionAsset.FindAction(actionNameOrId, true).canceled += bindAction;
        }

        public void UnbindCanceled(string actionNameOrId, Action<InputAction.CallbackContext> bindAction)
        {
            m_ActionAsset.FindAction(actionNameOrId, true).canceled -= bindAction;
        }
    }
}