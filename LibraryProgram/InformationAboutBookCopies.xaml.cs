using System;
using System.Collections.Generic;
using System.Data.Entity;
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
    /// Логика взаимодействия для InformationAboutBookCopies.xaml
    /// </summary>
    public partial class InformationAboutBookCopies : Window
    {
        private MyDatabaseContext dataBaseContext = new MyDatabaseContext();
        public InformationAboutBookCopies()
        {
            InitializeComponent();

            LoadBookCopiesList(); // Загрузка списка экземпляров
        }

        // Метод для загрузки списка экземпляров книг из базы данных
        private void LoadBookCopiesList()
        {
            try
            {
                var bookCopiesList = dataBaseContext.BookCopies
                    .Where(bc => bc.Books != null)
                    .Include(bc => bc.Books) // Загружаем книги, связанные с экземплярами
                    .Include(bc => bc.BookCopyStatuses) // Загружаем статус экземпляра
                    .Select(bc => new
                    {
                        bc.idBookCopies,
                        StatusName = bc.BookCopyStatuses.statusNameBookCopy, // Используем статус экземпляра
                        BookTitle = bc.Books.booksTitle, // Заголовок книги
                        ISBN = bc.Books.ISBN, // ISBN книги
                        PublishedYear = bc.Books.publishedYear, // Год публикации книги
                        PageCount = bc.Books.pageCount, // Количество страниц книги
                        Publisher = bc.Books.Publishers.namePublishers, // Издатель
                        Genre = bc.Books.Genres.nameGenres // Жанр книги
                    }).ToList();

                BookCopiesList.ItemsSource = bookCopiesList;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке списка экземпляров книг: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Метод для обработки нажатия на кнопку добавления экземпляра книги
        private void AddBookCopyButtonClick(object sender, RoutedEventArgs e)
        {
            AddOrEditBookCopy addWindow = new AddOrEditBookCopy();
            addWindow.ShowDialog();
            LoadBookCopiesList(); // Обновляем список экземпляров после добавления
        }

        // Метод для обработки нажатия на кнопку редактирования экземпляра книги
        private void EditBookCopyButtonClick(object sender, RoutedEventArgs e)
        {
            // Получаем выбранный экземпляр книги из списка
            var selectedBookCopy = BookCopiesList.SelectedItem as dynamic; // Преобразуем в динамический тип

            if (selectedBookCopy != null)
            {
                int idBookCopies = selectedBookCopy.idBookCopies;

                // Открываем окно для редактирования экземпляра книги и передаем айдишник
                AddOrEditBookCopy editWindow = new AddOrEditBookCopy(idBookCopies);
                editWindow.ShowDialog(); // Открываем окно как модальное

                // Перезагружаем список экземпляров после редактирования
                LoadBookCopiesList();
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите экземпляр книги для редактирования", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Метод для обработки изменений в поле поиска экземпляров книг
        private void SearchBoxTextChanged(object sender, TextChangedEventArgs e)
        {
            string searchQuery = searchBox.Text.ToLower(); // Получаем текст из поля поиска

            var filteredBookCopies = dataBaseContext.BookCopies
                .Where(bc => bc.Books != null) // Проверяем, что экземпляры привязаны к книгам
                .Include(bc => bc.Books) // Загружаем книги
                .Include(bc => bc.BookCopyStatuses) // Загружаем статус экземпляра
                .Where(bc => bc.Books.booksTitle.ToLower().Contains(searchQuery) // Поиск по названию книги
                )
                .Select(bc => new
                {
                    bc.idBookCopies,
                    StatusName = bc.BookCopyStatuses.statusNameBookCopy, // Используем статус экземпляра
                    BookTitle = bc.Books.booksTitle, // Заголовок книги
                    ISBN = bc.Books.ISBN, // ISBN книги
                    PublishedYear = bc.Books.publishedYear, // Год публикации книги
                    PageCount = bc.Books.pageCount, // Количество страниц книги
                    Publisher = bc.Books.Publishers.namePublishers, // Издатель
                    Genre = bc.Books.Genres.nameGenres // Жанр книги
                })
                .ToList();

            BookCopiesList.ItemsSource = filteredBookCopies;
        }

        // Метод для обработки нажатия на кнопку удаления экземпляра книги
        private void DeleteBookCopyButtonClick(object sender, RoutedEventArgs e)
        {
            // Проверяем, был ли выбран экземпляр книги для удаления
            if (BookCopiesList.SelectedItem == null)
            {
                MessageBox.Show("Выберите экземпляр для удаления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedBookCopy = (dynamic)BookCopiesList.SelectedItem;
            int bookCopyId = (int)selectedBookCopy.idBookCopies; // Получаем id выбранного экземпляра

            var bookCopy = dataBaseContext.BookCopies.Find(bookCopyId);

            if (bookCopy != null)
            {
                // Проверяем, что экземпляр доступен для удаления (статус 1 - доступен)
                if (bookCopy.idBookCopyStatuses != 1)
                {
                    MessageBox.Show("Невозможно удалить экземпляр, так как он выдан читателю.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Удаляем все связанные записи в IssueOfBooks
                var relatedIssues = dataBaseContext.IssueOfBooks.Where(io => io.idBookCopies == bookCopyId).ToList(); // Преобразуем в список
                dataBaseContext.IssueOfBooks.RemoveRange(relatedIssues);

                // Удаляем сам экземпляр книги
                dataBaseContext.BookCopies.Remove(bookCopy);
                dataBaseContext.SaveChanges();

                LoadBookCopiesList(); // Обновляем список после удаления
                MessageBox.Show("Экземпляр книги и все связанные записи удалены.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Ошибка при удалении экземпляра книги.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
