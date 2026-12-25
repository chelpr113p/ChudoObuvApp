using ChudoObuvApp.Helpers;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;

namespace ChudoObuvApp.Windows
{
    public partial class AuthWindow : Window
    {
        public AuthWindow()
        {
            InitializeComponent();
            LoginTextBox.Focus();
        }

        private void AuthButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string login = LoginTextBox.Text.Trim();
                if (login == "")
                {
                    MessageHelper.ShowError("Введите логин из списка пользователей системы, затем нажмите «Авторизоваться».");
                    return;
                }
                using (ChudoObuvEntities db = new ChudoObuvEntities())
                {
                    Пользователи user = db.Пользователи.Include("Роли").FirstOrDefault(u => u.логин == login);
                    if (user == null)
                    {
                        MessageHelper.ShowError($"Пользователь с логином «{login}» отсутствует.");
                        return;
                    }
                    App.CurrentUser = user;
                }
                App.CurrentOrder.Clear();
                new ProductWindow().Show();
                Close();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError($"Не удалось выполнить вход: {ex.Message}. Проверьте подключение к базе данных и повторите попытку.");
            }
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                App.CurrentUser = null;
                App.CurrentOrder.Clear();
                new ProductWindow().Show();
                Close();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError($"Не удалось открыть каталог: {ex.Message}.");
            }
        }
    }
}
