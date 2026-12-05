using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows;
using BureauOfCare.Models;
using BureauOfCare.ViewModels;

namespace BureauOfCare.Views
{
    public partial class MainWindow : Window
    {
        public User AuthUser { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            DataContext = new BureauOfCare.ViewModels.MainViewModel();
        }

        public void Initialize(User user)
        {
            AuthUser = user;

            var vm = new MainViewModel(AuthUser);
            DataContext = vm;
        }
    }
}