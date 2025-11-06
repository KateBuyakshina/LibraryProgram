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
    /// Логика взаимодействия для InformationIssueAndReturnOfBooks.xaml
    /// </summary>
    public partial class InformationIssueAndReturnOfBooks : Window
    {
        private int employeeId; // Идентификатор сотрудника
        private MyDatabaseContext dataBaseContext = new MyDatabaseContext();  // Контекст базы данных
        public InformationIssueAndReturnOfBooks(int employeeId)
        {
            InitializeComponent();
            this.employeeId = employeeId; // Сохраняем id сотрудника        

            LoadEmployeeName(); // Загружаем имя сотрудника
            LoadReaders(); // Загружаем список читателей
            LoadBookCopies(); // Загружаем список экземпляров книг
        }

        // Метод для загрузки имени сотрудника в ComboBox
        private void LoadEmployeeName()
        {
            // Получаем имя сотрудника по его id
            var employee = dataBaseContext.Employees
                .Where(e => e.idEmployees == employeeId)
                .Select(e => e.surnameEmployees + " " + e.nameEmployees)
                .FirstOrDefault();

            EmployeesComboBox.Text = employee ?? "Неизвестный сотрудник";
        }

        // Метод для загрузки читателей в ComboBox
        private void LoadReaders()
        {
            var readers = dataBaseContext.Readers
                .Select(r => new { r.idReaders, Name = r.surnameReaders + " " + r.nameReaders })
                .ToList();

            ReadersComboBox.ItemsSource = readers;
            ReadersComboBox.DisplayMemberPath = "Name";
            ReadersComboBox.SelectedValuePath = "idReaders";
        }

        // Метод для загрузки экземпляров книг в ListBox
        private void LoadBookCopies()
        {
            var bookCopies = dataBaseContext.BookCopies
                .Select(bc => new
                {
                    bc.idBookCopies,
                    BookTitle = bc.Books.booksTitle,
                    bc.Books.ISBN,
                    StatusName = bc.BookCopyStatuses.statusNameBookCopy
                })
                .ToList();

            BookList.ItemsSource = bookCopies;
        }


        // Метод обработки изменения текста в поле поиска
        private void SearchBoxTextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = SearchBox.Text.ToLower(); // Получаем текст для поиска, приведенный к нижнему регистру

            BookList.ItemsSource = dataBaseContext.BookCopies
                .Where(bc => bc.Books.booksTitle.ToLower().Contains(searchText) || bc.Books.ISBN.Contains(searchText)) // Фильтруем книги по названию или ISBN
                .Select(bc => new
                {
                    bc.idBookCopies,
                    BookTitle = bc.Books.booksTitle,
                    bc.Books.ISBN,
                    StatusName = bc.BookCopyStatuses.statusNameBookCopy
                })
                .ToList();
        }

        // Метод для выдачи книги читателю
        private void IssueBookButtonClick(object sender, RoutedEventArgs e)
        {
            // Проверка на выбор книги, читателя и даты возврата
            if (BookList.SelectedItem == null || ReadersComboBox.SelectedItem == null || ReturnDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите экземпляр книги, читателя и дату возврата.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Получаем выбранную книгу и информацию о выбранном экземпляре и читателе
            var selectedCopy = (dynamic)BookList.SelectedItem;
            int bookCopyId = selectedCopy.idBookCopies;
            int readerId = (int)ReadersComboBox.SelectedValue;
            DateTime returnDate = ReturnDatePicker.SelectedDate.Value;


            // Находим читателя по id
            var reader = dataBaseContext.Readers.FirstOrDefault(r => r.idReaders == readerId);

            if (reader == null)
            {
                MessageBox.Show("Выбранный читатель не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

           
            var libraryCard = dataBaseContext.LibraryCards.FirstOrDefault(c => c.Readers.idReaders == readerId);

            if (libraryCard == null)
            {
                MessageBox.Show("У данного читателя нет активного читательского билета.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверяем статус читательского билета
            if (libraryCard.idCardStatuses == 2)
            {
                MessageBox.Show("Выдача невозможна: читательский билет просрочен.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            else if (libraryCard.idCardStatuses == 3)
            {
                MessageBox.Show("Выдача невозможна: читательский билет заблокирован.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var bookCopy = dataBaseContext.BookCopies.FirstOrDefault(bc => bc.idBookCopies == bookCopyId && bc.BookCopyStatuses.statusNameBookCopy == "Доступна");
            
            // Проверяем, доступен ли выбранный экземпляр книги
            if (bookCopy == null)
            {
                MessageBox.Show("Этот экземпляр книги недоступен для выдачи.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Создаем запись о выдаче книги
            IssueOfBooks newIssue = new IssueOfBooks
            {
                idBookCopies = bookCopy.idBookCopies,
                idReaders = readerId,
                idEmployees = employeeId,
                dateOfIssue = DateTime.Now,
                returnDate = returnDate
            };

            bookCopy.idBookCopyStatuses = 2; // Меняем статус на "Выдана"

            dataBaseContext.IssueOfBooks.Add(newIssue); // Добавляем запись в таблицу
            dataBaseContext.SaveChanges(); // Сохраняем изменения в базе данных

            LoadBookCopies(); 
            MessageBox.Show("Книга успешно выдана!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Метод для возврата книги
        private void ReturnBookButtonClick(object sender, RoutedEventArgs e)
        {
            if (BookList.SelectedItem == null)
            {
                MessageBox.Show("Выберите экземпляр книги для возврата.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedCopy = (dynamic)BookList.SelectedItem;
            int bookCopyId = selectedCopy.idBookCopies;

            // Находим запись о выдаче книги
            var issue = dataBaseContext.IssueOfBooks
                .Where(io => io.idBookCopies == bookCopyId && io.actualReturnDate == null)
                .FirstOrDefault();

            if (issue == null)
            {
                MessageBox.Show("Этот экземпляр книги уже был возвращен или не выдавался.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Загружаем читателя, которому была выдана книга
            var reader = dataBaseContext.Readers
                .Where(r => r.idReaders == issue.idReaders)
                .FirstOrDefault();

            if (reader != null)
            {
                // Обновляем ComboBox читателей, чтобы был выбран тот, кто арендовал книгу
                ReadersComboBox.SelectedValue = reader.idReaders;
            }
            else
            {
                MessageBox.Show("Не удалось найти читателя, который арендовал эту книгу.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Получаем дату из DatePicker
            DateTime? returnDate = ReturnDatePicker.SelectedDate;

            // Проверка на выбор даты возврата
            if (!returnDate.HasValue)
            {
                MessageBox.Show("Выберите дату возврата.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Устанавливаем дату возврата
            issue.actualReturnDate = returnDate.Value;

            // Получаем экземпляр книги и проверяем ее статус
            var bookCopy = dataBaseContext.BookCopies.FirstOrDefault(bc => bc.idBookCopies == issue.idBookCopies);
            if (bookCopy != null && bookCopy.idBookCopyStatuses == 2) // Если книга выдана
            {
                bookCopy.idBookCopyStatuses = 1;  // Меняем статус на "Доступна" (idBookCopyStatuses = 1)
            }

            dataBaseContext.SaveChanges(); // Сохраняем изменения
            LoadBookCopies(); // Перезагружаем список
            MessageBox.Show("Книга успешно возвращена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Метод для обработки изменения выбора в списке книг
        private void BookListSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (BookList.SelectedItem == null)
            {
                return;
            }

            var selectedCopy = (dynamic)BookList.SelectedItem;
            int bookCopyId = selectedCopy.idBookCopies;

            // Находим информацию о выдаче книги
            var issue = dataBaseContext.IssueOfBooks
                .FirstOrDefault(io => io.idBookCopies == bookCopyId && io.actualReturnDate == null);

            if (issue != null)
            {
                var reader = dataBaseContext.Readers.FirstOrDefault(r => r.idReaders == issue.idReaders);
                if (reader != null)
                {
                    ReadersComboBox.SelectedValue = reader.idReaders; // Обновляем ComboBox с выбранным читателем
                }
            }
        }
    }
}
