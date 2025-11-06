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
    /// Логика взаимодействия для InformationAboutReaders.xaml
    /// </summary>
    public partial class InformationAboutReaders : Window
    {
        private MyDatabaseContext dataBaseContext = new MyDatabaseContext(); // Контекст базы данных
        public InformationAboutReaders()
        {
            InitializeComponent();
            LoadReadersList();  // Загрузка списка читателей при инициализации окна
        }

        // Метод для загрузки списка читателей
        private void LoadReadersList()
        {
            try
            {
                // Загружаем полный список читателей
                ReadersList.ItemsSource = dataBaseContext.Readers
                    .Where(r => r.LibraryCards != null && r.LibraryCards.CardStatuses != null) // Только читатели с данными о карточке и статусе
                    .Select(r => new
                    {
                        FullName = r.surnameReaders + " " + r.nameReaders + " " + r.patronymicReaders,
                        r.phoneReaders,
                        r.emailReaders,
                        r.addressReaders,
                        CardStatus = r.LibraryCards.CardStatuses.nameCardStatuses,
                        IssueDate = r.LibraryCards.issueDateLibraryCards,
                        ExpirationDate = r.LibraryCards.expirationDate,
                        r.idReaders
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                // Обрабатываем ошибки при загрузке данных
                MessageBox.Show($"Ошибка при загрузке списка читателей: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Метод обработки события добавления нового читателя
        private void AddReaderButtonClick(object sender, RoutedEventArgs e)
        {
            AddOrEditReaders addOrEditReaders = new AddOrEditReaders();
            addOrEditReaders.ShowDialog();

            // Перезагружаем список читателей после добавления
            LoadReadersList();
        }

        // Метод обработки изменения текста в поле поиска
        private void SearchBoxTextChanged(object sender, TextChangedEventArgs e)
        {
            string searchQuery = searchBox.Text.ToLower(); // Получаем текст из поля поиска

            ReadersList.ItemsSource = dataBaseContext.Readers
                .Where(reader => (reader.surnameReaders + " " + reader.nameReaders + " " + reader.patronymicReaders).ToLower().Contains(searchQuery)
                                && reader.LibraryCards != null && reader.LibraryCards.CardStatuses != null)
                .Select(reader => new
                {
                    FullName = reader.surnameReaders + " " + reader.nameReaders + " " + reader.patronymicReaders,
                    reader.phoneReaders,
                    reader.emailReaders,
                    reader.addressReaders,
                    CardStatus = reader.LibraryCards.CardStatuses.nameCardStatuses,
                    IssueDate = reader.LibraryCards.issueDateLibraryCards,
                    ExpirationDate = reader.LibraryCards.expirationDate,
                    reader.idReaders
                })
                .ToList();
        }

        // Метод обработки события редактирования выбранного читателя
        private void EditReaderButtonClick(object sender, RoutedEventArgs e)
        {
            // Получаем выбранного читателя из списка
            var selectedReader = ReadersList.SelectedItem as dynamic; // Преобразуем в динамический тип

            if (selectedReader != null)
            {
                int idReaders = selectedReader.idReaders; // Получаем идентификатор выбранного читателя

                // Открываем окно редактирования выбранного читателя
                AddOrEditReaders addOrEditWindow = new AddOrEditReaders(idReaders);
                addOrEditWindow.ShowDialog(); // Открываем окно как модальное

                // Перезагружаем список читателей после редактирования
                LoadReadersList();
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите читателя для редактирования", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
