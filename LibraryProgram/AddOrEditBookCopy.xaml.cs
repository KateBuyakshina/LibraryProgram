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
    /// Логика взаимодействия для AddOrEditBookCopy.xaml
    /// </summary>
    public partial class AddOrEditBookCopy : Window
    {
        private int? bookCopyId; // Идентификатор экземпляра книги
        private MyDatabaseContext dataBaseContext = new MyDatabaseContext(); // Контекст базы данных
        public AddOrEditBookCopy(int? bookCopyId = null)
        {
            InitializeComponent();
            this.bookCopyId = bookCopyId; // Устанавливаем идентификатор экземпляра книги

            LoadStatuses(); // Загружаем список статусов экземпляров книг
            LoadBooks(); // Загружаем список книг

            if (bookCopyId.HasValue)
            {
                LoadBookCopyData(bookCopyId.Value); // Если передан id, загружаем данные экземпляра книги
            }
        }

        // Метод для загрузки статусов экземпляров книг в ComboBox
        private void LoadStatuses()
        {
            var statuses = dataBaseContext.BookCopyStatuses.ToList(); // Получаем список статусов из таблицы BookCopyStatuses
            statusComboBox.ItemsSource = statuses; 
            statusComboBox.DisplayMemberPath = "statusNameBookCopy"; // Отображаем название статуса
            statusComboBox.SelectedValuePath = "idBookCopyStatuses"; 
        }

        // Метод для загрузки списка книг в ListBox
        private void LoadBooks()
        {
            var books = dataBaseContext.Books
                .Select(b => new
                {
                    b.idBooks, // Получаем id книги
                    BookTitle = b.booksTitle, // Название книги
                    ISBN = b.ISBN, // ISBN книги
                    PublishedYear = b.publishedYear, // Год издания
                    PageCount = b.pageCount, // Количество страниц
                    Publisher = b.Publishers.namePublishers, // Название издателя
                    Genre = b.Genres.nameGenres // Жанр книги
                })
                .ToList();

            BookCopiesList.ItemsSource = books; 
        }

        // Метод для загрузки данных конкретного экземпляра книги по ID
        private void LoadBookCopyData(int bookCopyId)
        {
            var bookCopy = dataBaseContext.BookCopies
                .FirstOrDefault(b => b.idBookCopies == bookCopyId); // Находим экземпляр книги по ID

            if (bookCopy != null)
            {          
                statusComboBox.SelectedValue = bookCopy.idBookCopyStatuses; // Устанавливаем выбранный статус                                                                         
            }
            else
            {
                MessageBox.Show("Экземпляр книги не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }



        // Обработчик для изменения текста в поисковом поле
        private void SearchBoxTextChanged(object sender, TextChangedEventArgs e)
        {
            var searchQuery = searchBox.Text.Trim().ToLower(); // Получаем текст из поискового поля и приводим к нижнему регистру

            // Поиск книг по названию
            var filteredBooks = dataBaseContext.Books
                .Where(b => b.booksTitle.ToLower().Contains(searchQuery))
                .Select(b => new
                {
                    b.idBooks,
                    BookTitle = b.booksTitle, // Приводим к одному формату
                    ISBN = b.ISBN,
                    PublishedYear = b.publishedYear,
                    PageCount = b.pageCount,
                    Publisher = b.Publishers.namePublishers,
                    Genre = b.Genres.nameGenres
                })
                .ToList();

            BookCopiesList.ItemsSource = filteredBooks;
        }

        // Обработчик для сохранения данных о экземпляре книги
        private void SaveButtonClick(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверка на выбор статуса экземпляра книги
                if (statusComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Пожалуйста, выберите статус экземпляра.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (bookCopyId.HasValue) // Если id экземпляра книги задан, редактируем существующий экземпляр
                {
                    var bookCopy = dataBaseContext.BookCopies
                        .FirstOrDefault(b => b.idBookCopies == bookCopyId.Value); // Находим экземпляр книги по ID

                    if (bookCopy != null)
                    {
                        bookCopy.idBookCopyStatuses = (int)statusComboBox.SelectedValue; // Обновляем статус экземпляра книги
                        dataBaseContext.SaveChanges(); // Сохраняем изменения в базе данных
                        MessageBox.Show("Данные о книге успешно обновлены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                else  // Если id экземпляра книги не задан, добавляем новый экземпляр
                {
                    if (BookCopiesList.SelectedItem == null) // Если не выбрана книга
                    {
                        MessageBox.Show("Пожалуйста, выберите книгу из списка.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    if (statusComboBox.SelectedItem == null) // Если не выбран статус
                    {
                        MessageBox.Show("Пожалуйста, выберите статус экземпляра.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }


                    var selectedBook = (dynamic)BookCopiesList.SelectedItem; // Получаем выбранную книгу как динамический объект
                    var selectedStatusId = (int)statusComboBox.SelectedValue; // Получаем выбранный статус

                    // Создаем новый экземпляр книги
                    BookCopies newBookCopy = new BookCopies
                    {
                        idBooks = selectedBook.idBooks,
                        idBookCopyStatuses = selectedStatusId,
                    };

                    dataBaseContext.BookCopies.Add(newBookCopy); // Добавляем новый экземпляр в базу данных
                    dataBaseContext.SaveChanges(); // Сохраняем изменения

                    MessageBox.Show("Новый экземпляр книги успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex) // Обработка ошибок
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
