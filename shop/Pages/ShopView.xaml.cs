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
using shop.Pages;

namespace shop.Pages
{
    /// <summary>
    /// Логика взаимодействия для ShopView.xaml
    /// </summary>
    public partial class ShopView : Page
    {
        private List<Products> _allProducts;
        private List<Categories> _categories;
        private string _currentSort = "none";
        private int? _currentCategoryId = null;

        public ShopView()
        {
            InitializeComponent();
            Loaded += Page_Loaded;

            if (!Application.Current.Properties.Contains("GuestCart"))
            {
                Application.Current.Properties["GuestCart"] = new Dictionary<int, int>();
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                using (var context = new products_shopEntities())
                {
                    _allProducts = context.Products.Include("Categories").ToList();
                    _categories = context.Categories.ToList();

                    var allCategories = new Categories { Id = 0, Name = "Все категории" };
                    _categories.Insert(0, allCategories);

                    cbCategories.ItemsSource = _categories;
                    cbCategories.SelectedIndex = 0;
                    cbSort.SelectedIndex = 0;
                    ApplyFiltersAndSort();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFiltersAndSort()
        {
            if (_allProducts == null) return;

            var filteredProducts = _allProducts.AsEnumerable();

            if (_currentCategoryId.HasValue && _currentCategoryId.Value > 0)
            {
                filteredProducts = filteredProducts.Where(p => p.CategoryId == _currentCategoryId);
            }

            switch (_currentSort)
            {
                case "name_asc": filteredProducts = filteredProducts.OrderBy(p => p.Name); break;
                case "name_desc": filteredProducts = filteredProducts.OrderByDescending(p => p.Name); break;
                case "price_asc": filteredProducts = filteredProducts.OrderBy(p => p.Price); break;
                case "price_desc": filteredProducts = filteredProducts.OrderByDescending(p => p.Price); break;
                default: break;
            }

            listViewProducts.ItemsSource = filteredProducts.ToList();
        }

        private void CbCategories_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbCategories.SelectedItem is Categories selectedCategory)
            {
                _currentCategoryId = selectedCategory.Id == 0 ? null : (int?)selectedCategory.Id;
                ApplyFiltersAndSort();
            }
        }

        private void CbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbSort.SelectedItem is ComboBoxItem selectedItem)
            {
                _currentSort = selectedItem.Tag?.ToString() ?? "none";
                ApplyFiltersAndSort();
            }
        }

        private void BtnAddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag != null && int.TryParse(button.Tag.ToString(), out int productId))
            {
                try
                {
                    var currentUserId = Application.Current.Properties.Contains("CurrentUserId")
                        ? (int?)Application.Current.Properties["CurrentUserId"]
                        : null;

                    bool success = false;

                    if (currentUserId.HasValue)
                    {
                        using (var context = new products_shopEntities())
                        {
                            var existingCartItem = context.Carts
                                .FirstOrDefault(c => c.UserId == currentUserId.Value && c.ProductId == productId);

                            if (existingCartItem != null)
                            {
                                existingCartItem.Quantity += 1;
                            }
                            else
                            {
                                var newCartItem = new Carts
                                {
                                    UserId = currentUserId.Value,
                                    ProductId = productId,
                                    Quantity = 1
                                };
                                context.Carts.Add(newCartItem);
                            }

                            context.SaveChanges();
                            success = true;
                        }
                    }
                    else
                    {
                        var guestCart = Application.Current.Properties["GuestCart"] as Dictionary<int, int>;

                        if (guestCart.ContainsKey(productId))
                        {
                            guestCart[productId] += 1;
                        }
                        else
                        {
                            guestCart[productId] = 1;
                        }
                        success = true;
                    }

                    if (success)
                    {
                        button.Content = "Добавлено";
                        button.Background = new SolidColorBrush(Color.FromArgb(255, 76, 175, 80));

                        Task.Delay(1500).ContinueWith(_ =>
                        {
                            Dispatcher.Invoke(() =>
                            {
                                button.Content = "Добавить в корзину";
                                button.Background = new SolidColorBrush(Color.FromArgb(255, 238, 130, 238));
                            });
                        });
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при добавлении в корзину: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Page_SizeChanged(object sender, SizeChangedEventArgs e)
        {
        }

        public void RefreshProducts()
        {
            LoadProducts();
        }

    }
}