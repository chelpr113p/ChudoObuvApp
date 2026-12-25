using ChudoObuvApp.Helpers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ChudoObuvApp.Windows
{
    public partial class OrderEditWindow : Window
    {
        private readonly int? _orderId;
        private readonly bool _readOnly;
        private readonly Dictionary<int, int> _oldQuantities = new Dictionary<int, int>();
        private List<OrderPosition> _positions = new List<OrderPosition>();

        public bool CanEdit
        {
            get
            {
                return !_readOnly;
            }
        }

        public OrderEditWindow(int? orderId = null, bool readOnly = false)
        {
            InitializeComponent();
            _orderId = orderId;
            _readOnly = readOnly;
            UserInfoTextBlock.Text = $"{App.CurrentUser.фио} ({App.RoleName})";
            TitleTextBlock.Text = _readOnly ? $"Состав заказа №{orderId}"
                : (orderId.HasValue ? $"Редактирование заказа №{orderId}" : "Новый заказ");
            Title = $"Чудо Обувь — {TitleTextBlock.Text}";
            OrderDatePicker.SelectedDate = DateTime.Today;
            LoadUsers();
            if (_orderId.HasValue)
                LoadOrder();
            else
                Refresh();
            if (_readOnly)
            {
                AddProductButton.Visibility = Visibility.Collapsed;
                SaveButton.Visibility = Visibility.Collapsed;
                ClientComboBox.IsEnabled = false;
                OrderDatePicker.IsEnabled = false;
            }
        }

        private void LoadUsers()
        {
            try
            {
                using (ChudoObuvEntities db = new ChudoObuvEntities())
                    ClientComboBox.ItemsSource = db.Пользователи.OrderBy(u => u.фио).ToList();
                ClientComboBox.SelectedValue = App.CurrentUser.id_пользователя;
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError($"Не удалось загрузить список клиентов: {ex.Message}.");
            }
        }

        private void LoadOrder()
        {
            try
            {
                using (ChudoObuvEntities db = new ChudoObuvEntities())
                {
                    Заказы order = db.Заказы
                        .Include("Состав_заказа.Товары_на_складе.Товары.Производства")
                        .Include("Состав_заказа.Товары_на_складе.Размеры")
                        .First(z => z.id_заказа == _orderId.Value);
                    OrderDatePicker.SelectedDate = order.дата_заказа;
                    ClientComboBox.SelectedValue = order.id_пользователя;
                    foreach (Состав_заказа item in order.Состав_заказа)
                    {
                        Товары_на_складе stock = item.Товары_на_складе;
                        Товары product = stock.Товары;
                        _oldQuantities[stock.id_товара_на_складе] = item.количество;
                        _positions.Add(new OrderPosition
                        {
                            КодСклада = stock.id_товара_на_складе,
                            Наименование = product.наименование_товара,
                            Производство = product.Производства == null ? "" : product.Производства.производство,
                            Размер = stock.Размеры == null ? 0 : stock.Размеры.размер,
                            ЦенаЗаПару = CatalogHelper.GetUnitPrice(db, product, order.дата_заказа),
                            Количество = item.количество,
                            Доступно = stock.количество_на_складе + item.количество
                        });
                    }
                }
                Refresh();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError($"Не удалось загрузить состав заказа: {ex.Message}.");
            }
        }

        private void Refresh()
        {
            PositionListBox.ItemsSource = null;
            PositionListBox.ItemsSource = _positions.ToList();
            TotalTextBlock.Text = $"Итого: {_positions.Sum(p => p.Сумма):N0} ₽";
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                new ProductWindow(SelectProduct).ShowDialog();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError($"Не удалось выбрать товар: {ex.Message}.");
            }
        }

        private void SelectProduct(Товары product)
        {
            new ProductDetailsWindow(product.id_товара, AddPosition).ShowDialog();
        }

        private void AddPosition(OrderPosition position)
        {
            int oldReserved = _oldQuantities.ContainsKey(position.КодСклада) ? _oldQuantities[position.КодСклада] : 0;
            int available = position.Доступно + oldReserved;
            OrderPosition existing = _positions.FirstOrDefault(p => p.КодСклада == position.КодСклада);
            if (existing != null)
            {
                if (existing.Количество + position.Количество > available)
                {
                    MessageHelper.ShowWarning($"Доступно не более {available} пар этой позиции. Укажите меньшее количество.");
                    return;
                }
                existing.Количество += position.Количество;
                existing.Доступно = available;
            }
            else
            {
                position.Доступно = available;
                _positions.Add(position);
            }
            Refresh();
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
                    MessageHelper.ShowWarning($"Доступно не более {position.Доступно} пар этой позиции. Укажите меньшее количество.");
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
                _positions.Remove(position);
                Refresh();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError($"Не удалось удалить позицию: {ex.Message}.");
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!OrderDatePicker.SelectedDate.HasValue)
                {
                    MessageHelper.ShowError("Укажите дату заказа.");
                    OrderDatePicker.Focus();
                    return;
                }
                if (ClientComboBox.SelectedValue == null)
                {
                    MessageHelper.ShowError("Выберите клиента из списка пользователей.");
                    ClientComboBox.Focus();
                    return;
                }
                if (_positions.Count == 0)
                {
                    MessageHelper.ShowWarning("Добавьте хотя бы одну товарную позицию перед сохранением заказа.");
                    return;
                }
                int orderId;
                using (ChudoObuvEntities db = new ChudoObuvEntities())
                {
                    foreach (OrderPosition position in _positions)
                    {
                        Товары_на_складе stock = db.Товары_на_складе.FirstOrDefault(s => s.id_товара_на_складе == position.КодСклада);
                        int oldReserved = _oldQuantities.ContainsKey(position.КодСклада) ? _oldQuantities[position.КодСклада] : 0;
                        if (stock == null || stock.количество_на_складе + oldReserved < position.Количество)
                            throw new InvalidOperationException($"Недостаточно пар «{position.Наименование}» размера {position.Размер:0.##} на складе.");
                    }
                    Заказы order;
                    if (_orderId.HasValue)
                    {
                        order = db.Заказы.First(z => z.id_заказа == _orderId.Value);
                        order.дата_заказа = OrderDatePicker.SelectedDate.Value.Date;
                        order.id_пользователя = (int)ClientComboBox.SelectedValue;
                        List<Состав_заказа> oldItems = db.Состав_заказа.Where(s => s.id_заказа == order.id_заказа).ToList();
                        foreach (Состав_заказа item in oldItems)
                        {
                            Товары_на_складе stock = db.Товары_на_складе.First(s => s.id_товара_на_складе == item.id_товара_на_складе);
                            stock.количество_на_складе += item.количество;
                            db.Состав_заказа.Remove(item);
                        }
                    }
                    else
                    {
                        order = new Заказы
                        {
                            id_заказа = CatalogHelper.NextOrderId(db),
                            дата_заказа = OrderDatePicker.SelectedDate.Value.Date,
                            id_пользователя = (int)ClientComboBox.SelectedValue
                        };
                        db.Заказы.Add(order);
                    }
                    int itemId = CatalogHelper.NextOrderItemId(db);
                    foreach (OrderPosition position in _positions)
                    {
                        Товары_на_складе stock = db.Товары_на_складе.First(s => s.id_товара_на_складе == position.КодСклада);
                        stock.количество_на_складе -= position.Количество;
                        db.Состав_заказа.Add(new Состав_заказа
                        {
                            id_товара_в_заказе = itemId++,
                            id_заказа = order.id_заказа,
                            id_товара_на_складе = position.КодСклада,
                            количество = position.Количество
                        });
                    }
                    db.SaveChanges();
                    orderId = order.id_заказа;
                }
                MessageHelper.ShowInfo($"Заказ №{orderId} сохранён. Остатки на складе обновлены.");
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError($"Не удалось сохранить заказ: {ex.Message}. Проверьте данные и повторите попытку.");
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
