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
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;

namespace LibraryProgram
{
    /// <summary>
    /// Логика взаимодействия для LibrarianAccount.xaml
    /// </summary>
    public partial class LibrarianAccount : Window
    {
        private int employeeId; // ID сотрудника
        private MyDatabaseContext dataBaseContext = new MyDatabaseContext();  // Контекст базы данных
        public LibrarianAccount(int employeeId)
        {
            InitializeComponent();  // Инициализация компонентов окна
            this.employeeId = employeeId;  // Сохранение ID сотрудника
            LoadIssuedBooks();   // Загрузим данные о выданных книгах при инициализации
        }

        // Метод для загрузки данных о выданных книгах, с возможной фильтрацией по дате возврата
        private void LoadIssuedBooks(DateTime? returnDateFilter = null)
        {
            // Получаем данные из базы данных с помощью контекста
            var query = dataBaseContext.IssueOfBooks              
                .Include(i => i.Readers) // Подключаем связанные данные о читателе
                .Include(i => i.BookCopies) // Подключаем связанные данные о копии книги
                .Include(i => i.BookCopies.Books) // Подключаем книгу
                .Include(i => i.BookCopies.Books.BookAuthors.Select(ba => ba.Authors)); // Подключаем авторов книги

            // Фильтрация по дате возврата, если она выбрана
            if (ReturnDateFilter.SelectedDate.HasValue)
            {
                var selectedReturnDate = ReturnDateFilter.SelectedDate.Value;
                query = query.Where(i => i.returnDate.Year == selectedReturnDate.Year &&
                                         i.returnDate.Month == selectedReturnDate.Month &&
                                         i.returnDate.Day == selectedReturnDate.Day);
            }

            var issuedBooks = query.ToList();

            // Преобразуем данные в удобный для отображения формат
            var formattedData = issuedBooks.Select(i => new
            {
                ReaderFullName = i.Readers.surnameReaders + " " + i.Readers.nameReaders + " " + i.Readers.patronymicReaders,
                BookTitle = i.BookCopies.Books.booksTitle,
                ISBN = i.BookCopies.Books.ISBN,
                IssueDate = i.dateOfIssue,
                ReturnDate = i.returnDate,             
                Authors = string.Join(", ", i.BookCopies.Books.BookAuthors
                    .Select(ba => $"{ba.Authors.surnameAuthors} {ba.Authors.nameAuthors} {ba.Authors.patronymicAuthors}"))
            }).ToList();

            IssueList.ItemsSource = formattedData; 
        }

        // Открывает окно с информацией о читателях
        private void InformationAboutReadersButtonClick(object sender, RoutedEventArgs e)
        {
            InformationAboutReaders informationAboutReaders = new InformationAboutReaders();
            informationAboutReaders.ShowDialog();
        }

        // Открывает окно с информацией об авторах
        private void InformationAboutAuthorsButtonClick(object sender, RoutedEventArgs e)
        {
            InformationAboutAuthors informationAboutAuthors = new InformationAboutAuthors();
            informationAboutAuthors.ShowDialog();
        }

        // Открывает окно с информацией о книгах
        private void InformationAboutBooksButtonClick(object sender, RoutedEventArgs e)
        {
            InformationAboutBooks informationAboutBooks = new InformationAboutBooks();
            informationAboutBooks.ShowDialog();
        }

        // Открывает окно с информацией об экземплярах книг
        private void InformationAboutBookCopiesButtonClick(object sender, RoutedEventArgs e)
        {
            InformationAboutBookCopies informationAboutBookCopies = new InformationAboutBookCopies();
            informationAboutBookCopies.ShowDialog();
        }

        // Открывает окно для оформления выдачи и возврата книг
        private void IssueAndReturnOfBooksButtonClick(object sender, RoutedEventArgs e)
        {
            InformationIssueAndReturnOfBooks issueAndReturnOfBooks = new InformationIssueAndReturnOfBooks(employeeId);
            issueAndReturnOfBooks.ShowDialog();

            LoadIssuedBooks(); // После возвращения из окна обновляем список выданных книг
        }

        // Применяет фильтрацию по выбранной дате возврата
        private void ApplyFilterButtonClick(object sender, RoutedEventArgs e)
        {
            DateTime? selectedReturnDate = ReturnDateFilter.SelectedDate;

            // Загружаем данные с применением фильтров
            LoadIssuedBooks(selectedReturnDate);
        }

        // Генерирует отчет о несданных книгах в формате PDF
        private void GenerateReportButtonClick(object sender, RoutedEventArgs e)
        {             
            var fileName = "OverdueBooksReport.pdf"; // Имя файла отчета
            using (var fs = new FileStream(fileName, FileMode.Create))  // Создаем файл для записи
            {
                // Создание документа PDF
                Document document = new Document(PageSize.A4);
                PdfWriter.GetInstance(document, fs);

                // Используем шрифт Arial, который поддерживает кириллицу
                BaseFont baseFont = BaseFont.CreateFont("c:/windows/fonts/arial.ttf", BaseFont.IDENTITY_H, BaseFont.NOT_EMBEDDED);
                Font font = new Font(baseFont, 12);  // Указываем шрифт для текста

                document.Open();

                // Заголовок отчета
                var titleFont = new Font(baseFont, 16, Font.BOLD);
                iTextSharp.text.Paragraph title = new iTextSharp.text.Paragraph("Отчёт по не возвращённым книгам", titleFont)
                {
                    Alignment = Element.ALIGN_CENTER
                };
                document.Add(title);

                // Добавляем отступ после заголовка
                document.Add(new Chunk("\n"));

                // Добавляем таблицу
                PdfPTable table = new PdfPTable(6); // Устанавливаем 6 колонок в таблице
                table.WidthPercentage = 100; 
                table.SetWidths(new float[] { 2f, 3f, 2f, 2f, 2f, 4f }); // Устанавливаем ширину колонок

                // Заголовки столбцов
                table.AddCell(new PdfPCell(new Phrase("Читатель", font)));
                table.AddCell(new PdfPCell(new Phrase("Название книги", font)));
                table.AddCell(new PdfPCell(new Phrase("ISBN", font)));
                table.AddCell(new PdfPCell(new Phrase("Дата выдачи", font)));
                table.AddCell(new PdfPCell(new Phrase("Дата возврата", font))); 
                table.AddCell(new PdfPCell(new Phrase("Авторы", font)));


                // Загружаем все книги, которые не были возвращены
                var overdueBooks = dataBaseContext.IssueOfBooks
                    .Where(i => i.actualReturnDate == null)
                    .Include(i => i.Readers)
                    .Include(i => i.BookCopies)
                    .Include(i => i.BookCopies.Books)
                    .ToList();

                // Загружаем авторов книг
                var bookAuthors = dataBaseContext.BookAuthors
                    .Include(ba => ba.Authors)
                    .ToList();

                // Добавляем информацию об авторах к книгам
                foreach (var issue in overdueBooks)
                {
                    var book = issue.BookCopies.Books;
                    book.BookAuthors = bookAuthors.Where(ba => ba.idBooks == book.idBooks).ToList();
                }

                // Заполняем таблицу данными
                if (overdueBooks.Any())
                {
                    foreach (var item in overdueBooks)
                    {
                        // Читатель
                        string readerName = $"{item.Readers?.surnameReaders} {item.Readers?.nameReaders} {item.Readers?.patronymicReaders}";
                        table.AddCell(new PdfPCell(new Phrase(readerName ?? "Неизвестно", font)));

                        // Название книги
                        string bookTitle = item.BookCopies?.Books?.booksTitle ?? "Неизвестно";
                        table.AddCell(new PdfPCell(new Phrase(bookTitle, font)));

                        // ISBN
                        string isbn = item.BookCopies?.Books?.ISBN ?? "Неизвестно";
                        table.AddCell(new PdfPCell(new Phrase(isbn, font)));

                        // Дата выдачи
                        string issueDate = item.dateOfIssue.ToString("dd.MM.yyyy") ?? "Не указана";
                        table.AddCell(new PdfPCell(new Phrase(issueDate, font)));

                        // Дата возврата
                        string returnDate = item.returnDate.ToString("dd.MM.yyyy") ?? "Не указана";
                        table.AddCell(new PdfPCell(new Phrase(returnDate, font)));                   

                        // Авторы
                        var authors = item.BookCopies?.Books?.BookAuthors
                            .Select(ba => $"{ba?.Authors?.surnameAuthors} {ba?.Authors?.nameAuthors} {ba?.Authors?.patronymicAuthors}")
                            .ToList();

                        string authorsList = authors != null && authors.Any() ? string.Join(", ", authors) : "Неизвестно";
                        table.AddCell(new PdfPCell(new Phrase(authorsList, font)));
                    }
                }
                else
                {
                    // Если нет информации об книгах, которые не были возвращены, показываем соответствующее сообщение
                    PdfPCell cell = new PdfPCell(new Phrase("Нет данных для отображения", font))
                    {
                        Colspan = 6, // Строка будет занимать все колонки
                        HorizontalAlignment = Element.ALIGN_CENTER
                    };
                    table.AddCell(cell);
                }

                // Добавляем таблицу в документ
                document.Add(table);
                document.Close(); // Закрываем документ
            }

            // Показываем сообщение об успешном создании отчета
            MessageBox.Show("Отчёт успешно создан!");
        }

        // Закрывает текущее окно и открывает главное окно приложения
        private void CloseButtonClick(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();

            this.Close();
        }
    }
}
