namespace Timba.UI {
    public interface ISelectableSource {
        ISelectable Selected { get; }
        ISelectable[] GetSelectables();
        void Select(int characterIndex);
    }

    public interface IMechanicSelectableSource : ISelectableSource{
        IMechanicSelectable MechanicSelected { get; }
    }
}