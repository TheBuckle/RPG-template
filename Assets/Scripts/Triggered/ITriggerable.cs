using RPG_Template;
using UnityEngine;

namespace RPG_Template
{
    public interface ITriggerable
    {
        void ActivateTrigger(PlayerController playerController);
    }
}