using ChudoObuvApp.Helpers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace ChudoObuvApp.Windows
{
    public partial class OrdersWindow : Window
    {
        public OrdersWindow()
        {
            InitializeComponent();
            UserInfoTextBlock.Text = $"{App.CurrentUser.фио} ({App.RoleName})";
            EditOrderButton.Visibility = App.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                List<OrderView> views = new List<OrderView>();
                using (ChudoObuvEntities db = new ChudoObuvEntities())
                {
                    List<Заказы> orders = db.Заказы.Include("Пользователи")
                        .OrderByDescending(z => z.дата_заказа)
                        .ThenByDescending(z => z.id_заказа)
                        .ToList();
                    foreach (Заказы order in orders)
                    {
                        List<Состав_заказа> items = db.Состав_заказа
                            .Include("Товары_на_складе.Товары.Производства")
                            .Include("Товары_на_складе.Размеры")
                            .Where(s => s.id_заказа == order.id_заказа)
                            .ToList();
                        int total = 0;
                        foreach (Состав_заказа item in items)
                        {
                            Товары product = item.Товары_на_складе == null ? null : item.Товары_на_складе.Товары;
                            if (product != null)
                                total += CatalogHelper.GetUnitPrice(db, product, order.дата_заказа) * item.количество;
                        }
                        views.Add(new OrderView
                        {
                            НомерЗаказа = order.id_заказа,
                            ДатаЗаказа = order.дата_заказа,
                            ФИОКлиента = order.Пользователи == null ? "" : order.Пользователи.фио,
                            Сумма = total
                        });
                    }
                }
                OrdersListBox.ItemsSource = views;
                CountTextBlock.Text = $"Всего заказов: {views.Count}";
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError($"Не удалось загрузить список заказов: {ex.Message}.");
            }
        }

        private OrderView GetSelectedOrder()
        {
            return OrdersListBox.SelectedItem as OrderView;
        }

        private void AddOrderButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                new OrderEditWindow().ShowDialog();
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError($"Не удалось добавить заказ: {ex.Message}.");
            }
        }

        private void ViewOrderButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OrderView selected = GetSelectedOrder();
                if (selected == null)
                {
                    MessageHelper.ShowWarning("Выберите заказ из списка, чтобы просмотреть его состав.");
                    return;
                }
                new OrderEditWindow(selected.НомерЗаказа, true).ShowDialog();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError($"Не удалось открыть состав заказа: {ex.Message}.");
            }
        }

        private void EditOrderButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!App.IsAdmin)
                {
                    MessageHelper.ShowWarning("Редактирование заказов доступно только администратору.");
                    return;
                }
                OrderView selected = GetSelectedOrder();
                if (selected == null)
                {
                    MessageHelper.ShowWarning("Выберите заказ из списка, чтобы отредактировать его.");
                    return;
                }
                new OrderEditWindow(selected.НомерЗаказа).ShowDialog();
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError($"Не удалось отредактировать заказ: {ex.Message}.");
            }
        }

        private void DeleteOrderButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OrderView selected = GetSelectedOrder();
                if (selected == null)
                {
                    MessageHelper.ShowWarning("Выберите заказ из списка, чтобы удалить его.");
                    return;
                }
                if (!MessageHelper.Confirm($"Удалить заказ №{selected.НомерЗаказа} от {selected.ДатаЗаказа:dd.MM.yyyy}? Остатки товаров на складе будут увеличены."))
                    return;
                using (ChudoObuvEntities db = new ChudoObuvEntities())
                {
                    Заказы order = db.Заказы.First(z => z.id_заказа == selected.НомерЗаказа);
                    List<Состав_заказа> items = db.Состав_заказа.Where(s => s.id_заказа == order.id_заказа).ToList();
                    foreach (Состав_заказа item in items)
                    {
                        Товары_на_складе stock = db.Товары_на_складе.First(s => s.id_товара_на_складе == item.id_товара_на_складе);
                        stock.количество_на_складе += item.количество;
                        db.Состав_заказа.Remove(item);
                    }
                    db.Заказы.Remove(order);
                    db.SaveChanges();
                }
                MessageHelper.ShowInfo($"Заказ №{selected.НомерЗаказа} удалён. Остатки на складе обновлены.");
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError($"Не удалось удалить заказ: {ex.Message}.");
            }
        }

        private void OrdersListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            ViewOrderButton_Click(sender, new RoutedEventArgs());
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
