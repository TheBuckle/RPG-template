using UnityEngine;

namespace RPG_Template.Interactable
{
    public interface IInteractionAnimation
    {
        void SetStateActive();
        void SetStateInactive();
        void HasActivated();
        void HasDeactivated();
    }
}