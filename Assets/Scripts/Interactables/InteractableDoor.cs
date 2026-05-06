using UnityEngine;
using UnityEngine.AI;

namespace RPG_Template.Interactable
{
    [RequireComponent(typeof(NavMeshObstacle))]
    [RequireComponent(typeof(ObjectAnimation.DoorAnimator))]
    public class InteractableDoor : InteractableObject, IInteractionAnimation
    {

        private NavMeshObstacle _obstacle;
        private ObjectAnimation.IObjectAnimControl _doorAnim;
        private bool isDoorOpen;
        private PlayerController _waitingPlayer;

        private void Awake()
        {
            _obstacle = GetComponent<NavMeshObstacle>();
            _doorAnim = GetComponent<ObjectAnimation.IObjectAnimControl>();
        }
        public void SetStateActive() //door is open
        {
            SetObstacleState(false);
            isDoorOpen = true;
        }
        public void SetStateInactive() //door is closed
        {
            SetObstacleState(true);
            isDoorOpen = false;
        }
        public override void Interact(PlayerController playerController)
        {
            //open door
            if (isDoorOpen)
            {
                CloseDoor();
            }
            else
            {
                OpenDoor();
                _waitingPlayer = playerController;
            }
            //move player trough door
        }
        private void SetObstacleState(bool state) => _obstacle.enabled = state;

        private void OpenDoor()
        {
            _doorAnim.Activate();            
        }
        private void CloseDoor()
        {
            _doorAnim.Deactivate();
        }

        public void HasActivated()
        {
            //tell player to move
            //determine player side
            //determine target position
            //move player
            _waitingPlayer = null;

        }

        public void HasDeactivated()
        {
            //do any door is closed cleanup and vfx
        }
    }
}