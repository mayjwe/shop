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
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                //loadingOverlay.Visibility = Visibility.Visible;

                using (var context = products_shopEntities.GetContext())
                {
                    _allProducts = context.Products.Include("Categories").ToList();
                    _categories = context.Categories.ToList();

                    var allCategories = new Categories { Id = 0, Name = "Все категории" };
                    _categories.Insert(0, allCategories);

                    cbCategories.ItemsSource = _categories;
                    cbCategories.SelectedIndex = 0;

                    ApplyFiltersAndSort();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                //loadingOverlay.Visibility = Visibility.Collapsed;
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
                    var currentUser = Application.Current.Properties["CurrentUser"] as Users;

                    using (var context = products_shopEntities.GetContext())
                    {
                        var product = context.Products.FirstOrDefault(p => p.Id == productId);

                        if (product == null)
                        {
                            MessageBox.Show("Товар не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        if (currentUser != null)
                        {
                            var existingCartItem = context.Carts.FirstOrDefault(c => c.UserId == currentUser.Id && c.ProductId == productId);

                            if (existingCartItem != null)
                            {
                                existingCartItem.Quantity += 1;
                            }
                            else
                            {
                                var newCartItem = new Carts
                                {
                                    UserId = currentUser.Id,
                                    ProductId = productId,
                                    Quantity = 1
                                };
                                context.Carts.Add(newCartItem);
                            }

                            context.SaveChanges();
                        }
                        else
                        {
                            if (!Application.Current.Properties.Contains("GuestCart"))
                            {
                                Application.Current.Properties["GuestCart"] = new Dictionary<int, int>();
                            }

                            var guestCart = Application.Current.Properties["GuestCart"] as Dictionary<int, int>;

                            if (guestCart.ContainsKey(productId))
                            {
                                guestCart[productId] += 1;
                            }
                            else
                            {
                                guestCart[productId] = 1;
                            }
                        }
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