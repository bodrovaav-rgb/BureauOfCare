using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using BureauOfCare.Data;
using BureauOfCare.Models;

namespace BureauOfCare.ViewModels
{
    public class HomeViewModel : ViewModelBase
    {
        public ObservableCollection<Category> Categories { get; set; }
        public ObservableCollection<Brand> Brands { get; set; }
        public ObservableCollection<Product> Products { get; set; }

        public ICommand FilterByCategoryCommand { get; }
        public ICommand FilterByBrandCommand { get; }
        public ICommand AddToCartCommand { get; }
        public User CurrentUser { get; set; }
        public bool IsAdmin => CurrentUser?.Role?.Name == "Admin";
        public ICommand AddProductCommand { get; }
        public ICommand EditProductCommand { get; }
        public ICommand DeleteProductCommand { get; }


        public HomeViewModel(User user)
        {
            CurrentUser = user;

            Categories = new ObservableCollection<Category>
            {
                new Category { Id = 1, Name = "Кошки" },
                new Category { Id = 2, Name = "Собаки" },
                new Category { Id = 3, Name = "Птицы" },
                new Category { Id = 4, Name = "Рыбы" },
                new Category { Id = 5, Name = "Грызуны" }
            };

            Brands = new ObservableCollection<Brand>
            {
                new Brand { Id = 1, Name = "Royal Canin" },
                new Brand { Id = 2, Name = "Purina" },
                new Brand { Id = 3, Name = "Whiskas" },
                new Brand { Id = 4, Name = "Monge" }
            };

            Products = new ObservableCollection<Product>();
            LoadProducts();

            FilterByCategoryCommand = new RelayCommand(ExecuteFilterByCategory);
            FilterByBrandCommand = new RelayCommand(ExecuteFilterByBrand);
            AddToCartCommand = new RelayCommand(ExecuteAddToCart);

            AddProductCommand = new RelayCommand(ExecuteAddProduct);
            EditProductCommand = new RelayCommand(ExecuteEditProduct);
            DeleteProductCommand = new RelayCommand(ExecuteDeleteProduct);
        }

        private void ExecuteAddProduct(object parameter)
        {
            var editWindow = new Views.ProductEditWindow();
            if (editWindow.ShowDialog() == true)
            {
                LoadProducts();
            }
        }

        private void ExecuteEditProduct(object parameter)
        {
            var product = parameter as Product;
            if (product != null)
            {
                var editWindow = new Views.ProductEditWindow(product);
                if (editWindow.ShowDialog() == true)
                {
                    LoadProducts(); 
                }
            }
        }

        private void ExecuteDeleteProduct(object parameter)
        {
            var product = parameter as Product;
            if (product != null && System.Windows.MessageBox.Show($"Удалить товар '{product.Name}'?", "Подтверждение", System.Windows.MessageBoxButton.YesNo) == System.Windows.MessageBoxResult.Yes)
            {
                using (var db = new AppDbContext())
                {
                    db.Products.Remove(product);
                    db.SaveChanges();
                }
                LoadProducts();
            }
        }

        private void LoadProducts()
        {
            Products.Clear();

            using (var db = new AppDbContext())
            {
                var list = db.Products.ToList();
                foreach (var item in list)
                {
                    Products.Add(item);
                }
            }
        }

        private void ExecuteFilterByCategory(object parameter)
        {
            var category = parameter as Category;
            if (category != null)
            {
                System.Windows.MessageBox.Show($"Выбрана категория: {category.Name})");
            }
        }

        private void ExecuteFilterByBrand(object parameter)
        {
            var brand = parameter as Brand;
            if (brand != null)
            {
                System.Windows.MessageBox.Show($"Выбран бренд: {brand.Name}");
            }
        }

        private void ExecuteAddToCart(object parameter)
        {
            var product = parameter as Product;
            if (product != null)
            {
                CartViewModel.Instance.AddToCart(product);
            }
        }
    }
}