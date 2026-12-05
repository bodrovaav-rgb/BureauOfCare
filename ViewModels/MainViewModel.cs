using System.Windows.Input;
using BureauOfCare.Models;
using BureauOfCare.Views;

namespace BureauOfCare.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private User _currentUser;
        public User CurrentUser
        {
            get => _currentUser;
            set
            {
                _currentUser = value;
                OnPropertyChanged();
            }
        }

        public bool IsAdmin => CurrentUser?.Role?.Name == "Admin";

        private object _currentView;
        public object CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged();
            }
        }

        // Состояние меню
        private bool _isMenuCollapsed;
        public bool IsMenuCollapsed
        {
            get => _isMenuCollapsed;
            set
            {
                _isMenuCollapsed = value;
                OnPropertyChanged();
            }
        }

        // Команды
        public ICommand NavigateCommand { get; }
        public ICommand ToggleMenuCommand { get; }
        public ICommand OpenAuthCommand { get; }

        public MainViewModel(User user = null)
        {
            CurrentUser = user;

            NavigateCommand = new RelayCommand(ExecuteNavigate);
            ToggleMenuCommand = new RelayCommand(ExecuteToggleMenu);
            OpenAuthCommand = new RelayCommand(ExecuteOpenAuth);

            CurrentView = new HomeView(CurrentUser);
        }

        private void ExecuteNavigate(object parameter)
        {
            string page = parameter as string;

            switch (page)
            {
                case "Home":
                    CurrentView = new HomeView(CurrentUser);
                    break;
                case "About":
                    CurrentView = new AboutView();
                    break;
                case "Delivery":
                    CurrentView = new DeliveryView();
                    break;
                case "Addresses":
                    CurrentView = new AddressesView();
                    break;
                case "Contacts":
                    CurrentView = new ContactsView();
                    break;
                case "Cart":
                    CurrentView = new CartView();
                    break;
            }
        }

        private void ExecuteToggleMenu(object parameter)
        {
            IsMenuCollapsed = !IsMenuCollapsed;
        }

        private void ExecuteOpenAuth(object parameter)
        {
            var authWindow = new AuthWindow();

            if (authWindow.ShowDialog() == true)
            {
                CurrentUser = authWindow.AuthorizedUser;

                OnPropertyChanged(nameof(CurrentUser));

                CurrentView = new HomeView(CurrentUser);
            }
        }
    }
}