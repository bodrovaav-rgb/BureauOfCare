using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using System.Windows;
using BureauOfCare.Data;
using Microsoft.EntityFrameworkCore;
using BureauOfCare.Models;

namespace BureauOfCare.Views
{
    public partial class AuthWindow : Window
    {
        public User AuthorizedUser { get; private set; }

        public AuthWindow()
        {
            InitializeComponent();
            // DataContext пока можно не ставить, мы работаем напрямую
            CreateAdminIfNotExists();
        }

        private void CreateAdminIfNotExists()
        {
            using (var db = new AppDbContext())
            {
                // 1. Проверяем, есть ли вообще роли в базе
                if (!db.Roles.Any())
                {
                    var adminRole = new BureauOfCare.Models.Role { Name = "Admin" };
                    var userRole = new BureauOfCare.Models.Role { Name = "User" };
                    db.Roles.Add(adminRole);
                    db.Roles.Add(userRole);
                    db.SaveChanges();
                }

                // 2. Проверяем, есть ли пользователи
                if (!db.Users.Any())
                {
                    var adminRole = db.Roles.FirstOrDefault(r => r.Name == "Admin");
                    var adminUser = new BureauOfCare.Models.User
                    {
                        Name = "Главный Администратор",
                        Age = 30,
                        Login = "admin",
                        Password = "123",
                        Email = "admin@bureau.ru",
                        Role = adminRole
                    };
                    db.Users.Add(adminUser);
                    db.SaveChanges();

                    MessageBox.Show("Тестовый администратор создан!\nЛогин: admin\nПароль: 123", "База данных", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                // 3. ДОБАВЛЯЕМ ТЕСТОВЫЕ ТОВАРЫ (Этот блок должен быть ВНУТРИ using)
                if (!db.Products.Any())
                {
                    db.Products.AddRange(
                        new BureauOfCare.Models.Product
                        {
                            Name = "Корм для кошек Royal Canin",
                            Description = "Сухой корм премиум-класса для взрослых кошек. Укрепляет иммунитет.",
                            Price = 1250,
                            StockQuantity = 20,
                            ImagePath = "/Source/Images/royal_canin.jpg",
                            CategoryId = 1,
                            BrandId = 1
                        },
                        new BureauOfCare.Models.Product
                        {
                            Name = "Игрушка для собак 'Мячик'",
                            Description = "Прочный резиновый мячик для активных игр с вашей собакой.",
                            Price = 350,
                            StockQuantity = 50,
                            ImagePath = "/Source/Images/ball.jpg",
                            CategoryId = 2,
                            BrandId = 2
                        },
                        new BureauOfCare.Models.Product
                        {
                            Name = "Лакомство для птиц",
                            Description = "Витаминная смесь для попугаев и канареек.",
                            Price = 150,
                            StockQuantity = 100,
                            ImagePath = "/Source/Images/bird_food.jpg",
                            CategoryId = 3,
                            BrandId = 3
                        }
                    );
                    db.SaveChanges();
                }
            } // <--- Вот здесь закрывается using
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text;
            string password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Пожалуйста, введите логин и пароль.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var db = new AppDbContext())
            {
                var user = db.Users.Include("Role")
                                   .FirstOrDefault(u => u.Login == login && u.Password == password);

                if (user != null)
                {
                    // УСПЕШНЫЙ ВХОД
                    AuthorizedUser = user;
                    this.DialogResult = true; // Это закроет окно и сообщит главному, что вход успешен
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Окно регистрации скоро появится!", "Информация");
        }
    }
}