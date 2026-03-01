using System;
using System.Windows;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement.Views
{
    public partial class AuthorEditWindow : Window
    {
        private readonly ApplicationDbContext _context;
        private readonly Author _author;

        public AuthorEditWindow(ApplicationDbContext context, Author author)
        {
            InitializeComponent();
            _context = context;
            _author = author;
            
            if (author.Id != 0)
            {
                Title = "Редактирование автора";
                txtFirstName.Text = author.FirstName;
                txtLastName.Text = author.LastName;
                dpBirthDate.SelectedDate = author.BirthDate;
                txtCountry.Text = author.Country;
            }
            else
            {
                Title = "Добавление автора";
                dpBirthDate.SelectedDate = DateTime.Today;
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Заполните имя и фамилию");
                return;
            }

            _author.FirstName = txtFirstName.Text;
            _author.LastName = txtLastName.Text;
            _author.BirthDate = dpBirthDate.SelectedDate ?? DateTime.Today;
            _author.Country = txtCountry.Text;

            if (_author.Id == 0)
                _context.Authors.Add(_author);

            _context.SaveChanges();
            DialogResult = true;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}