using System.Data.Entity;
using System.Diagnostics;
using System.Linq;
using System.Windows;

namespace ToysShop
{
    public partial class CatalogWindow : Window
    {
        public CatalogWindow(Users user)
        {
            InitializeComponent();
            RoleText.Text = user?.Roles.RoleName ?? "Гость";
            UserNameText.Text = user == null ? "" : $"{user.LastName} {user.FirstName} {user.Patronymic}".Trim();
            var products = Core.Context.Products.AsNoTracking()
                .Include(p => p.Categories)
                .Include(p => p.Manufacturers)
                .Include(p => p.Suppliers)
                .Include(p => p.Units)
                .OrderBy(p => p.ProductId)
                .ToList();
            Debug.WriteLine("Загружено игрушек: " + products.Count);
            DataContext = products;
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            Close();
        }
    }
}
