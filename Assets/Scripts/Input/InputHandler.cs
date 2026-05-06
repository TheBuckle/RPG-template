using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace RPG_Template
{
    public class InputHandler : MonoBehaviour
    {
        [SerializeField] private Camera _mainCamera;
        [SerializeField] private PlayerController _playerController;
        [SerializeField] private LayerMask _clickableLayers;

        public InputActionAsset _inputActions;

        private InputActionMap _inputActionMap;
        private InputAction _leftClickAction;
        private InputAction _rightClickAction;
        private InputAction _pointerAction;

        private IInteractable _currentHoverInteractable;
        private Vector2 _lastMousePosition;
        private Vector2 _currentMousePosition;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Awake()
        {
            AssignActions();
        }

        private void AssignActions()
        {
            _inputActionMap = _inputActions.FindActionMap("PlayerControls");

            _leftClickAction = _inputActionMap.FindAction("LeftClick");
            _rightClickAction = _inputActionMap.FindAction("RightClick");
            _pointerAction = _inputActionMap.FindAction("Pointer");

            _leftClickAction.performed += LeftClick;
            _rightClickAction.performed += RightClick;
        }

        private void OnEnable()
        {
            _inputActionMap.Enable();
        }
        private void OnDisable()
        {
            _inputActionMap.Disable();
        }
        // Update is called once per frame
        void Update()
        {
            _currentMousePosition = _pointerAction.ReadValue<Vector2>();
            if ((_currentMousePosition - _lastMousePosition).sqrMagnitude < 0.001f) return;
            _lastMousePosition = _currentMousePosition;

            CastForHoverOverInteractable();
        }

        private void OnDestroy()
        {
            _leftClickAction.performed -= LeftClick;
            _rightClickAction.performed -= RightClick;
        }
        private void CastForHoverOverInteractable()
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                ClearHover();
                return;
            }

            Ray ray = _mainCamera.ScreenPointToRay(_currentMousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 1000f, _clickableLayers))
            {
                if (hit.collider.transform.root.TryGetComponent(out IInteractable hitInteractable))
                {
                    if (hitInteractable == _currentHoverInteractable) return;
                    ClearHover();
                    SetHover(hitInteractable);
                }
                else
                {
                    ClearHover();
                }
            }
            else
            {
                ClearHover();
            }
        }

        private void SetHover(IInteractable hitInteractable)
        {
            _currentHoverInteractable = hitInteractable;
            _currentHoverInteractable.OnHover();
        }

        private void ClearHover()
        {
            if (_currentHoverInteractable != null) _currentHoverInteractable.EndHover();
            _currentHoverInteractable = null;
        }
        private Vector2 GetMousePosition() => _currentMousePosition;
        private void LeftClick(InputAction.CallbackContext ctx)
        {
            if (CastForInteractable(GetMousePosition(), out var interactable, out RaycastHit hit))
            {
                interactable?.OnLeftClick(_playerController, hit);
            }
        }
        private void RightClick(InputAction.CallbackContext ctx)
        {
            if (CastForInteractable(GetMousePosition(), out var interactable, out RaycastHit hit))
            {
                interactable?.OnRightClick(_playerController, hit);
            }
        }
        private bool CastForInteractable(Vector2 mousePosition, out IInteractable interactable, out RaycastHit rayHit)
        {
            interactable = null;
            rayHit = default;
            Ray ray = _mainCamera.ScreenPointToRay(mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit, 1000f, _clickableLayers))
            {
                rayHit = hit;
                if (hit.collider.transform.root.TryGetComponent(out IInteractable hitInteractable))
                {
                    interactable = hitInteractable;
                }
            }
            return interactable != null;
        }
    }
}