using UnityEngine;

namespace RPG_Template
{
    public interface IInteractable
    {

        void OnLeftClick(PlayerController playerController, RaycastHit hit);
        void OnRightClick(PlayerController playerController, RaycastHit hit);
        void Interact(PlayerController playerController);
        void OnHover();
        void EndHover();
    }
}