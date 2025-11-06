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
    /// Логика взаимодействия для AddBookAuthors.xaml
    /// </summary>
    public partial class AddBookAuthors : Window
    {
        private int? bookId;  // Переменная для хранения идентификатора книги
        private MyDatabaseContext dataBaseContext = new MyDatabaseContext();  // Контекст базы данных для работы с таблицами
        public AddBookAuthors(int? idBook)
        {
            InitializeComponent();  // Инициализация компонентов окна

            bookId = idBook;  // Присваиваем переданный idBook
            LoadAuthorsList(); // Загружаем список авторов для отображения
        }
       
        // Метод для загрузки списка авторов из базы данных
        private void LoadAuthorsList()
        {
            try
            {
                // Загружаем полный список авторов
                AuthorsList.ItemsSource = dataBaseContext.Authors
                    .Select(author => new
                    {
                        FullName = author.surnameAuthors + " " + author.nameAuthors + " " + author.patronymicAuthors,
                        author.idAuthors
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                // Обрабатываем ошибку и выводим сообщение, если список авторов не загрузился
                MessageBox.Show($"Ошибка при загрузке списка авторов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик события изменения текста в поле поиска
        private void SearchBoxTextChanged(object sender, TextChangedEventArgs e)
        {
            string searchQuery = searchBox.Text.ToLower(); // Получаем текст из поля поиска и приводим к нижнему регистру

            AuthorsList.ItemsSource = dataBaseContext.Authors
                .Where(author => (author.surnameAuthors + " " + author.nameAuthors + " " + author.patronymicAuthors)
                .ToLower().Contains(searchQuery)) // Ищем совпадения по полному имени автора
                .Select(author => new
                {
                    FullName = author.surnameAuthors + " " + author.nameAuthors + " " + author.patronymicAuthors,
                    author.idAuthors
                })
                .ToList();  // Преобразуем результат в список
        }

        // Обработчик события нажатия кнопки "Сохранить"
        private void SaveButtonClick(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверяем, выбран ли автор из списка
                if (AuthorsList.SelectedItem == null)
                {
                    MessageBox.Show("Пожалуйста, выберите автора.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return; // Если автор не выбран, выходим из метода
                }

                // Проверяем, передан ли идентификатор книги
                if (bookId == null)
                {
                    MessageBox.Show("Ошибка: книга не выбрана.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return; // Если книга не выбрана, выходим из метода
                }

                // Получаем выбранного автора из списка
                var selectedAuthor = (dynamic)AuthorsList.SelectedItem;
                int authorId = selectedAuthor.idAuthors;

                // Создаем новую запись в таблице BookAuthors для связывания книги и автора
                BookAuthors newBookAuthor = new BookAuthors
                {
                    idBooks = bookId.Value, // Присваиваем id книги
                    idAuthors = authorId // Присваиваем id автора
                };

                // Добавляем новую запись в таблицу BookAuthors
                dataBaseContext.BookAuthors.Add(newBookAuthor);

                // Сохраняем изменения в базе данных
                dataBaseContext.SaveChanges();

                // Выводим сообщение об успешном добавлении автора
                MessageBox.Show("Автор успешно добавлен к книге.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
