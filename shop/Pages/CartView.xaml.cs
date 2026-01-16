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
    /// Логика взаимодействия для CartView.xaml
    /// </summary>
    public partial class CartView : Page
    {
        private List<Carts> _cartItems = new List<Carts>();

        public CartView()
        {
            InitializeComponent();
            Loaded += (s, e) => LoadCart();
        }

        private void LoadCart()
        {
            try
            {
                _cartItems.Clear();

                var currentUserId = Application.Current.Properties.Contains("CurrentUserId")
                    ? (int?)Application.Current.Properties["CurrentUserId"]
                    : null;

                if (currentUserId.HasValue)
                {
                    using (var context = new products_shopEntities())
                    {
                        // Загружаем только актуальную корзину из БД
                        _cartItems = context.Carts
                            .Include("Products.Categories")
                            .Where(c => c.UserId == currentUserId.Value)
                            .ToList();
                    }
                }
                else
                {
                    if (Application.Current.Properties.Contains("GuestCart"))
                    {
                        var guestCart = Application.Current.Properties["GuestCart"] as Dictionary<int, int>;

                        if (guestCart != null && guestCart.Count > 0)
                        {
                            using (var context = new products_shopEntities())
                            {
                                foreach (var item in guestCart)
                                {
                                    var product = context.Products
                                        .Include("Categories")
                                        .FirstOrDefault(p => p.Id == item.Key);

                                    if (product != null)
                                    {
                                        var cartItem = new Carts
                                        {
                                            ProductId = product.Id,
                                            Products = product,
                                            Quantity = item.Value
                                        };
                                        _cartItems.Add(cartItem);
                                    }
                                }
                            }
                        }
                    }
                }

                UpdateCartDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки корзины: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateCartDisplay()
        {
            listViewCart.ItemsSource = null;
            listViewCart.ItemsSource = _cartItems.Where(c => c.Products != null).ToList();

            int uniqueProducts = _cartItems.Count;
            decimal totalPrice = _cartItems.Sum(item => item.Products?.Price * item.Quantity ?? 0);

            txtUniqueProducts.Text = uniqueProducts.ToString();
            txtTotalPrice.Text = $"{totalPrice}₽";

            if (_cartItems.Count == 0)
            {
                emptyCartPanel.Visibility = Visibility.Visible;
                listViewCart.Visibility = Visibility.Collapsed;
                btnCheckout.IsEnabled = false;
            }
            else
            {
                emptyCartPanel.Visibility = Visibility.Collapsed;
                listViewCart.Visibility = Visibility.Visible;
                btnCheckout.IsEnabled = true;
            }

            bool isAuthenticated = Application.Current.Properties.Contains("CurrentUserId") &&
                                  Application.Current.Properties["CurrentUserId"] != null;

            if (!isAuthenticated && _cartItems.Count > 0)
            {
                btnCheckout.Content = "Войти для оформления";
            }
            else
            {
                btnCheckout.Content = "Оформить заказ";
            }
        }

        private void BtnIncrease_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag != null && int.TryParse(button.Tag.ToString(), out int productId))
            {
                UpdateQuantity(productId, 1);
            }
        }

        private void BtnDecrease_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag != null && int.TryParse(button.Tag.ToString(), out int productId))
            {
                UpdateQuantity(productId, -1);
            }
        }

        private void UpdateQuantity(int productId, int change)
        {
            try
            {
                var cartItem = _cartItems.FirstOrDefault(item => item.Products?.Id == productId);
                if (cartItem == null) return;

                int newQuantity = cartItem.Quantity + change;

                if (newQuantity <= 0)
                {
                    RemoveFromCart(productId);
                    return;
                }

                cartItem.Quantity = newQuantity;

                SaveCartItem(productId, newQuantity);

                UpdateCartDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления количества: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnRemove_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag != null && int.TryParse(button.Tag.ToString(), out int productId))
            {
                if (MessageBox.Show("Удалить товар из корзины?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    RemoveFromCart(productId);
                }
            }
        }

        private void RemoveFromCart(int productId)
        {
            try
            {
                var cartItem = _cartItems.FirstOrDefault(item => item.Products?.Id == productId);
                if (cartItem == null) return;

                _cartItems.Remove(cartItem);

                var currentUserId = Application.Current.Properties.Contains("CurrentUserId")
                    ? (int?)Application.Current.Properties["CurrentUserId"]
                    : null;

                if (currentUserId.HasValue)
                {
                    using (var context = new products_shopEntities())
                    {
                        var dbCartItem = context.Carts
                            .FirstOrDefault(c => c.UserId == currentUserId.Value && c.ProductId == productId);

                        if (dbCartItem != null)
                        {
                            context.Carts.Remove(dbCartItem);
                            context.SaveChanges();
                        }
                    }
                }
                else
                {
                    if (Application.Current.Properties.Contains("GuestCart"))
                    {
                        var guestCart = Application.Current.Properties["GuestCart"] as Dictionary<int, int>;
                        if (guestCart != null && guestCart.ContainsKey(productId))
                        {
                            guestCart.Remove(productId);
                        }
                    }
                }

                UpdateCartDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления товара: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveCartItem(int productId, int quantity)
        {
            var currentUserId = Application.Current.Properties.Contains("CurrentUserId")
                ? (int?)Application.Current.Properties["CurrentUserId"]
                : null;

            if (currentUserId.HasValue)
            {
                using (var context = new products_shopEntities())
                {
                    var cartItem = context.Carts
                        .FirstOrDefault(c => c.UserId == currentUserId.Value && c.ProductId == productId);

                    if (cartItem != null)
                    {
                        cartItem.Quantity = quantity;
                    }
                    else
                    {
                        cartItem = new Carts
                        {
                            UserId = currentUserId.Value,
                            ProductId = productId,
                            Quantity = quantity
                        };
                        context.Carts.Add(cartItem);
                    }

                    context.SaveChanges();
                }
            }
            else
            {
                if (!Application.Current.Properties.Contains("GuestCart"))
                {
                    Application.Current.Properties["GuestCart"] = new Dictionary<int, int>();
                }

                var guestCart = Application.Current.Properties["GuestCart"] as Dictionary<int, int>;
                if (guestCart != null)
                {
                    guestCart[productId] = quantity;
                }
            }
        }

        private void BtnCheckout_Click(object sender, RoutedEventArgs e)
        {
            bool isAuthenticated = Application.Current.Properties.Contains("CurrentUserId") &&
                                  Application.Current.Properties["CurrentUserId"] != null;

            if (!isAuthenticated)
            {
                MessageBox.Show("Для оформления заказа необходимо авторизоваться", "Требуется авторизация", MessageBoxButton.OK, MessageBoxImage.Information);

                var mainWindow = Application.Current.MainWindow as MainWindow;
                if (mainWindow != null)
                {
                    mainWindow.MainFrame.Navigate(new Autho());
                }
                return;
            }

            if (_cartItems.Count == 0)
            {
                MessageBox.Show("Корзина пуста", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                int userId = (int)Application.Current.Properties["CurrentUserId"];
                decimal totalAmount = _cartItems.Sum(item => item.Products?.Price * item.Quantity ?? 0);

                using (var context = new products_shopEntities())
                {
                    var order = new Orders
                    {
                        UserId = userId,
                        OrderDate = DateTime.Now,
                        TotalAmount = totalAmount,
                        StatusId = 1
                    };

                    context.Orders.Add(order);
                    context.SaveChanges();

                    foreach (var cartItem in _cartItems)
                    {
                        if (cartItem.Products != null)
                        {
                            var orderItem = new OrderItems
                            {
                                OrderId = order.Id,
                                ProductId = cartItem.ProductId,
                                Quantity = cartItem.Quantity,
                                PriceAtOrder = cartItem.Products.Price
                            };
                            context.OrderItems.Add(orderItem);
                        }
                    }

                    context.SaveChanges();
                    var userCartItems = context.Carts.Where(c => c.UserId == userId).ToList();
                    context.Carts.RemoveRange(userCartItems);
                    context.SaveChanges();
                }
                _cartItems.Clear();

                UpdateCartDisplay();

                MessageBox.Show("Заказ успешно создан!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка оформления заказа: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnGoToShop_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Application.Current.MainWindow as MainWindow;
            if (mainWindow != null)
            {
                mainWindow.MainFrame.Navigate(new ShopView());
            }
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Application.Current.MainWindow as MainWindow;
            if (mainWindow != null)
            {
                mainWindow.MainFrame.Navigate(new Autho());
            }
        }
    }
}