using System.Linq;
using System.Windows;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement.Views
{
    public partial class GenresWindow : Window
    {
        private readonly ApplicationDbContext _context;

        public GenresWindow(ApplicationDbContext context)
        {
            InitializeComponent();
            _context = context;
            LoadData();
        }

        private void LoadData()
        {
            dgGenres.ItemsSource = _context.Genres.ToList();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new GenreEditWindow(_context, new Genre()); 
            if (dialog.ShowDialog() == true)
                LoadData();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            var genre = dgGenres.SelectedItem as Genre;
            if (genre != null)
            {
                var dialog = new GenreEditWindow(_context, genre);
                if (dialog.ShowDialog() == true)
                    LoadData();
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            var genre = dgGenres.SelectedItem as Genre;
            if (genre != null)
            {
                var result = MessageBox.Show($"Удалить жанр {genre.Name}?", "Подтверждение", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    _context.Genres.Remove(genre);
                    _context.SaveChanges();
                    LoadData();
                }
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}