using System;
using System.Data.Entity;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ToysShop
{
    /// <summary>
    /// Логика взаимодействия для CatalogWindow.xaml
    /// </summary>
    public partial class CatalogWindow : Window
    {
        private List<Products> products;
        private readonly bool isAdmin;

        public CatalogWindow(Users user)
        {
            InitializeComponent();
            UserNameText.Text = user == null
                ? ""
                : $"{user.LastName} {user.FirstName} {user.Patronymic}".Trim();
            string role = user?.Roles?.RoleName;
            RoleText.Text = role ?? "Гость";
            isAdmin = role == "Администратор";
            if (isAdmin)
                AddProductButton.Visibility = Visibility.Visible;
            ReloadProducts();
            if (role == "Менеджер" || role == "Администратор")
            {
                CatalogTools.Visibility = Visibility.Visible;
                OrdersButton.Visibility = Visibility.Visible;
                var suppliers = Core.Context.Suppliers.OrderBy(s => s.SupplierName)
                    .Select(s => s.SupplierName).ToList();
                suppliers.Insert(0, "Все поставщики");
                SupplierBox.ItemsSource = suppliers;
                SupplierBox.SelectedIndex = 0;
                SearchBox.TextChanged += CatalogOptionsChanged;
                SupplierBox.SelectionChanged += CatalogOptionsChanged;
                SortBox.SelectionChanged += CatalogOptionsChanged;
            }
        }

        private void ReloadProducts()
        {
            products = Core.Context.Products.AsNoTracking()
                .Include(p => p.Categories).Include(p => p.Manufacturers)
                .Include(p => p.Suppliers).Include(p => p.Units).OrderBy(p => p.ProductId).ToList();
            Debug.WriteLine("Загружено товаров: " + products.Count);
            CatalogOptionsChanged(this, new RoutedEventArgs());
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            OpenProduct(null);
        }

        private void Product_Click(object sender, MouseButtonEventArgs e)
        {
            var list = (ListView)sender;
            var item = ItemsControl.ContainerFromElement(list, e.OriginalSource as DependencyObject) as ListViewItem;
            if (item?.Content is Products product)
                OpenProduct(product.Article);
        }

        private void Product_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && ((ListView)sender).SelectedItem is Products product)
                OpenProduct(product.Article);
        }

        private void OpenProduct(string article)
        {
            if (!isAdmin) return;
            try
            {
                var window = new ProductWindow(article) { Owner = this };
                if (window.ShowDialog() == true)
                    ReloadProducts();
            }
            catch (System.Data.Entity.Core.EntityException)
            {
                MessageBox.Show(this, "Не удалось прочитать базу. Проверь подключение к ToysShop.",
                    "Ошибка базы данных", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Товар недоступен", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void CatalogOptionsChanged(object sender, RoutedEventArgs e)
        {
            string[] words = SearchBox.Text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            IEnumerable<Products> result = products;
            if (words.Length > 0)
                result = result.Where(product => MatchesSearch(product, words));

            if (SupplierBox.SelectedIndex > 0)
                result = result.Where(p => p.Suppliers.SupplierName == (string)SupplierBox.SelectedItem);

            switch (SortBox.SelectedIndex)
            {
                case 1:
                    result = result.OrderBy(p => p.StockQuantity);
                    break;
                case 2:
                    result = result.OrderByDescending(p => p.StockQuantity);
                    break;
                case 3:
                    result = result.OrderBy(p => p.Price);
                    break;
                case 4:
                    result = result.OrderByDescending(p => p.Price);
                    break;
            }
            DataContext = result.ToList();
        }

        /// <summary>Каждое слово запроса должно встречаться хотя бы в одном текстовом поле товара.</summary>
        private static bool MatchesSearch(Products product, string[] words)
        {
            string text = string.Join(" ", product.Article, product.ProductName, product.Description,
                product.Categories?.CategoryName, product.Manufacturers?.ManufacturerName,
                product.Suppliers?.SupplierName, product.Units?.UnitName, product.Photo);
            return words.All(word => text.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        private void Orders_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersButton.Visibility != Visibility.Visible) return;
            var orders = new OrdersWindow(isAdmin, UserNameText.Text) { Owner = this };
            orders.ShowDialog();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new MainWindow();
            loginWindow.Show();
            Close();
        }

    }
}
