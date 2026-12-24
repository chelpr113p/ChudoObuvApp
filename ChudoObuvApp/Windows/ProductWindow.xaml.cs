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
    /// Логика взаимодействия для ProductWindow.xaml
    /// </summary>
    public partial class ProductWindow : Window
    {

        private ChudoObuvEntities _db = new ChudoObuvEntities();
        private string[] _sortTypes = new string[]
        {
            "Цена по умолчанию",
            "Цена по убыванию",
            "Цена по возрастанию"
        };

        private List<string> _filterTypes = new List<string>()
        {
            "Все категории"
        };

        public ProductWindow()
        {
            InitializeComponent();
            LoadProducts();
            LoadData();

        }

        //Загрузка данных в комбобоксы и UserNameBlock
        private void LoadData()
        {
            SortCBox.ItemsSource = _sortTypes;
            SortCBox.SelectedIndex = 0;

            var categoty = _db.Категории.ToList();
            foreach(var p in categoty)
                _filterTypes.Add(p.категория);

            FiltrCBox.ItemsSource = _filterTypes;  
            FiltrCBox.SelectedIndex = 0;

            Пользователи user = App.CurrentUser;
            if (user != null)
            {
                UserNameBlock.Text = user.фио;
            }
            else
            {
                SearSortFilt.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadProducts() 
        {

            var products = _db.Товары.ToList();

            // Поиск
            var search = SearchBox.Text.Trim();
            if (search != "")
                products = products.Where(p =>
                    p.наименование_товара.Contains(search) ||
                    p.описание.Contains(search)).ToList();

            // Фильтр по категории
            var category = FiltrCBox.SelectedItem as string;
            if (category != null && category != "Все категории")
                products = products.Where(p => p.Категории.категория == category).ToList();

            // Сортировка
            var sort = SortCBox.SelectedItem as string;
            if (sort == "Цена по возрастанию")
                products = products.OrderBy(p => p.цена).ToList();
            else if (sort == "Цена по убыванию")
                products = products.OrderByDescending(p => p.цена).ToList();

            ProductList.ItemsSource = products;
        }

        private void LogOut_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            new AuthWindow().Show();
            Close();
        }

        private void FiltrCBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadProducts();
        }

        private void SortCBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadProducts();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadProducts();
        }
    }
}
