using System;
using System.Data.Entity;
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
        public CatalogWindow(Users user)
        {
            InitializeComponent();
            UserNameText.Text = user == null
                ? "Гость"
                : $"{user.LastName} {user.FirstName} {user.Patronymic}".Trim();
            var products = Core.Context.Products
                .Include(product => product.Categories)
                .Include(product => product.Manufacturers)
                .Include(product => product.Suppliers)
                .Include(product => product.Units)
                .ToList();
            DataContext = products;
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new MainWindow();
            loginWindow.Show();
            Close();
        }
    }
}
