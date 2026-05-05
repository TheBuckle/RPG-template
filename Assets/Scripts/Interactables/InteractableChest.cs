using UnityEngine;
using UnityEngine.AI;

public class InteractableChest : MonoBehaviour, IInteractable
{
    [SerializeField] private float _interactionOffsetDistance = 1f;
    [SerializeField] private float _nearsideCheckRadius = 5f;
    public void EndHover()
    {
        Debug.Log("You are not hovering over the chest");//temporary for testing
    }

    public void Interact(PlayerController playerController)
    {
        Debug.Log("The chest has opened.");//temporary for testing
    }

    public void OnHover()
    {
        //Hovering mouse over Chest. Display Ui info
        Debug.Log("You are hovering over the chest"); //temporary for testing
    }

    public void OnLeftClick(PlayerController playerController, RaycastHit hit)
    {
        //select and set ui info for looking        
    }

    public void OnRightClick(PlayerController playerController, RaycastHit hit)
    {
        Vector3 dirFromChestToPlayer = (playerController.transform.position - transform.position).normalized;
        Vector3 positionOnPlayerSide = transform.position + (dirFromChestToPlayer * _interactionOffsetDistance);

        //move to and interact
        if (NavMesh.SamplePosition(positionOnPlayerSide, out NavMeshHit nearSideInteractionPosition, _nearsideCheckRadius, NavMesh.AllAreas))
        {
            if(!playerController.TryImmediateInteraction(this, nearSideInteractionPosition.position))
            {
                playerController.MoveAndInteract(nearSideInteractionPosition.position, this);
            }   
        }
    }
}
