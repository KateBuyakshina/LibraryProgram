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

namespace LibraryProgram
{
    /// <summary>
    /// Логика взаимодействия для InformationAboutBooks.xaml
    /// </summary>
    public partial class InformationAboutBooks : Window
    {
        private MyDatabaseContext dataBaseContext = new MyDatabaseContext();
        public InformationAboutBooks()
        {
            InitializeComponent();
            LoadBooksList(); // Загрузка списка книг
        }

        // Метод для загрузки списка книг из базы данных и отображения в интерфейсе
        private void LoadBooksList()
        {
            try
            {
                // Переинициализация контекста данных, чтобы всегда использовать актуальные данные
                dataBaseContext = new MyDatabaseContext();

                // Загрузка списка книг, включая связанные данные о издателях, жанрах, обложках и авторах
                var booksList = dataBaseContext.Books
                    .Where(b => b.Publishers != null && b.Genres != null && b.Covers != null)
                    .AsEnumerable() 
                    .Select(b => new
                    {
                        b.idBooks,
                        b.booksTitle,
                        b.ISBN,
                        b.publishedYear,
                        b.pageCount,
                        Publishers = b.Publishers.namePublishers,
                        Genres = b.Genres.nameGenres,
                        Covers = b.Covers.coverType,
                        FullNameAuthors = b.BookAuthors.Any()
                            ? string.Join(", ", b.BookAuthors.Select(ba => $"{ba.Authors.surnameAuthors} {ba.Authors.nameAuthors} {ba.Authors.patronymicAuthors}"))
                            : "Неизвестный автор"
                    })
                    .ToList();

                BooksList.ItemsSource = null;  // Очищаем список перед обновлением
                BooksList.ItemsSource = booksList;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке списка книг: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик для добавления новой книги
        private void AddBookButtonClick(object sender, RoutedEventArgs e)
        {
            AddOrEditBook addOrEditBookWindow = new AddOrEditBook();
            addOrEditBookWindow.ShowDialog();

            // Перезагружаем список книг после добавления
            LoadBooksList();
        }

        // Обработчик для редактирования выбранной книги
        private void EditBookButtonClick(object sender, RoutedEventArgs e)
        {
            // Получаем выбранную книгу из списка
            var selectedBook = BooksList.SelectedItem as dynamic; // Преобразуем в динамический тип

            if (selectedBook != null)
            {
                int idBooks = selectedBook.idBooks; // Получаем идентификатор выбранной книги

                // Открываем окно для редактирования книги и передаем идентификатор
                AddOrEditBook addOrEditBookWindow = new AddOrEditBook(idBooks);
                addOrEditBookWindow.ShowDialog(); // Открываем окно как модальное

                // Перезагружаем список книг после редактирования
                LoadBooksList();
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите книгу для редактирования", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Обработчик для поиска книг по названию
        private void SearchBoxTextChanged(object sender, TextChangedEventArgs e)
        {
            string searchQuery = searchBox.Text.ToLower(); // Получаем текст из поля поиска

            // Загружаем книги с фильтрацией по названию
            var filteredBooks = dataBaseContext.Books
                .Where(book => book.Publishers != null && book.Genres != null && book.Covers != null)
                .AsEnumerable() 
                .Where(book =>book.booksTitle.ToLower().Contains(searchQuery)) // Поиск по названию книги
                .Select(book => new
                {
                    book.idBooks,
                    book.booksTitle,
                    book.ISBN,
                    book.publishedYear,
                    book.pageCount,
                    Publishers = book.Publishers.namePublishers,
                    Genres = book.Genres.nameGenres,
                    Covers = book.Covers.coverType,
                    FullNameAuthors = book.BookAuthors.Any()
                        ? string.Join(", ", book.BookAuthors.Select(ba => $"{ba.Authors.surnameAuthors} {ba.Authors.nameAuthors} {ba.Authors.patronymicAuthors}"))
                        : "Неизвестный автор"
                })
                .ToList(); // Преобразуем в список

            BooksList.ItemsSource = filteredBooks;
        }
    }

}
