using shop.Models;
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
using shop.Services;

namespace shop.Pages
{
    /// <summary>
    /// Логика взаимодействия для Autho.xaml
    /// </summary>
    public partial class Autho : Page
    {
        public Autho()
        {
            InitializeComponent();
            ClearForm();
        }

        public void ClearForm()
        {
            tbLogin.Text = "";
            tbPassword.Clear();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }

        private void btnEnterGuest_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Application.Current.MainWindow as MainWindow;
            mainWindow?.SetUserInfo("Гость");
            NavigationService.Navigate(new ShopView());
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            string login = tbLogin.Text.Trim();
            string password = tbPassword.Password.Trim();
            string hashPassword = Hash.HashPassword(password);

            var user = products_shopEntities.GetContext().Users
                .FirstOrDefault(p => p.Username == login && p.PasswordHash == hashPassword);

            if (user != null)
            {

                var mainWindow = Application.Current.MainWindow as MainWindow;
                if (mainWindow != null)
                {
                    mainWindow.UpdateAuthStatus();
                }

                Application.Current.Properties["CurrentUser"] = user;
                NavigationService.Navigate(new ShopView());
            }
            else
            {
                MessageBox.Show("Вы ввели неверно логин или пароль!");
            }
        }
        private void btnRegistration_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Registration());
        }
    }
}
