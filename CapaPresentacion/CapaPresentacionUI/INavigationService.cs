using System.Windows.Forms;
using CapaEntidad;

namespace CapaPresentacionUI
{
    public interface INavigationService
    {
        void RegisterMainMenu(Panel menuPanel, User loggedUser);
        void NavigateTo<TForm>() where TForm : Form;
        void NavigateTo<TForm>(Action<TForm> setup) where TForm : Form;
    }
}
