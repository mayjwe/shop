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
using System.Windows.Shapes;

namespace shop
{
    /// <summary>
    /// Логика взаимодействия для OrderDetailsWindow.xaml
    /// </summary>
    public partial class OrderDetailsWindow : Window
    {
        public OrderDetailsWindow(int orderId)
        {
            InitializeComponent();
            LoadOrderDetails(orderId);
        }

        private void LoadOrderDetails(int orderId)
        {
            try
            {
                using (var context = new products_shopEntities())
                {
                    var order = context.Orders
                        .Include("Statuses")
                        .Include("OrderItems.Products")
                        .FirstOrDefault(o => o.Id == orderId);

                    if (order != null)
                    {
                        txtOrderId.Text = order.Id.ToString();
                        txtOrderDate.Text = order.OrderDate.ToString("dd.MM.yyyy HH:mm");
                        txtOrderStatus.Text = order.Statuses?.Name ?? "Не указан";
                        txtTotalAmount.Text = $"{order.TotalAmount:0.00}₽";

                        listOrderItems.ItemsSource = order.OrderItems.ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки деталей заказа: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}