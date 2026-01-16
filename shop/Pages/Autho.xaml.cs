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
            try
            {
                // Очищаем пользователя
                Application.Current.Properties.Remove("CurrentUserId");
                Application.Current.Properties.Remove("CurrentUserName");
                Application.Current.Properties.Remove("CurrentUser");

                var mainWindow = Application.Current.MainWindow as MainWindow;
                if (mainWindow != null)
                {
                    mainWindow.SetUserInfo("Гость");
                    mainWindow.UpdateAuthStatus();
                    mainWindow.MainFrame.Navigate(new ShopView());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            string login = tbLogin.Text.Trim();
            string password = tbPassword.Password.Trim();
            string hashPassword = Hash.HashPassword(password);

            Users user = null;

            try
            {
                // Используем локальный контекст с using для правильного освобождения
                using (var context = new products_shopEntities())
                {
                    user = context.Users
                        .AsNoTracking() // Используем AsNoTracking для чтения
                        .FirstOrDefault(p => p.Username == login && p.PasswordHash == hashPassword);
                }

                if (user != null)
                {
                    // Важно: сохраняем только ID пользователя, а не весь объект
                    Application.Current.Properties["CurrentUserId"] = user.Id;
                    Application.Current.Properties["CurrentUserName"] = user.Username;

                    // Загружаем полный объект пользователя, если нужен
                    using (var context = new products_shopEntities())
                    {
                        var fullUser = context.Users.Find(user.Id);
                        Application.Current.Properties["CurrentUser"] = fullUser;
                    }

                    // Обновляем главное окно
                    var mainWindow = Application.Current.MainWindow as MainWindow;
                    if (mainWindow != null)
                    {
                        mainWindow.UpdateAuthStatus();
                        mainWindow.MainFrame.Navigate(new ShopView());
                    }
                }
                else
                {
                    MessageBox.Show("Вы ввели неверно логин или пароль!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка авторизации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void btnRegistration_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Application.Current.MainWindow as MainWindow;
            if (mainWindow != null)
            {
                mainWindow.MainFrame.Navigate(new Registration());
            }
        }
    }
}
