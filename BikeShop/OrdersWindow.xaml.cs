using System;
using System.Data.Entity;
using System.Data.Entity.Core;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BikeShop
{
    public partial class OrdersWindow : Window
    {
        private readonly bool isAdmin;

        public OrdersWindow(bool isAdmin, string fullName)
        {
            InitializeComponent();
            this.isAdmin = isAdmin;
            FullName.Text = fullName;
            AddButton.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            ReloadOrders();
        }

        internal static string Address(PickupPoints point)
        {
            return string.Join(", ", new[] { point.PostalCode, point.City, point.Street, point.Building }
                .Where(part => !string.IsNullOrWhiteSpace(part)));
        }

        private void ReloadOrders()
        {
            try
            {
                using (var db = new BikeShopEntities())
                {
                    var orders = db.Orders.AsNoTracking().Include(o => o.OrderStatuses)
                        .Include(o => o.PickupPoints).Include(o => o.OrderItems)
                        .OrderByDescending(o => o.OrderId).ToList();
                    DataContext = orders.Select(o => new {
                        o.OrderId, o.OrderDate, o.DeliveryDate, Status = o.OrderStatuses.StatusName,
                        Address = Address(o.PickupPoints),
                        Articles = string.Join(", ", o.OrderItems.OrderBy(i => i.Article)
                            .Select(i => i.Article + " × " + i.Quantity))
                    }).ToList();
                }
            }
            catch (EntityException)
            {
                MessageBox.Show(this, "Не удалось загрузить заказы. Проверь подключение к BikeShop.",
                    "Ошибка базы данных", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e) { OpenEditor(null); }

        private void OrderSelected(object sender, SelectionChangedEventArgs e)
        {
            var list = (ListBox)sender;
            if (!isAdmin || !(list.SelectedValue is int id)) return;
            list.SelectedIndex = -1;
            OpenEditor(id);
        }

        private void OpenEditor(int? id)
        {
            if (!isAdmin) return;
            try
            {
                var editor = new OrderEditor(id) { Owner = this };
                if (editor.ShowDialog() == true) ReloadOrders();
            }
            catch (EntityException)
            {
                MessageBox.Show(this, "Не удалось открыть заказ. Проверь подключение.",
                    "Ошибка базы данных", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (InvalidOperationException)
            {
                MessageBox.Show(this, "Заказ уже недоступен. Список будет обновлён.",
                    "Заказы", MessageBoxButton.OK, MessageBoxImage.Information);
                ReloadOrders();
            }
        }
    }
}
