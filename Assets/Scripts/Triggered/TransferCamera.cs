using Unity.Cinemachine;
using UnityEngine;

namespace RPG_Template.Triggerable
{
    [RequireComponent(typeof(Collider))]
    public class TransferCamera : MonoBehaviour, ITriggerable
    {
        [SerializeField] private CinemachineCamera _assignedTargetCamera;
        public void ActivateTrigger(PlayerController playerController)
        {
            if (_assignedTargetCamera == null) return;
            DisableActiveCamera();
            _assignedTargetCamera.Priority = 10;
        }

        private void DisableActiveCamera()
        {
            var brain = Camera.main.gameObject.GetComponent<CinemachineBrain>();
            if (brain != null)
            {
                var cam = brain.ActiveVirtualCamera as CinemachineCamera;
                cam.Priority = 0;
            }
        }
    }
}