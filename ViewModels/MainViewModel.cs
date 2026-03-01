using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using LibraryManagement.Data;
using LibraryManagement.Models;
using LibraryManagement.Views;
using System;

namespace LibraryManagement.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly ApplicationDbContext _context;
        private ObservableCollection<Book> _books;
        private ObservableCollection<Author> _authors;
        private ObservableCollection<Genre> _genres;
        private Author _selectedAuthor;
        private Genre _selectedGenre;
        private string _searchText;

        public MainViewModel()
        {
            _context = new ApplicationDbContext();
            _context.Database.EnsureCreated();
            
            LoadData();
            
            AddBookCommand = new RelayCommand(AddBook);
            EditBookCommand = new RelayCommand(EditBook, CanEditOrDelete);
            DeleteBookCommand = new RelayCommand(DeleteBook, CanEditOrDelete);
            ManageAuthorsCommand = new RelayCommand(ManageAuthors);
            ManageGenresCommand = new RelayCommand(ManageGenres);
            RefreshCommand = new RelayCommand(LoadData);
        }

        public ObservableCollection<Book> Books
        {
            get => _books;
            set { _books = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Author> Authors
        {
            get => _authors;
            set { _authors = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Genre> Genres
        {
            get => _genres;
            set { _genres = value; OnPropertyChanged(); }
        }

        public Author SelectedAuthor
        {
            get => _selectedAuthor;
            set { _selectedAuthor = value; OnPropertyChanged(); FilterBooks(); }
        }

        public Genre SelectedGenre
        {
            get => _selectedGenre;
            set { _selectedGenre = value; OnPropertyChanged(); FilterBooks(); }
        }

        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); FilterBooks(); }
        }

        public Book SelectedBook { get; set; }

        public ICommand AddBookCommand { get; }
        public ICommand EditBookCommand { get; }
        public ICommand DeleteBookCommand { get; }
        public ICommand ManageAuthorsCommand { get; }
        public ICommand ManageGenresCommand { get; }
        public ICommand RefreshCommand { get; }

        private void LoadData()
        {
            _context.Books.Load();
            _context.Authors.Load();
            _context.Genres.Load();
            
            Authors = new ObservableCollection<Author>(_context.Authors.Local);
            Genres = new ObservableCollection<Genre>(_context.Genres.Local);
            Books = new ObservableCollection<Book>(_context.Books.Local);
        }

        private void FilterBooks()
        {
            var query = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .AsQueryable();

            if (SelectedAuthor != null)
                query = query.Where(b => b.AuthorId == SelectedAuthor.Id);

            if (SelectedGenre != null)
                query = query.Where(b => b.GenreId == SelectedGenre.Id);

            if (!string.IsNullOrWhiteSpace(SearchText))
                query = query.Where(b => b.Title.Contains(SearchText));

            Books = new ObservableCollection<Book>(query.ToList());
        }

        private void AddBook()
        {
            var dialog = new BookWindow(_context, new Book());
            if (dialog.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void EditBook()
        {
            if (SelectedBook != null)
            {
                var dialog = new BookWindow(_context, SelectedBook);
                if (dialog.ShowDialog() == true)
                {
                    LoadData();
                }
            }
        }

        private void DeleteBook()
        {
            if (SelectedBook != null)
            {
                var result = System.Windows.MessageBox.Show(
                    $"Удалить книгу '{SelectedBook.Title}'?",
                    "Подтверждение",
                    System.Windows.MessageBoxButton.YesNo);
                
                if (result == System.Windows.MessageBoxResult.Yes)
                {
                    _context.Books.Remove(SelectedBook);
                    _context.SaveChanges();
                    LoadData();
                }
            }
        }

        private bool CanEditOrDelete()
        {
            return SelectedBook != null;
        }

        private void ManageAuthors()
        {
            var dialog = new AuthorsWindow(_context);
            dialog.ShowDialog();
            LoadData();
        }

        private void ManageGenres()
        {
            var dialog = new GenresWindow(_context);
            dialog.ShowDialog();
            LoadData();
        }
    }

    public class RelayCommand : ICommand
    {
        private Action _execute;
        private Func<bool> _canExecute;

        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object parameter)
        {
            return _canExecute == null || _canExecute();
        }

        public void Execute(object parameter)
        {
            _execute();
        }
    }
}