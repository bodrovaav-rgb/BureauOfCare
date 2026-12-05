using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BureauOfCare.Data;
using BureauOfCare.Models;
using Microsoft.EntityFrameworkCore;

namespace BureauOfCare.ViewModels
{
    public class AuthViewModel : ViewModelBase
    {
        private string _login;
        public string Login
        {
            get => _login;
            set { _login = value; OnPropertyChanged(); }
        }

        private string _password;
        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); }
        }

        private User _currentUser;
        public User CurrentUser
        {
            get => _currentUser;
            set { _currentUser = value; OnPropertyChanged(); }
        }

        public ICommand LoginCommand { get; }
        public ICommand RegisterCommand { get; }

        public AuthViewModel()
        {
            LoginCommand = new RelayCommand(ExecuteLogin);
            RegisterCommand = new RelayCommand(ExecuteRegister);
        }

        private void ExecuteLogin(object parameter)
        {
            if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show("Пожалуйста, введите логин и пароль.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var db = new AppDbContext())
            {
                var user = db.Users.Include(u => u.Role)
                                   .FirstOrDefault(u => u.Login == Login && u.Password == Password);

                if (user != null)
                {
                    MessageBox.Show($"Добро пожаловать, {user.Name}!\nВаша роль: {user.Role.Name}", "Успешный вход", MessageBoxButton.OK, MessageBoxImage.Information);
                    
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ExecuteRegister(object parameter)
        {
            MessageBox.Show("Окно регистрации находится в разработке.", "Информация");
        }
    }
}
