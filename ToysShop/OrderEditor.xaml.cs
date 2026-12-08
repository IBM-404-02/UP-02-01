using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Data.Entity.Core;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ToysShop
{
    public partial class OrderEditor : Window
    {
        // Строки формы отделены от БД: «Назад» отменяет все изменения.
        public class ItemRow
        {
            public string Article { get; set; }
            public string Quantity { get; set; } = "1";
        }

        private readonly int? orderId;
        private readonly bool importedWithoutDate;
        private readonly ObservableCollection<ItemRow> rows = new ObservableCollection<ItemRow>();

        public OrderEditor(int? orderId)
        {
            InitializeComponent();
            this.orderId = orderId;
            Title = orderId.HasValue ? "Редактирование заказа № " + orderId : "Добавление заказа";
            DeleteButton.Visibility = orderId.HasValue ? Visibility.Visible : Visibility.Collapsed;
            using (var db = new ToysShopEntities())
            {
                StatusBox.ItemsSource = db.OrderStatuses.OrderBy(s => s.StatusName).ToList();
                PickupBox.ItemsSource = db.PickupPoints.OrderBy(p => p.Address).ToList();
                UserBox.ItemsSource = db.Users.Where(u => u.Roles.RoleName == "Авторизированный клиент")
                    .OrderBy(u => u.LastName).Select(u => new {
                    u.UserId, Name = u.LastName + " " + u.FirstName + " " + (u.Patronymic ?? "")
                }).ToList();
                ArticleColumn.ItemsSource = db.Products.OrderBy(p => p.Article).Select(p => p.Article).ToList();
                OrderDateBox.SelectedDate = DeliveryDateBox.SelectedDate = DateTime.Today;
                if (orderId.HasValue)
                {
                    var order = db.Orders.Include(o => o.OrderItems).Single(o => o.OrderId == orderId.Value);
                    importedWithoutDate = !order.OrderDate.HasValue;
                    StatusBox.SelectedValue = order.StatusId;
                    PickupBox.SelectedValue = order.PickupPointId;
                    UserBox.SelectedValue = order.UserId;
                    ReceiveCodeBox.Text = order.ReceiveCode.ToString();
                    OrderDateBox.SelectedDate = order.OrderDate;
                    DeliveryDateBox.SelectedDate = order.DeliveryDate;
                    foreach (var item in order.OrderItems.OrderBy(i => i.Article))
                        rows.Add(new ItemRow { Article = item.Article, Quantity = item.Quantity.ToString() });
                }
            }
            ItemsGrid.ItemsSource = rows;
        }

        private void Warn(string text)
        {
            MessageBox.Show(this, text, Title, MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!ItemsGrid.CommitEdit(DataGridEditingUnit.Cell, true) ||
                !ItemsGrid.CommitEdit(DataGridEditingUnit.Row, true)) return;
            int code;
            if (StatusBox.SelectedValue == null || PickupBox.SelectedValue == null || UserBox.SelectedValue == null ||
                (!importedWithoutDate && !OrderDateBox.SelectedDate.HasValue) || !DeliveryDateBox.SelectedDate.HasValue ||
                !int.TryParse(ReceiveCodeBox.Text, out code) || code < 0)
            {
                Warn("Выбери статус, пункт выдачи, получателя и обе даты. Введи числовой код получения.");
                return;
            }
            if (DeliveryDateBox.SelectedDate < OrderDateBox.SelectedDate)
            {
                Warn("Дата выдачи должна быть в день заказа или позже.");
                return;
            }
            var quantities = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var row in rows)
            {
                int quantity;
                if (string.IsNullOrEmpty(row.Article) || !int.TryParse(row.Quantity, out quantity) ||
                    quantity < 1 || quantities.ContainsKey(row.Article))
                {
                    Warn("Укажи артикул и положительное целое количество в каждой строке. Объедини повторяющиеся артикулы.");
                    return;
                }
                quantities.Add(row.Article, quantity);
            }
            if (quantities.Count == 0)
            {
                Warn("Добавь в заказ хотя бы один товар.");
                return;
            }

            try
            {
                using (var db = new ToysShopEntities())
                {
                    var order = orderId.HasValue
                        ? db.Orders.Include(o => o.OrderItems).SingleOrDefault(o => o.OrderId == orderId.Value)
                        : db.Orders.Add(new Orders());
                    if (order == null)
                    {
                        Warn("Этот заказ уже удалён.");
                        DialogResult = true;
                        return;
                    }
                    order.StatusId = (int)StatusBox.SelectedValue;
                    order.PickupPointId = (int)PickupBox.SelectedValue;
                    order.UserId = (int)UserBox.SelectedValue;
                    order.ReceiveCode = code;
                    order.OrderDate = OrderDateBox.SelectedDate;
                    order.DeliveryDate = DeliveryDateBox.SelectedDate.Value;

                    foreach (var item in order.OrderItems.ToList())
                    {
                        int quantity;
                        if (quantities.TryGetValue(item.Article, out quantity))
                        {
                            item.Quantity = quantity;
                            quantities.Remove(item.Article);
                        }
                        else db.OrderItems.Remove(item);
                    }
                    foreach (var entry in quantities)
                        order.OrderItems.Add(new OrderItems { Article = entry.Key, Quantity = entry.Value });
                    db.SaveChanges();
                }
                DialogResult = true;
            }
            catch (Exception ex) when (ex is EntityException || ex is DbUpdateException)
            {
                Warn("Заказ не сохранён. Проверь подключение и актуальность выбранных товаров.");
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (!orderId.HasValue || MessageBox.Show(this, "Удалить заказ № " + orderId + " и все его позиции?",
                "Удаление заказа", MessageBoxButton.YesNo, MessageBoxImage.Warning,
                MessageBoxResult.No) != MessageBoxResult.Yes) return;
            DeleteOrder();
        }

        private void DeleteOrder()
        {
            try
            {
                using (var db = new ToysShopEntities())
                {
                    var order = db.Orders.Include(o => o.OrderItems).SingleOrDefault(o => o.OrderId == orderId.Value);
                    if (order != null)
                    {
                        db.OrderItems.RemoveRange(order.OrderItems.ToList());
                        db.Orders.Remove(order);
                        db.SaveChanges();
                    }
                }
                DialogResult = true;
            }
            catch (Exception ex) when (ex is EntityException || ex is DbUpdateException)
            {
                Warn("Удаление не выполнено. Проверь подключение к базе и повтори попытку.");
            }
        }
    }
}
