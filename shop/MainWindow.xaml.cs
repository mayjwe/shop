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

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            bool isAuthPage = e.Content is Autho;
            bool isRegistrationPage = e.Content is Registration;
            bool isShopPage = e.Content is ShopView;

            if (isAuthPage || isRegistrationPage)
            {
                btnShop.Visibility = Visibility.Collapsed;
                btnCart.Visibility = Visibility.Collapsed;
                btnOrders.Visibility = Visibility.Collapsed;
                AuthorizedPanel.Visibility = Visibility.Collapsed;
                UnauthorizedPanel.Visibility = Visibility.Collapsed;
                BackPanel.Visibility = Visibility.Collapsed;
            }
            else if (!isShopPage)
            {
                btnShop.Visibility = Visibility.Visible;
                btnCart.Visibility = Visibility.Visible;
                btnOrders.Visibility = Visibility.Visible;
                BackPanel.Visibility = Visibility.Visible;
                UpdateAuthStatus();
            }
            else
            {
                btnShop.Visibility = Visibility.Visible;
                btnCart.Visibility = Visibility.Visible;
                btnOrders.Visibility = Visibility.Visible;
                BackPanel.Visibility = Visibility.Collapsed;
                UpdateAuthStatus();
            }
        }

        public void UpdateAuthStatus()
        {
            bool isAuthenticated = Application.Current.Properties.Contains("CurrentUserId") &&
                                  Application.Current.Properties["CurrentUserId"] != null;

            if (isAuthenticated)
            {
                AuthorizedPanel.Visibility = Visibility.Visible;
                UnauthorizedPanel.Visibility = Visibility.Collapsed;
                BackPanel.Visibility = Visibility.Collapsed;

                if (Application.Current.Properties.Contains("CurrentUserName"))
                {
                    tbUserName.Text = Application.Current.Properties["CurrentUserName"].ToString();
                }

                btnOrders.IsEnabled = true;
            }
            else
            {
                AuthorizedPanel.Visibility = Visibility.Collapsed;
                UnauthorizedPanel.Visibility = Visibility.Visible;
                BackPanel.Visibility = Visibility.Collapsed;
                btnOrders.IsEnabled = false;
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
            if (Application.Current.Properties.Contains("CurrentUserId") &&
                Application.Current.Properties["CurrentUserId"] != null)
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
                Application.Current.Properties.Remove("CurrentUserId");
                Application.Current.Properties.Remove("CurrentUserName");
                Application.Current.Properties.Remove("CurrentUser");

                UpdateAuthStatus();
                MainFrame.Navigate(new ShopView());
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
            {
                MainFrame.GoBack();
            }
            else
            {
                MainFrame.Navigate(new ShopView());
            }
        }

        public void SetUserInfo(string username)
        {
            tbUserName.Text = username;
        }
    }
}