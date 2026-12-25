using ChudoObuvApp.Helpers;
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

namespace ChudoObuvApp.Windows
{
    /// <summary>
    /// Логика взаимодействия для AuthWindow.xaml
    /// </summary>
    public partial class AuthWindow : Window
    {
        private ChudoObuvEntities _db = new ChudoObuvEntities();
        private MessageHelper _mh = new MessageHelper();
        public AuthWindow()
        {
            InitializeComponent();
        }

        private void AuthBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string login = LoginBox.Text;
                var user = _db.Пользователи.Where(u => u.логин == login).FirstOrDefault();

                if (user == null)
                {
                    _mh.ShowError("Введен не правильный логин");
                    return;
                }

                App.CurrentUser = user;
                new ProductWindow().Show();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при авторизации:\n{ex.Message}\n\n{ex.StackTrace}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Guest_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                new ProductWindow().Show();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии каталога:\n{ex.Message}\n\n{ex.StackTrace}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
