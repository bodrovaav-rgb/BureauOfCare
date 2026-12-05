using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Controls;
using BureauOfCare.ViewModels;

namespace BureauOfCare.Views
{
    public partial class CartView : UserControl
    {
        public CartView()
        {
            InitializeComponent();
            DataContext = CartViewModel.Instance; // Привязываем глобальную корзину
        }
    }
}
