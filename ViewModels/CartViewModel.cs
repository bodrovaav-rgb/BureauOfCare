using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using BureauOfCare.Models;

namespace BureauOfCare.ViewModels
{
    public class CartViewModel : ViewModelBase
    {
        public static CartViewModel Instance { get; } = new CartViewModel();

        public ObservableCollection<CartItem> Items { get; set; }

        public decimal GrandTotal => Items.Sum(i => i.TotalPrice);

        public ICommand RemoveItemCommand { get; }
        public ICommand ClearCartCommand { get; }

        private CartViewModel()
        {
            Items = new ObservableCollection<CartItem>();

            Items.CollectionChanged += (s, e) => OnPropertyChanged(nameof(GrandTotal));

            RemoveItemCommand = new RelayCommand(ExecuteRemoveItem);
            ClearCartCommand = new RelayCommand(ExecuteClearCart);
        }

        public void AddToCart(Product product)
        {
            var existingItem = Items.FirstOrDefault(i => i.Product.Id == product.Id);

            if (existingItem != null)
            {
                existingItem.Quantity++; 
            }
            else
            {
                Items.Add(new CartItem { Product = product, Quantity = 1 });
            }

            OnPropertyChanged(nameof(GrandTotal)); 
        }

        private void ExecuteRemoveItem(object parameter)
        {
            var item = parameter as CartItem;
            if (item != null)
            {
                Items.Remove(item);
            }
        }

        private void ExecuteClearCart(object parameter)
        {
            Items.Clear();
        }
    }
}
