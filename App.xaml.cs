using System.Configuration;
using System.Data;
using System.Windows;
using System.Windows;
using BureauOfCare.Views;

namespace BureauOfCare
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            this.DispatcherUnhandledException += (s, args) =>
            {
                MessageBox.Show(args.Exception.Message, "Ошибка интерфейса", MessageBoxButton.OK, MessageBoxImage.Error);
                args.Handled = true;
            };

            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
        }
    }
}
