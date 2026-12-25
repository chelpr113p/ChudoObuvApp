using ChudoObuvApp.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ChudoObuvApp.Windows
{
    public partial class ProductWindow : Window
    {
        private readonly Action<Товары> _onProductSelected;
        private readonly List<string> _sortTypes = new List<string>
        {
            "Цена по умолчанию",
            "Цена по убыванию",
            "Цена по возрастанию"
        };
        private readonly List<string> _filterTypes = new List<string>
        {
            "Все категории"
        };
        private List<Товары> _allProducts = new List<Товары>();

        public ProductWindow(Action<Товары> onProductSelected = null)
        {
            InitializeComponent();
            _onProductSelected = onProductSelected;
            LoadData();
            LoadProducts();
        }

        private void LoadData()
        {
            try
            {
                PriceSortComboBox.ItemsSource = _sortTypes;
                PriceSortComboBox.SelectedIndex = 0;

                using (ChudoObuvEntities db = new ChudoObuvEntities())
                {
                    foreach (Категории category in db.Категории.OrderBy(c => c.категория).ToList())
                        _filterTypes.Add(category.категория);
                }
                CategoryFilterComboBox.ItemsSource = _filterTypes;
                CategoryFilterComboBox.SelectedIndex = 0;

                UserInfoTextBlock.Text = App.CurrentUser == null ? "Гость" : $"{App.CurrentUser.фио} ({App.RoleName})";
                bool isGuest = App.CurrentUser == null && _onProductSelected == null;
                FilterBorder.Visibility = isGuest ? Visibility.Collapsed : Visibility.Visible;
                OrdersButton.Visibility = _onProductSelected == null && App.IsManager ? Visibility.Visible : Visibility.Collapsed;
                UpdateButtons();
                if (_onProductSelected != null)
                    FooterTextBlock.Text = "Выберите товар для добавления в заказ";
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError($"Не удалось загрузить данные каталога: {ex.Message}.");
            }
        }

        private void UpdateButtons()
        {
            CartButton.Visibility = _onProductSelected == null && App.CurrentUser != null && App.CurrentOrder.Count > 0
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private void LoadProducts()
        {
            try
            {
                using (ChudoObuvEntities db = new ChudoObuvEntities())
                    _allProducts = CatalogHelper.LoadProducts(db);

                List<Товары> products = _allProducts.ToList();
                string search = SearchTextBox.Text.Trim();
                string category = CategoryFilterComboBox.SelectedItem as string;
                string sort = PriceSortComboBox.SelectedItem as string;

                if (search != "")
                    products = products.Where(p => p.наименование_товара.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0
                        || p.описание.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

                if (category != null && category != "Все категории")
                    products = products.Where(p => p.Категории != null && p.Категории.категория == category).ToList();

                if (sort == "Цена по возрастанию")
                    products = products.OrderBy(p => p.ЦенаСоСкидкой).ToList();
                else if (sort == "Цена по убыванию")
                    products = products.OrderByDescending(p => p.ЦенаСоСкидкой).ToList();

                ProductItemsControl.ItemsSource = products;
                CountTextBlock.Text = $"Выведено: {products.Count} из {_allProducts.Count}";
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError($"Не удалось загрузить список товаров: {ex.Message}.");
            }
        }

        private void ProductBorder_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                Border border = sender as Border;
                Товары product = border == null ? null : border.DataContext as Товары;
                if (product == null)
                    return;
                if (_onProductSelected != null)
                {
                    _onProductSelected(product);
                    Close();
                    return;
                }
                if (App.CurrentUser == null)
                {
                    MessageHelper.ShowInfo("Просмотр каталога доступен гостю. Для оформления заказа авторизуйтесь по логину.");
                    return;
                }
                new ProductDetailsWindow(product.id_товара).ShowDialog();
                LoadProducts();
                UpdateButtons();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError($"Не удалось открыть данные товара: {ex.Message}.");
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadProducts();
        }

        private void CategoryFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadProducts();
        }

        private void PriceSortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadProducts();
        }

        private void CartButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                new OrderWindow().ShowDialog();
                LoadProducts();
                UpdateButtons();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError($"Не удалось открыть оформление заказа: {ex.Message}.");
            }
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                new OrdersWindow().ShowDialog();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError($"Не удалось открыть список заказов: {ex.Message}.");
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_onProductSelected == null)
                    new AuthWindow().Show();
                Close();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError($"Не удалось вернуться к экрану входа: {ex.Message}.");
            }
        }
    }
}
