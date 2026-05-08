using System;
using UnityEngine;
using UnityEngine.AI;

namespace RPG_Template
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class PlayerController : MonoBehaviour
    {
        private NavMeshAgent _agent;
        private IInteractable _interactableTarget;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
        }
        private void Start()
        {
            SnapToNavmesh();
        }

        // Update is called once per frame
        void Update()
        {
            if (_interactableTarget != null && !_agent.pathPending
                && _agent.remainingDistance <= _agent.stoppingDistance
                && _agent.velocity.sqrMagnitude < 0.01f)
            {
                _interactableTarget.Interact(this);
                _interactableTarget = null;
            }
        }
        private void OnTriggerEnter(Collider other)
        {
            Debug.Log("Hit collider");
            var triggers = other.transform.root.GetComponents<ITriggerable>();
            if (triggers != null && triggers.Length > 0)
            {
                foreach (var trigger in triggers) 
                {
                    trigger.ActivateTrigger(this);
                }
            }
        }
        public bool CanInteractAtPosition(Vector3 position)
        {
            var distanceToInteractionPoint = (transform.position - position).sqrMagnitude;
            return distanceToInteractionPoint <= (_agent.stoppingDistance * _agent.stoppingDistance);
        }
        public bool TryImmediateInteraction(IInteractable interactable, Vector3 interactionPosition)
        {
            if (CanInteractAtPosition(interactionPosition))
            {
                interactable.Interact(this);
                return true;
            }
            return false;
        }
        public void MoveTo(Vector3 position)
        {
            _agent.SetDestination(position);
        }
        public void MoveAndInteract(Vector3 position, IInteractable interactableTarget)
        {
            if (_interactableTarget == interactableTarget && PositionIsNearDestination(position, _agent.radius)) return;            
            _interactableTarget = interactableTarget;
            _agent.SetDestination(position);
        }

        private bool PositionIsNearDestination(Vector3 position, float minDistance)
        {
            float distance = (position - _agent.destination).sqrMagnitude;
            return distance < minDistance * minDistance;
        }

        private void ClearCurrentInteractableTarget()
        {
            _interactableTarget = null;
        }

        public void ClearAnyExistingAction()
        {
            if (_interactableTarget != null) ClearCurrentInteractableTarget();
            _agent.ResetPath();
        }
        private void SnapToNavmesh()
        {
            if (NavMesh.SamplePosition(transform.position, out NavMeshHit meshHit, 1f, NavMesh.AllAreas))
            {
                _agent.Move(meshHit.position);
            }
        }

        public void TeleportTo(Transform teleportTarget)
        {
            _agent.ResetPath();
            _agent.Warp(teleportTarget.position);
            transform.rotation = teleportTarget.rotation;
        }
    }
}