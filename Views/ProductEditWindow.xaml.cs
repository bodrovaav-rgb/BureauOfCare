using System;
using System.IO;
using System.Windows;
using Microsoft.Win32;
using BureauOfCare.Data;
using BureauOfCare.Models;

namespace BureauOfCare.Views
{
    public partial class ProductEditWindow : Window
    {
        private Product _product;
        private bool _isNew;

        public ProductEditWindow(Product product = null)
        {
            InitializeComponent();

            if (product == null)
            {
                _product = new Product { CategoryId = 1, BrandId = 1 };
                _isNew = true;
                Title = "Добавление товара";
            }
            else
            {
                _product = product;
                _isNew = false;
                Title = "Редактирование товара";

                NameBox.Text = _product.Name;
                DescBox.Text = _product.Description;
                PriceBox.Text = _product.Price.ToString();
                StockBox.Text = _product.StockQuantity.ToString();
                ImageBox.Text = _product.ImagePath;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _product.Name = NameBox.Text;
                _product.Description = DescBox.Text;
                _product.Price = decimal.Parse(PriceBox.Text);
                _product.StockQuantity = int.Parse(StockBox.Text);
                _product.ImagePath = ImageBox.Text;

                using (var db = new AppDbContext())
                {
                    if (_isNew)
                        db.Products.Add(_product); 
                    else
                        db.Products.Update(_product);

                    db.SaveChanges();
                }

                MessageBox.Show("Товар сохранен!", "Успех");
                this.DialogResult = true; 
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении. Проверьте правильность ввода цен и чисел.\n" + ex.Message, "Ошибка");
            }
        }

        private void BrowseImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.png;*.jpeg;*.jpg)|*.png;*.jpeg;*.jpg|All files (*.*)|*.*";

            if (openFileDialog.ShowDialog() == true)
            {
                string sourceFilePath = openFileDialog.FileName;

                string fileName = Path.GetFileName(sourceFilePath);
                string destFileName = Guid.NewGuid().ToString().Substring(0, 8) + "_" + fileName;

                string destFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Source", "Images");

                if (!Directory.Exists(destFolder))
                    Directory.CreateDirectory(destFolder);

                string destFilePath = Path.Combine(destFolder, destFileName);

                File.Copy(sourceFilePath, destFilePath, true);

                ImageBox.Text = $"/Source/Images/{destFileName}";
            }
        }
    }
}