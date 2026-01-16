using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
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
using shop.Pages;

namespace shop
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new ShopView());
        }

        public void UpdateAuthStatus()
        {
            if (Application.Current.Properties.Contains("CurrentUser") &&
                Application.Current.Properties["CurrentUser"] != null)
            {
                AuthorizedPanel.Visibility = Visibility.Visible;
                UnauthorizedPanel.Visibility = Visibility.Collapsed;
                var user = Application.Current.Properties["CurrentUser"] as Models.Users;
                tbUserName.Text = user.Username;
            }
            else
            {
                AuthorizedPanel.Visibility = Visibility.Collapsed;
                UnauthorizedPanel.Visibility = Visibility.Visible;
            }
        }

        private void BtnShop_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ShopView());
        }

        private void BtnCart_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new CartView());
        }

        private void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            if (Application.Current.Properties.Contains("CurrentUser") &&
                Application.Current.Properties["CurrentUser"] != null)
            {
                MainFrame.Navigate(new OrderView());
            }
            else
            {
                MessageBox.Show("Для просмотра заказов необходимо авторизоваться");
                MainFrame.Navigate(new Autho());
            }
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Autho());
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Registration());
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите выйти?", "Выход",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                Application.Current.Properties["CurrentUser"] = null;
                UpdateAuthStatus();
                MainFrame.Navigate(new ShopView());
            }
        }
        public void SetUserInfo(string username)
        {
            tbUserName.Text = username;
        }
    }
}