using System.Linq;
using System.Windows;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement.Views
{
    public partial class AuthorsWindow : Window
    {
        private readonly ApplicationDbContext _context;

        public AuthorsWindow(ApplicationDbContext context)
        {
            InitializeComponent();
            _context = context;
            LoadData();
        }

        private void LoadData()
        {
            dgAuthors.ItemsSource = _context.Authors.ToList();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AuthorEditWindow(_context, new Author()); 
            if (dialog.ShowDialog() == true)
                LoadData();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            var author = dgAuthors.SelectedItem as Author;
            if (author != null)
            {
                var dialog = new AuthorEditWindow(_context, author);
                if (dialog.ShowDialog() == true)
                    LoadData();
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            var author = dgAuthors.SelectedItem as Author;
            if (author != null)
            {
                var result = MessageBox.Show($"Удалить автора {author.FullName}?", "Подтверждение", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    _context.Authors.Remove(author);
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