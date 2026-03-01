using System.Linq;
using System.Windows;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement.Views
{
    public partial class BookWindow : Window
    {
        private readonly ApplicationDbContext _context;
        private readonly Book _book;

        public BookWindow(ApplicationDbContext context, Book book)
        {
            InitializeComponent();
            _context = context;
            _book = book;
            
            LoadData();
            
            if (book.Id != 0)
            {
                Title = "Редактирование книги";
                txtTitle.Text = book.Title;
                cmbAuthor.SelectedValue = book.AuthorId;
                cmbGenre.SelectedValue = book.GenreId;
                txtYear.Text = book.PublishYear.ToString();
                txtISBN.Text = book.ISBN;
                txtQuantity.Text = book.QuantityInStock.ToString();
            }
            else
            {
                Title = "Добавление книги";
            }
        }

        private void LoadData()
        {
            cmbAuthor.ItemsSource = _context.Authors.ToList();
            cmbGenre.ItemsSource = _context.Genres.ToList();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название книги");
                return;
            }

            _book.Title = txtTitle.Text;
            _book.AuthorId = (int)cmbAuthor.SelectedValue;
            _book.GenreId = (int)cmbGenre.SelectedValue;
            _book.PublishYear = int.Parse(txtYear.Text);
            _book.ISBN = txtISBN.Text;
            _book.QuantityInStock = int.Parse(txtQuantity.Text);

            if (_book.Id == 0)
                _context.Books.Add(_book);

            _context.SaveChanges();
            DialogResult = true;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}