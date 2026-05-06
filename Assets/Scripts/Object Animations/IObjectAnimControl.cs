using UnityEngine;

namespace RPG_Template.ObjectAnimation
{
    public interface IObjectAnimControl
    {
        void Activate();
        void Deactivate();
        void HasActivated();
        void HasDeactivated();
    }
}