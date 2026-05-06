using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace RPG_Template.Interactable
{
    public class InteractableObject : MonoBehaviour, IInteractable
    {
        [SerializeField] private List<Transform> _interactionPointList = new List<Transform>();
        [SerializeField] private float _nearsideCheckRadius = 5f;
        [SerializeField] private float _interactionOffsetDistance = 1f;

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (_interactionPointList.Count == 0)
                Debug.LogWarning($"{name} has no interaction points in its list.", this);
        }
#endif

        public virtual void EndHover()
        {            
        }

        public virtual void Interact(PlayerController playerController)
        {            
        }

        public virtual void OnHover()
        {            
        }

        public virtual void OnLeftClick(PlayerController playerController, RaycastHit hit)
        {
        }

        public virtual void OnRightClick(PlayerController playerController, RaycastHit hit)
        {
            //move to and interact
            if (NavMesh.SamplePosition(GetTargetPosition(playerController), out NavMeshHit positionOnNavMesh, _nearsideCheckRadius, NavMesh.AllAreas))
            {
                playerController.ClearAnyExistingAction();

                if (!playerController.TryImmediateInteraction(this, positionOnNavMesh.position))
                {
                    playerController.MoveAndInteract(positionOnNavMesh.position, this);
                }
            }
        }
        private Vector3 GetTargetPosition(PlayerController playerController)
        {   if (_interactionPointList.Count == 1) return _interactionPointList[0].position;

            if (_interactionPointList.Count == 0)
            {
                return GetNearSideOffsetPosition(playerController.transform.position);
            }
            else
            {
                return GetNearestInteractablePositionTo(playerController.transform.position);
            }
        }

        private Vector3 GetNearSideOffsetPosition(Vector3 position)
        {
            Vector3 dirFromInteractableToPosition = (position - transform.position).normalized;
            Vector3 positionOnTargetSide = transform.position + (dirFromInteractableToPosition * _interactionOffsetDistance);
            return positionOnTargetSide;
        }
        private Vector3 GetNearestInteractablePositionTo(Vector3 startingPosition)
        {
            Vector3 moveToPosition = transform.position; //failsafe
            float currentDistance = 1000000f;

            foreach(var pointForInteracting in _interactionPointList)
            {
                var thisdist = (pointForInteracting.position - startingPosition).sqrMagnitude;
                if(thisdist < currentDistance)
                {
                    currentDistance = thisdist;
                    moveToPosition = pointForInteracting.position;
                }
            }
            return moveToPosition;
        }
    }
}