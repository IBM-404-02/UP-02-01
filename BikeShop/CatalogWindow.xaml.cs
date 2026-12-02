using System;
using System.Data.Entity;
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
using System.Windows.Shapes;

namespace BikeShop
{
    /// <summary>
    /// Логика взаимодействия для CatalogWindow.xaml
    /// </summary>
    public partial class CatalogWindow : Window
    {
        private readonly List<Products> products;

        public CatalogWindow(Users user)
        {
            InitializeComponent();
            UserNameText.Text = user == null
                ? "Гость"
                : $"{user.LastName} {user.FirstName} {user.Patronymic}".Trim();
            products = Core.Context.Products
                .Include(product => product.Categories)
                .Include(product => product.Manufacturers)
                .Include(product => product.Suppliers)
                .Include(product => product.Units)
                .ToList();
            DataContext = products;
            string role = user?.Roles?.RoleName;
            if (role == "Менеджер" || role == "Администратор")
            {
                CatalogTools.Visibility = Visibility.Visible;
                SearchBox.TextChanged += CatalogOptionsChanged;
                DiscountBox.SelectionChanged += CatalogOptionsChanged;
                SortBox.SelectionChanged += CatalogOptionsChanged;
            }
        }

        private void CatalogOptionsChanged(object sender, RoutedEventArgs e)
        {
            string[] words = SearchBox.Text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            IEnumerable<Products> result = products;
            if (words.Length > 0)
                result = result.Where(product => MatchesSearch(product, words));

            switch (DiscountBox.SelectedIndex)
            {
                case 1: result = result.Where(p => p.Discount < 12); break;
                case 2: result = result.Where(p => p.Discount >= 12 && p.Discount < 19); break;
                case 3: result = result.Where(p => p.Discount >= 19); break;
            }

            switch (SortBox.SelectedIndex)
            {
                case 1: result = result.OrderBy(p => p.StockQuantity); break;
                case 2: result = result.OrderByDescending(p => p.StockQuantity); break;
                case 3: result = result.OrderBy(p => p.Price); break;
                case 4: result = result.OrderByDescending(p => p.Price); break;
                case 5: result = result.OrderBy(p => p.Discount); break;
                case 6: result = result.OrderByDescending(p => p.Discount); break;
            }
            DataContext = result.ToList();
        }

        private static bool MatchesSearch(Products product, string[] words)
        {
            string text = string.Join(" ", product.Article, product.ProductName, product.Description,
                product.Categories?.CategoryName, product.Manufacturers?.ManufacturerName,
                product.Suppliers?.SupplierName, product.Units?.UnitName, product.Photo);
            return words.All(word => text.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new MainWindow();
            loginWindow.Show();
            Close();
        }
    }
}
