using apprentissage.ViewModels;
using apprentissage.Views;
using System.Windows;

namespace apprentissage
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var loginVM = new LoginViewModel();

            loginVM.LoginReussi += () =>
            {
                var mainWindow = new MainWindow();
                mainWindow.DataContext = new MainViewModel();
                mainWindow.Show();
                Current.Windows[0].Close();
            };

            var loginWindow = new LoginWindow();
            loginWindow.DataContext = loginVM;
            loginWindow.Show();
        }
    }
}