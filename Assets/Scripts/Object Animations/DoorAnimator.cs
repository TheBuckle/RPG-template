using UnityEngine;

namespace RPG_Template.ObjectAnimation
{
    [RequireComponent(typeof(Animator))]

    public class DoorAnimator : MonoBehaviour, IObjectAnimControl
    {
        private Animator _animator;
        private Interactable.IInteractionAnimation _interactionObject;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _interactionObject = GetComponent<Interactable.IInteractionAnimation>();
        }
        public void Activate()
        {
            SetDoorToOpen();
            _animator.SetTrigger("Interact");
        }

        public void Deactivate()
        {
            SetDoorToClosed();
            _animator.SetTrigger("Interact");
        }

        private void SetDoorToClosed()
        {
            _interactionObject.SetStateInactive();
        }
        private void SetDoorToOpen()
        {
            _interactionObject.SetStateActive();
        }

        public void HasActivated()
        {//animation event
            _interactionObject.HasActivated();
        }

        public void HasDeactivated()
        {//animation event
            _interactionObject.HasDeactivated();
        }
    }
}