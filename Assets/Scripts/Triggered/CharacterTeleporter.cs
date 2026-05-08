using UnityEngine;

namespace RPG_Template.Triggerable
{
    [RequireComponent(typeof(Collider))]
    public class CharacterTeleprter : MonoBehaviour, ITriggerable
    {
        [SerializeField] private Transform _targetTransform;
        public void ActivateTrigger(PlayerController playerController)
        {
            if (_targetTransform == null) return;
            playerController.TeleportTo(_targetTransform);
        }

    }
}