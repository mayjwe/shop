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

namespace shop.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrderView.xaml
    /// </summary>
    public partial class OrderView : Page
    {
        private List<Orders> _userOrders = new List<Orders>();

        public OrderView()
        {
            InitializeComponent();
            Loaded += (s, e) => LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                var currentUserId = Application.Current.Properties.Contains("CurrentUserId")
                    ? (int?)Application.Current.Properties["CurrentUserId"]
                    : null;

                if (!currentUserId.HasValue)
                {
                    MessageBox.Show("Для просмотра заказов необходимо авторизоваться",
                        "Требуется авторизация", MessageBoxButton.OK, MessageBoxImage.Information);

                    var mainWindow = Application.Current.MainWindow as MainWindow;
                    if (mainWindow != null)
                    {
                        mainWindow.MainFrame.Navigate(new Autho());
                    }
                    return;
                }

                using (var context = new products_shopEntities())
                {
                    _userOrders = context.Orders
                        .Include("Statuses")
                        .Include("OrderItems.Products")
                        .Where(o => o.UserId == currentUserId.Value)
                        .OrderByDescending(o => o.OrderDate)
                        .ToList();
                }

                UpdateOrdersDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateOrdersDisplay()
        {
            listViewOrders.ItemsSource = null;
            listViewOrders.ItemsSource = _userOrders;

            if (_userOrders.Count == 0)
            {
                emptyOrdersPanel.Visibility = Visibility.Visible;
                listViewOrders.Visibility = Visibility.Collapsed;
            }
            else
            {
                emptyOrdersPanel.Visibility = Visibility.Collapsed;
                listViewOrders.Visibility = Visibility.Visible;
            }
        }

        private void BtnViewDetails_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag != null && int.TryParse(button.Tag.ToString(), out int orderId))
            {
                var detailsWindow = new OrderDetailsWindow(orderId);
                detailsWindow.Owner = Application.Current.MainWindow;
                detailsWindow.ShowDialog();
            }
        }

        private T FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            while (child != null && !(child is T))
            {
                child = VisualTreeHelper.GetParent(child);
            }
            return child as T;
        }

        private T FindVisualChild<T>(DependencyObject parent, string childName) where T : DependencyObject
        {
            if (parent == null) return null;

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);

                if (child is T t)
                {
                    var element = child as FrameworkElement;
                    if (element != null && element.Name == childName)
                        return t;
                }

                var result = FindVisualChild<T>(child, childName);
                if (result != null) return result;
            }
            return null;
        }

        private void BtnGoToShop_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Application.Current.MainWindow as MainWindow;
            if (mainWindow != null)
            {
                mainWindow.MainFrame.Navigate(new ShopView());
            }
        }
    }
}