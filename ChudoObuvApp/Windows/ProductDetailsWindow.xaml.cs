using ChudoObuvApp.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ChudoObuvApp.Windows
{
    public partial class ProductDetailsWindow : Window
    {
        private readonly int _productId;
        private readonly Action<OrderPosition> _onAdd;
        private Товары _product;

        public ProductDetailsWindow(int productId, Action<OrderPosition> onAdd = null)
        {
            InitializeComponent();
            _productId = productId;
            _onAdd = onAdd;
            UserInfoTextBlock.Text = App.CurrentUser == null ? "Гость" : App.CurrentUser.фио;
            LoadProduct();
        }

        private void LoadProduct()
        {
            try
            {
                using (ChudoObuvEntities db = new ChudoObuvEntities())
                {
                    _product = CatalogHelper.LoadProducts(db).FirstOrDefault(p => p.id_товара == _productId);
                    if (_product == null)
                    {
                        MessageHelper.ShowError("Выбранный товар не найден в базе данных. Обновите каталог и повторите попытку.");
                        Close();
                        return;
                    }
                    DataContext = _product;
                    NameTextBlock.Text = _product.наименование_товара;
                    CategoryTextBlock.Text = _product.Категории == null ? "" : _product.Категории.категория;
                    ManufacturerTextBlock.Text = _product.Производства == null ? "" : _product.Производства.производство;
                    CompositionTextBlock.Text = _product.состав;
                    DescriptionTextBlock.Text = _product.описание;
                    StockTextBlock.Text = $"{_product.НаличиеТекст} — {_product.ОбщееКоличество} пар";
                    PriceTextBlock.Text = $"{_product.ЦенаСоСкидкой:N0} ₽";
                    OldPriceTextBlock.Visibility = _product.ЕстьСкидка ? Visibility.Visible : Visibility.Collapsed;
                    DiscountTextBlock.Visibility = _product.ЕстьСкидка ? Visibility.Visible : Visibility.Collapsed;
                    if (_product.ЕстьСкидка)
                    {
                        OldPriceTextBlock.Text = $"{_product.цена:N0} ₽";
                        DiscountTextBlock.Text = $"Скидка {_product.СкидкаПроцент}%";
                    }
                    List<SizeOption> options = _product.Товары_на_складе
                        .Where(s => s.количество_на_складе > 0)
                        .OrderBy(s => s.Размеры == null ? 0 : s.Размеры.размер)
                        .Select(s => new SizeOption
                        {
                            КодСклада = s.id_товара_на_складе,
                            Размер = s.Размеры == null ? 0 : s.Размеры.размер,
                            Остаток = s.количество_на_складе
                        }).ToList();
                    SizeComboBox.ItemsSource = options;
                    if (options.Count > 0)
                        SizeComboBox.SelectedIndex = 0;
                    else
                    {
                        AddToOrderButton.IsEnabled = false;
                        HintTextBlock.Text = "Нет доступных размеров для заказа.";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError($"Не удалось загрузить данные товара: {ex.Message}.");
            }
        }

        private void QuantityTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9]+$");
        }

        private void SizeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            HintTextBlock.Text = "";
        }

        private void AddToOrderButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (App.CurrentUser == null && _onAdd == null)
                {
                    MessageHelper.ShowInfo("Для оформления заказа авторизуйтесь по логину.");
                    return;
                }
                SizeOption size = SizeComboBox.SelectedItem as SizeOption;
                if (size == null)
                {
                    MessageHelper.ShowWarning("Выберите доступный размер обуви из списка.");
                    return;
                }
                int quantity;
                if (!int.TryParse(QuantityTextBox.Text, out quantity) || quantity <= 0)
                {
                    MessageHelper.ShowError("Введите целое положительное количество пар (например, 1 или 2).");
                    QuantityTextBox.Focus();
                    return;
                }
                if (quantity > size.Остаток)
                {
                    MessageHelper.ShowWarning($"На складе доступно только {size.Остаток} пар размера {size.Размер:0.##}. Укажите меньшее количество.");
                    QuantityTextBox.Focus();
                    return;
                }
                OrderPosition position = new OrderPosition
                {
                    КодСклада = size.КодСклада,
                    Наименование = _product.наименование_товара,
                    Производство = _product.Производства == null ? "" : _product.Производства.производство,
                    Размер = size.Размер,
                    ЦенаЗаПару = _product.ЦенаСоСкидкой,
                    Количество = quantity,
                    Доступно = size.Остаток
                };
                if (_onAdd != null)
                {
                    _onAdd(position);
                    Close();
                    return;
                }
                OrderPosition existing = App.CurrentOrder.FirstOrDefault(p => p.КодСклада == position.КодСклада);
                if (existing != null)
                {
                    if (existing.Количество + quantity > size.Остаток)
                    {
                        MessageHelper.ShowWarning($"В заказе уже есть {existing.Количество} пар этого размера. Доступно всего {size.Остаток} пар.");
                        return;
                    }
                    existing.Количество += quantity;
                    existing.Доступно = size.Остаток;
                }
                else
                    App.CurrentOrder.Add(position);
                MessageHelper.ShowInfo("Товар добавлен в заказ. Нажмите «Оформить заказ» для подтверждения.");
                Close();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError($"Не удалось добавить товар в заказ: {ex.Message}.");
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
