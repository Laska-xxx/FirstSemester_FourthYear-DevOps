namespace Controllers
{
    /// <summary>Контракт экрана для навигации через IScreenService. Раньше назывался IView — переименован, так как разделения на View/Presenter больше нет.</summary>
    public interface IScreen
    {
        void Show();
        void Hide();
    }
}
