using System;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data.Entity;

namespace BikeShop
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = LoginPasswordBox.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show(this, "Введите логин и пароль.", "Вход", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            Users user;
            try
            {
                user = Core.Context.Users.AsNoTracking().Include(item => item.Roles)
                    .FirstOrDefault(item => item.Login == login);
            }
            catch (System.Data.Entity.Core.EntityException)
            {
                MessageBox.Show(this, "Не удалось проверить учётную запись. Проверь подключение к BikeShop и повтори вход.",
                    "Ошибка подключения", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (user == null || user.Password != password)
            {
                MessageBox.Show(this, "Неверный логин или пароль. Проверь введённые данные.",
                    "Вход", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            OpenCatalog(user);
        }

        private void GuestButton_Click(Object sender, RoutedEventArgs e)
        {
            OpenCatalog(null);
        }

        private void OpenCatalog(Users user)
        {
            try
            {
                CatalogWindow catalogWindow = new CatalogWindow(user);
                catalogWindow.Show();
                Close();
            }
            catch (System.Data.Entity.Core.EntityException)
            {
                MessageBox.Show(this, "Каталог не загрузился. Проверь подключение и выполнение db/add_product_id.sql в BikeShop.",
                    "Ошибка загрузки", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

       
    }
}
