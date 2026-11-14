using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace WSMGameStudio.Utilities.InputSystem
{
    public class InputActionVisualFeedback : MonoBehaviour
    {
        [SerializeField] private InputActionReference _inputAction;
        [SerializeField] private TextMeshPro _txtBindings;

        private MeshRenderer _meshRenderer;
        private Color _startedColor = Color.yellow;
        private Color _performedColor = Color.green;
        private Color _canceledColor = Color.red;

        private void OnEnable()
        {
            if (!_inputAction) return;

            _inputAction.action.Enable();
            _inputAction.action.started += Action_started;
            _inputAction.action.performed += Action_performed;
            _inputAction.action.canceled += Action_canceled;

            _meshRenderer = GetComponent<MeshRenderer>();
            if (!_meshRenderer) return;
            _meshRenderer.material.color = _canceledColor;

            if (!_txtBindings) return;
            _txtBindings.text = string.Format("{0}\n\n{1}", _inputAction.action.name, _inputAction.action.GetBindingDisplayString());
        }

        private void OnDisable()
        {
            if (!_inputAction) return;

            _inputAction.action.Disable();
            _inputAction.action.started -= Action_started;
            _inputAction.action.performed -= Action_performed;
            _inputAction.action.canceled -= Action_canceled;
        }

        private void Action_started(InputAction.CallbackContext obj)
        {
            if (!_meshRenderer) return;

            _meshRenderer.material.color = _startedColor;
        }

        private void Action_performed(InputAction.CallbackContext obj)
        {
            if (!_meshRenderer) return;

            _meshRenderer.material.color = _performedColor;
        }

        private void Action_canceled(InputAction.CallbackContext obj)
        {
            if (!_meshRenderer) return;

            _meshRenderer.material.color = _canceledColor;
        }
    }
}
