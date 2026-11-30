using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace MovieApp
{
    public partial class MainWindow : Window
    {
        private List<Movie> movies;

        public MainWindow()
        {
            InitializeComponent();

            movies = new List<Movie>
            {
                new Movie { Title = "Гарри Поттер", Genre = "Фантастика", Description = "Мальчик узнает что он волшебник", Price = "500 руб." },
                new Movie { Title = "Терминатор 2", Genre = "Боевик", Description = "Робот из будущего защищает мальчика", Price = "400 руб." },
                new Movie { Title = "Аватар", Genre = "Фантастика", Description = "Синие человечки на другой планете", Price = "550 руб." },
                new Movie { Title = "Джентльмены", Genre = "Комедия", Description = "Крутые парни и криминал", Price = "350 руб." },
                new Movie { Title = "Джон Уик", Genre = "Боевик", Description = "Киллер мстит за собаку", Price = "300 руб." },
                new Movie { Title = "Колобок", Genre = "Мультфильм", Description = "Круглый хлеб убегает от деда и бабы", Price = "100 руб." },
                new Movie { Title = "Шрек", Genre = "Мультфильм", Description = "Зеленый огр спасает принцессу", Price = "250 руб." }
            };

            MoviesListBox.ItemsSource = movies;
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            string searchStr = SearchTextBox.Text.Trim();
            string selectedGenre = (GenreComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

            var result = movies.Where(m =>
                (m.Title.Contains(searchStr, StringComparison.CurrentCultureIgnoreCase) ||
                 m.Description.Contains(searchStr, StringComparison.CurrentCultureIgnoreCase)) &&
                (selectedGenre == "Все жанры" || m.Genre == selectedGenre)
            ).ToList();

            MoviesListBox.ItemsSource = result;
        }
    }
}