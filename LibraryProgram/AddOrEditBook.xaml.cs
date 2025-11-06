using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;


namespace LibraryProgram
{
    /// <summary>
    /// Логика взаимодействия для AddOrEditBook.xaml
    /// </summary>
    public partial class AddOrEditBook : Window
    {
        private int? idBook; // Идентификатор книги
        private MyDatabaseContext dataBaseContext = new MyDatabaseContext(); // Контекст базы данных 
        public AddOrEditBook(int? idBook = null)
        {
            InitializeComponent();

            this.idBook = idBook;

            // Загружаем данные при открытии окна           
            LoadGenres();
            LoadPublishers();
            LoadCovers();

            // Если idBook передано, редактируем книгу
            if (idBook.HasValue)
            {
                LoadBookDetails(idBook.Value);
            }
           
        }

        // Загружает данные книги для редактирования по её id
        private void LoadBookDetails(int idBook)
        {
            try
            {
                var book = dataBaseContext.Books
                    .Where(b => b.idBooks == idBook)
                    .Include(b => b.Genres)  // Загружаем связанные данные о жанре
                    .Include(b => b.Publishers) // Загружаем связанные данные о издательстве
                    .Include(b => b.Covers)  // Загружаем связанные данные о типе обложки
                    .Include(b => b.BookAuthors)  // Загружаем промежуточную таблицу BookAuthors
                    .FirstOrDefault();

                if (book != null)
                {
                    // Заполняем текстовые поля и комбобоксы данными о книге
                    bookTitleTextBox.Text = book.booksTitle;
                    isbnTextBox.Text = book.ISBN;
                    publishedYearTextBox.Text = book.publishedYear.ToString();
                    pageCountTextBox.Text = book.pageCount.ToString();

                    genreComboBox.SelectedItem = book.Genres;
                    publisherComboBox.SelectedItem = book.Publishers;
                    coverComboBox.SelectedItem = book.Covers;

                    // Формируем и отображаем список авторов книги
                    var authorsForBook = book.BookAuthors
                                             .Select(ba => ba.Authors)
                                             .Select(a => $"{a.surnameAuthors} {a.nameAuthors} {a.patronymicAuthors}")
                                             .ToList();
                   
                    AuthorsList.ItemsSource = authorsForBook;
                }
            }
            catch (Exception ex)
            {
                // Обрабатываем возможные ошибки при загрузке данных
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Загружает список авторов для книги по её id
        private void LoadAuthorsForBook(int bookId)
        {
            var authorsForBook = dataBaseContext.BookAuthors
                .Where(ba => ba.idBooks == bookId)
                .Select(ba => ba.Authors)
                .Select(a => a.surnameAuthors + " " + a.nameAuthors + " " + a.patronymicAuthors)
                .ToList();

            AuthorsList.ItemsSource = authorsForBook;
        }

        // Загружает список жанров для комбобокса
        private void LoadGenres()
        {
            var genres = dataBaseContext.Genres.ToList();
            genreComboBox.ItemsSource = genres;
            genreComboBox.DisplayMemberPath = "nameGenres";
        }

        // Загружает список издателей для комбобокса
        private void LoadPublishers()
        {
            var publishers = dataBaseContext.Publishers.ToList();
            publisherComboBox.ItemsSource = publishers;
            publisherComboBox.DisplayMemberPath = "namePublishers";
        }

        // Загружает список типов обложек для комбобокса
        private void LoadCovers()
        {
            var covers = dataBaseContext.Covers.ToList();
            coverComboBox.ItemsSource = covers;
            coverComboBox.DisplayMemberPath = "coverType";
        }

        // Валидация на заполнение обязательных полей
        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(bookTitleTextBox.Text) ||
                string.IsNullOrWhiteSpace(isbnTextBox.Text) ||
                string.IsNullOrWhiteSpace(publishedYearTextBox.Text) ||
                string.IsNullOrWhiteSpace(pageCountTextBox.Text) ||
                genreComboBox.SelectedItem == null ||
                publisherComboBox.SelectedItem == null ||
                coverComboBox.SelectedItem == null)
            {
                MessageBox.Show("Все поля должны быть заполнены.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            return true;
        }

        // Обработчик кнопки "Сохранить", проверяет поля и сохраняет книгу
        private void SaveButtonClick(object sender, RoutedEventArgs e)
        {
            if (!ValidateFields()) return;

            if (!ValidatePublishedYear())
            {
                MessageBox.Show("Год издания должен состоять из 4 цифр.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (idBook.HasValue)
            {
                // Если idBook передано, редактируем существующую книгу
                EditBook();
            }
            else
            {
                // Если idBook не передано, добавляем новую книгу
                AddNewBook();
            }
        }

        // Редактирование данных существующей книги
        private void EditBook()
        {
            var book = dataBaseContext.Books.FirstOrDefault(b => b.idBooks == idBook.Value);

            if (book != null)
            {
                // Обновляем данные книги
                book.booksTitle = bookTitleTextBox.Text;
                book.ISBN = isbnTextBox.Text;
                book.publishedYear = int.Parse(publishedYearTextBox.Text);
                book.pageCount = int.Parse(pageCountTextBox.Text);

                // Обновляем связанные данные: жанр, издателя и тип обложки
                book.Genres = genreComboBox.SelectedItem as Genres;
                book.Publishers = publisherComboBox.SelectedItem as Publishers;
                book.Covers = coverComboBox.SelectedItem as Covers;

                // Сохраняем изменения в базе данных
                dataBaseContext.SaveChanges();
                MessageBox.Show("Книга успешно отредактирована.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // Добавление новой книги в базу данных
        private void AddNewBook()
        {          

            Books newBook = new Books
            {
                booksTitle = bookTitleTextBox.Text,
                ISBN = isbnTextBox.Text,
                publishedYear = int.Parse(publishedYearTextBox.Text),
                pageCount = int.Parse(pageCountTextBox.Text),
                Genres = genreComboBox.SelectedItem as Genres,
                Publishers = publisherComboBox.SelectedItem as Publishers,
                Covers = coverComboBox.SelectedItem as Covers
            };

            // Добавляем книгу в базу данных
            dataBaseContext.Books.Add(newBook);
            dataBaseContext.SaveChanges();

            MessageBox.Show("Книга успешно добавлена.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            // Обновляем id книги и открываем окно для добавления авторов
            idBook = newBook.idBooks; // Обновляем idBook
           
            if (idBook.HasValue)
            {
                AddBookAuthors addAuthorWindow = new AddBookAuthors(idBook);
                addAuthorWindow.ShowDialog();

                // После добавления авторов обновляем список авторов
                LoadAuthorsForBook(idBook.Value); // Обновляем список авторов
            }
        }

        // Валидация года издания (должен состоять из 4 цифр)
        private bool ValidatePublishedYear()
        {
            return int.TryParse(publishedYearTextBox.Text, out int year) && publishedYearTextBox.Text.Length == 4;
        }

        // Открытие окна для добавления авторов
        private void AddAuthorsButtonClick(object sender, RoutedEventArgs e)
        {
            // Открываем окно для добавления авторов, передавая ID книги
            AddBookAuthors addAuthorWindow = new AddBookAuthors(idBook);
            addAuthorWindow.ShowDialog();

            // После добавления автора обновляем список авторов
            if (idBook.HasValue)
            {
               
                LoadAuthorsForBook(idBook.Value);
            }
           
        }

        // Валидация ввода только цифр для поля "Год издания"
        private void PublishedYearTextBoxPreviewTextInput(object sender, TextCompositionEventArgs e)
        {           
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9]$");
        }

        // Валидация ввода только цифр для поля "Количество страниц"
        private void PageCountTextBoxPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9]+$");
        }
    }
}
