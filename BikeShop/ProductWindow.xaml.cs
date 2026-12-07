using System;
using System.Data.Entity;
using System.Data.Entity.Core;
using System.Data.Entity.Infrastructure;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace BikeShop
{
    public partial class ProductWindow : Window
    {
        private readonly string article;
        private BitmapSource newPhoto;
        private static readonly string ImageDirectory =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");

        public ProductWindow(string article)
        {
            InitializeComponent();
            this.article = article;
            bool editing = article != null;
            Title = editing ? "Редактирование товара" : "Добавление товара";
            IdPanel.Visibility = DeleteButton.Visibility = editing ? Visibility.Visible : Visibility.Collapsed;
            ArticleBox.IsReadOnly = editing;

            using (var db = new BikeShopEntities())
            {
                CategoryBox.ItemsSource = db.Categories.OrderBy(x => x.CategoryName).ToList();
                ManufacturerBox.ItemsSource = db.Manufacturers.OrderBy(x => x.ManufacturerName).ToList();
                SupplierBox.ItemsSource = db.Suppliers.OrderBy(x => x.SupplierName).ToList();
                UnitBox.ItemsSource = db.Units.OrderBy(x => x.UnitName).ToList();
                var product = editing ? db.Products.SingleOrDefault(p => p.Article == article) : new Products();
                if (product == null)
                    throw new InvalidOperationException("Товар уже удалён. Обнови каталог.");
                IdBox.Text = product.ProductId.ToString();
                ArticleBox.Text = product.Article;
                NameBox.Text = product.ProductName;
                DescriptionBox.Text = product.Description;
                CategoryBox.SelectedValue = product.CategoryId;
                ManufacturerBox.SelectedValue = product.ManufacturerId;
                SupplierBox.SelectedValue = product.SupplierId;
                UnitBox.SelectedValue = product.UnitId;
                PriceBox.Text = product.Price.ToString("0.00");
                StockBox.Text = product.StockQuantity.ToString();
                DiscountBox.Text = product.Discount.ToString();
                Preview.Source = product.PhotoImage;
            }
        }

        private void ChoosePhoto_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog { Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp" };
            if (dialog.ShowDialog(this) != true) return;
            try
            {
                var source = Products.ReadImage(dialog.FileName);
                double scale = Math.Min(1.0, Math.Min(300.0 / source.PixelWidth, 200.0 / source.PixelHeight));
                newPhoto = scale < 1 ? new TransformedBitmap(source, new ScaleTransform(scale, scale)) : source;
                Preview.Source = newPhoto;
            }
            catch (Exception ex) when (ex is IOException || ex is NotSupportedException ||
                                       ex is UnauthorizedAccessException || ex is FormatException)
            {
                Warn("Не удалось прочитать фото. Выбери исправный файл JPG, PNG или BMP.");
            }
        }

        private void Warn(string message)
        {
            MessageBox.Show(this, message, Title, MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ArticleBox.Text) || string.IsNullOrWhiteSpace(NameBox.Text) ||
                CategoryBox.SelectedValue == null || SupplierBox.SelectedValue == null ||
                ManufacturerBox.SelectedValue == null || UnitBox.SelectedValue == null)
            {
                Warn("Введи артикул и название и выбери значения во всех списках.");
                return;
            }
            decimal price;
            int stock, discount;
            if (!decimal.TryParse(PriceBox.Text.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, out price) || price > 99999999.99m || decimal.Round(price, 2) != price ||
                !int.TryParse(StockBox.Text, out stock) || stock < 0 ||
                !int.TryParse(DiscountBox.Text, out discount) || discount < 0 || discount > 100)
            {
                Warn("Введи неотрицательную цену до 99 999 999,99 с точностью до копеек, целый остаток от 0 и целую скидку от 0 до 100.");
                return;
            }

            string createdFile = null;
            string replacedPhoto = null;
            try
            {
                using (var db = new BikeShopEntities())
                using (var transaction = db.Database.BeginTransaction())
                {
                    string key = ArticleBox.Text.Trim();
                    var product = db.Products.Find(key);
                    if (article == null)
                    {
                        if (product != null)
                        {
                            Warn("Этот артикул уже используется. Введи другой.");
                            return;
                        }
                        // Блокировка защищает расчёт следующего номера при одновременном добавлении.
                        int id = db.Database.SqlQuery<int>(
                            "SELECT ISNULL(MAX(ProductId), 0) + 1 FROM dbo.Products WITH (UPDLOCK, HOLDLOCK)").Single();
                        product = db.Products.Add(new Products { Article = key, ProductId = id });
                    }
                    else if (product == null)
                    {
                        Warn("Товар уже удалён. Вернись в каталог.");
                        return;
                    }
                    product.ProductName = NameBox.Text.Trim();
                    product.Description = DescriptionBox.Text.Trim();
                    product.CategoryId = (int)CategoryBox.SelectedValue;
                    product.ManufacturerId = (int)ManufacturerBox.SelectedValue;
                    product.SupplierId = (int)SupplierBox.SelectedValue;
                    product.UnitId = (int)UnitBox.SelectedValue;
                    product.Price = price;
                    product.StockQuantity = stock;
                    product.Discount = discount;
                    if (newPhoto != null)
                    {
                        Directory.CreateDirectory(ImageDirectory);
                        string name = Guid.NewGuid().ToString("N") + ".png";
                        createdFile = Path.Combine(ImageDirectory, name);
                        var encoder = new PngBitmapEncoder();
                        encoder.Frames.Add(BitmapFrame.Create(newPhoto));
                        using (var stream = File.Create(createdFile))
                            encoder.Save(stream);
                        replacedPhoto = product.Photo;
                        product.Photo = name;
                    }
                    db.SaveChanges();
                    transaction.Commit();
                    createdFile = null;
                }
            }
            catch (Exception ex) when (ex is DbUpdateException || ex is EntityException ||
                                       ex is IOException || ex is UnauthorizedAccessException ||
                                       ex is System.Data.SqlClient.SqlException)
            {
                Warn("Товар не сохранён. Проверь подключение к базе, уникальность артикула и доступ к папке images.");
                return;
            }
            finally
            {
                if (createdFile != null) RemoveFile(createdFile);
            }

            if (!string.IsNullOrWhiteSpace(replacedPhoto))
            {
                try
                {
                    using (var db = new BikeShopEntities())
                    {
                        string name = Path.GetFileName(replacedPhoto);
                        if (!name.Equals("picture.png", StringComparison.OrdinalIgnoreCase) &&
                            !db.Products.Any(p => p.Photo == replacedPhoto))
                            RemoveFile(Path.Combine(ImageDirectory, name));
                    }
                }
                catch (EntityException) { Warn("Товар сохранён. Не удалось проверить использование старого фото."); }
            }
            DialogResult = true;
        }

        private void RemoveFile(string path)
        {
            try { File.Delete(path); }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Warn("Не удалось удалить файл " + Path.GetFileName(path) + ". Проверь права и закрой его в других программах.");
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (article == null) return;
            try
            {
                using (var db = new BikeShopEntities())
                {
                    if (db.OrderItems.Any(item => item.Article == article))
                    {
                        Warn("Этот товар входит в заказ. Удаление запрещено.");
                        return;
                    }
                    if (MessageBox.Show(this, "Удалить товар «" + NameBox.Text + "»?",
                        "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning,
                        MessageBoxResult.No) != MessageBoxResult.Yes) return;
                    var product = db.Products.Find(article);
                    if (product != null)
                    {
                        db.Products.Remove(product);
                        db.SaveChanges();
                    }
                }
                DialogResult = true;
            }
            catch (Exception ex) when (ex is DbUpdateException || ex is EntityException)
            {
                Warn("Удаление не выполнено. Проверь подключение и убедись, что товар не добавлен в заказ.");
            }
        }
    }
}
