using System.Windows;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement.Views
{
    public partial class GenreEditWindow : Window
    {
        private readonly ApplicationDbContext _context;
        private readonly Genre _genre;

        public GenreEditWindow(ApplicationDbContext context, Genre genre)
        {
            InitializeComponent();
            _context = context;
            _genre = genre;
            
            if (genre.Id != 0)
            {
                Title = "Редактирование жанра";
                txtName.Text = genre.Name;
                txtDescription.Text = genre.Description;
            }
            else
            {
                Title = "Добавление жанра";
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название жанра");
                return;
            }

            _genre.Name = txtName.Text;
            _genre.Description = txtDescription.Text;

            if (_genre.Id == 0)
                _context.Genres.Add(_genre);

            _context.SaveChanges();
            DialogResult = true;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}