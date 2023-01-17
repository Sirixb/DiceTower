using UnityEngine;

namespace Timba.UI {
    public interface ISelectable {
        string DisplayName { get; }
        Sprite Icon { get; }
        AudioClip Sound { get; }
    }

    public interface IMechanicSelectable : ISelectable{
        string VehicleJson { get; }
    }
}