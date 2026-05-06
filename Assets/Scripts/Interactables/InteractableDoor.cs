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
        private float _moveToDistance = 2f;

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
            var dot = Vector3.Dot(transform.position, _waitingPlayer.transform.position);
            Vector3 targetPosition;

            if(dot > 0)
            {//player in front of door
                targetPosition = transform.position + ((-transform.forward) * _moveToDistance);
            }
            else
            {//player behind door
                targetPosition = transform.position + (transform.forward * _moveToDistance);
            }
            _waitingPlayer.MoveTo(targetPosition);
            _waitingPlayer = null;

        }

        public void HasDeactivated()
        {
            //do any door is closed cleanup and vfx
        }
    }
}