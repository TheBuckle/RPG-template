using UnityEngine;

namespace RPG_Template.Interactable
{
    public class InteractableGround : MonoBehaviour, IInteractable
    {
        public void EndHover()
        {
            //we don't care about hovering over the ground
        }

        public void Interact(PlayerController playerController)
        {
            //we don't interact with the ground
        }

        public void OnHover()
        {
            //hovering over the ground
        }

        public void OnLeftClick(PlayerController playerController, RaycastHit hit)
        {

        }

        public void OnRightClick(PlayerController playerController, RaycastHit hit)
        {
            playerController.MoveTo(hit.point);
        }
    }
}