using ChudoObuvApp.Helpers;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ChudoObuvApp.Windows
{
    public partial class OrderWindow : Window
    {
        public OrderWindow()
        {
            InitializeComponent();
            UserInfoTextBlock.Text = App.CurrentUser == null ? "Гость" : App.CurrentUser.фио;
            Refresh();
        }

        private void Refresh()
        {
            OrderPositionsListBox.ItemsSource = null;
            OrderPositionsListBox.ItemsSource = App.CurrentOrder.ToList();
            TotalTextBlock.Text = $"Итого: {App.CurrentOrder.Sum(p => p.Сумма):N0} ₽";
        }

        private void QuantityTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9]+$");
        }

        private void QuantityTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            try
            {
                TextBox box = sender as TextBox;
                OrderPosition position = box == null ? null : box.Tag as OrderPosition;
                if (position == null)
                    return;
                int quantity;
                if (!int.TryParse(box.Text, out quantity) || quantity <= 0)
                {
                    MessageHelper.ShowError("Количество должно быть целым положительным числом. Введите корректное значение.");
                    box.Text = position.Количество.ToString();
                    return;
                }
                if (quantity > position.Доступно)
                {
                    MessageHelper.ShowWarning($"На складе доступно не более {position.Доступно} пар этой позиции. Укажите меньшее количество.");
                    box.Text = position.Количество.ToString();
                    return;
                }
                position.Количество = quantity;
                Refresh();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError($"Не удалось изменить количество: {ex.Message}.");
            }
        }

        private void RemovePositionButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button button = sender as Button;
                OrderPosition position = button == null ? null : button.Tag as OrderPosition;
                if (position == null)
                    return;
                if (!MessageHelper.Confirm($"Удалить позицию «{position.НазваниеПозиции}» из заказа?"))
                    return;
                App.CurrentOrder.Remove(position);
                Refresh();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError($"Не удалось удалить позицию: {ex.Message}.");
            }
        }

        private void ConfirmOrderButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (App.CurrentUser == null)
                {
                    MessageHelper.ShowError("Для подтверждения заказа авторизуйтесь по логину.");
                    return;
                }
                if (App.CurrentOrder.Count == 0)
                {
                    MessageHelper.ShowWarning("Заказ пуст. Добавьте хотя бы одну товарную позицию перед подтверждением.");
                    return;
                }
                int orderId;
                using (ChudoObuvEntities db = new ChudoObuvEntities())
                {
                    foreach (OrderPosition position in App.CurrentOrder)
                    {
                        Товары_на_складе stock = db.Товары_на_складе.FirstOrDefault(s => s.id_товара_на_складе == position.КодСклада);
                        if (stock == null || stock.количество_на_складе < position.Количество)
                            throw new InvalidOperationException($"Недостаточно пар «{position.Наименование}» размера {position.Размер:0.##} на складе. Измените количество или удалите позицию.");
                    }
                    orderId = CatalogHelper.NextOrderId(db);
                    int itemId = CatalogHelper.NextOrderItemId(db);
                    Заказы order = new Заказы
                    {
                        id_заказа = orderId,
                        дата_заказа = DateTime.Today,
                        id_пользователя = App.CurrentUser.id_пользователя
                    };
                    db.Заказы.Add(order);
                    foreach (OrderPosition position in App.CurrentOrder)
                    {
                        Товары_на_складе stock = db.Товары_на_складе.First(s => s.id_товара_на_складе == position.КодСклада);
                        stock.количество_на_складе -= position.Количество;
                        Состав_заказа item = new Состав_заказа
                        {
                            id_товара_в_заказе = itemId++,
                            id_заказа = orderId,
                            id_товара_на_складе = position.КодСклада,
                            количество = position.Количество
                        };
                        db.Состав_заказа.Add(item);
                    }
                    db.SaveChanges();
                }
                App.CurrentOrder.Clear();
                MessageHelper.ShowInfo($"Заказ №{orderId} оформлен на {DateTime.Today:dd.MM.yyyy}. Остатки товаров на складе обновлены.");
                Close();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError($"Не удалось оформить заказ: {ex.Message}. Проверьте остатки и повторите попытку.");
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
