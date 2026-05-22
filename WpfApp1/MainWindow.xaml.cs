using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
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
using WpfApp1.Model;

namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Book> allBooks;      
        private List<Book> currentBooks;  

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
            LoadGenres();

        }
     
        private void LoadData()
        {
            allBooks = new List<Book>();

            using (var context = new TEST1Entities())
            {
                var query = from b in context.Books
                            join g in context.Genres on b.GenreId equals g.Id
                            select new Book
                            {
                                Id = b.Id,
                                Title = b.Title,
                                Author = b.Author,
                                Year = b.YearOfPublication ?? 0,
                                Price = b.Price ?? 0,
                                Genre = g.Name
                            };

                allBooks = query.ToList();
            }

            currentBooks = allBooks;
            dataGrid.ItemsSource = currentBooks;
        }

        private void LoadGenres()
        {
            GenreFilterComboBox.Items.Clear();
            GenreFilterComboBox.Items.Add("Все");

            using (var context = new TEST1Entities())
            {
                foreach (var genre in context.Genres.Select(g => g.Name).ToList())
                {
                    GenreFilterComboBox.Items.Add(genre);
                }
            }

            GenreFilterComboBox.SelectedIndex = 0;
        }

        private void UpdateTable()
        {
          
            var result = allBooks;

            string selectedGenre = GenreFilterComboBox.SelectedItem?.ToString();
            if (selectedGenre != null && selectedGenre != "Все")
            {
                result = result.Where(b => b.Genre == selectedGenre).ToList();
            }

            string search = SearchTextBox.Text?.ToLower() ?? "";
            if (!string.IsNullOrEmpty(search))
            {
                result = result.Where(b => b.Title.ToLower().Contains(search) ||
                                          b.Author.ToLower().Contains(search)).ToList();
            }

            currentBooks = result;
            ApplySorting(); 
        }

        private void ApplySorting()
        {
            string sort = (SortComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

            switch (sort)
            {
                case "По названию":
                    currentBooks = currentBooks.OrderBy(b => b.Title).ToList();
                    break;
                case "По году":
                    currentBooks = currentBooks.OrderBy(b => b.Year).ToList();
                    break;
                case "По цене":
                    currentBooks = currentBooks.OrderBy(b => b.Price).ToList();
                    break;
                default:
                    currentBooks = currentBooks.OrderBy(b => b.Id).ToList();
                    break;
            }

            dataGrid.ItemsSource = currentBooks;
        }

       
        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateTable();
        }

       
        private void GenreFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateTable();
        }

     
        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (currentBooks != null)
            {
                ApplySorting();
            }
        }
    }
}