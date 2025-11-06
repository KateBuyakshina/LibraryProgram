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
    /// Логика взаимодействия для AddOrEditReaders.xaml
    /// </summary>
    public partial class AddOrEditReaders : Window
    {
        private int? readerId; // ID читателя
        private MyDatabaseContext dataBaseContext = new MyDatabaseContext(); // Контекст базы данных
        public AddOrEditReaders(int? readerId = null)
        {
            InitializeComponent(); // Инициализация компонентов окна

            this.readerId = readerId;

            // Загружаем список статусов билетов
            LoadCardStatuses();

            // Если ID читателя передан, загружаем данные для редактирования
            if (readerId.HasValue)
            {
                LoadReaderData(readerId.Value);
            }
        }

        // Метод для загрузки данных читателя из базы данных
        private void LoadReaderData(int readerId)
        {
            try
            {
                var reader = dataBaseContext.Readers
                    .Where(r => r.idReaders == readerId)
                    .FirstOrDefault();

                if (reader == null)
                {
                    MessageBox.Show("Читатель не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;  // Если читатель не найден, выводим сообщение и прекращаем выполнение
                }
                else
                {
                    // Заполняем поля окна данными читателя
                    txtSurname.Text = reader.surnameReaders;
                    txtName.Text = reader.nameReaders;
                    txtPatronymic.Text = reader.patronymicReaders;
                    txtPhone.Text = reader.phoneReaders;
                    txtEmail.Text = reader.emailReaders;
                    txtAddress.Text = reader.addressReaders;
                    txtIssueDateLibraryCards.SelectedDate = reader.LibraryCards?.issueDateLibraryCards;
                    txtExpirationDate.SelectedDate = reader.LibraryCards?.expirationDate;
                    txtCardStatuses.SelectedValue = reader.LibraryCards?.idCardStatuses;
                }
            }
            catch (Exception ex)
            {
                // Обработка ошибок при загрузке данных
                MessageBox.Show($"Ошибка при загрузке данных читателя: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Метод для загрузки статусов карт из базы данных и привязки их к ComboBox
        private void LoadCardStatuses()
        {
            // Получаем статусы карт из базы данных
            var statuses = dataBaseContext.CardStatuses.ToList();
            
            // Привязываем данные к ComboBox
            txtCardStatuses.ItemsSource = statuses;
            txtCardStatuses.DisplayMemberPath = "nameCardStatuses"; // Отображаемое значение
            txtCardStatuses.SelectedValuePath = "idCardStatuses";   // Хранимый идентификатор
        }

        // Метод для обновления данных существующего читателя
        private void UpdateReader()
        {
            // Поиск читателя по ID для редактирования
            var reader = dataBaseContext.Readers
                .Where(r => r.idReaders == readerId.Value)
                .FirstOrDefault();

            if (reader != null)
            {
                // Обновляем данные читателя
                reader.surnameReaders = txtSurname.Text.Trim();
                reader.nameReaders = txtName.Text.Trim();
                reader.patronymicReaders = txtPatronymic.Text.Trim();
                reader.phoneReaders = txtPhone.Text.Trim();
                reader.emailReaders = txtEmail.Text.Trim();
                reader.addressReaders = txtAddress.Text.Trim();

                // Обновляем данные читательского билета
                var libraryCard = dataBaseContext.LibraryCards
                    .Where(l => l.cardNumber == readerId.Value)
                    .FirstOrDefault();

                if (libraryCard != null)
                {
                    libraryCard.issueDateLibraryCards = txtIssueDateLibraryCards.SelectedDate ?? DateTime.Now;
                    libraryCard.expirationDate = txtExpirationDate.SelectedDate;
                    libraryCard.idCardStatuses = (int)txtCardStatuses.SelectedValue;
                }

                // Сохраняем изменения в базе данных
                dataBaseContext.SaveChanges();
                MessageBox.Show("Данные читателя успешно обновлены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // Метод для добавления нового читателя
        private void AddReader()
        {           
            Readers newReader = new Readers
            {
                surnameReaders = txtSurname.Text.Trim(),
                nameReaders = txtName.Text.Trim(),
                patronymicReaders = txtPatronymic.Text.Trim(),
                phoneReaders = txtPhone.Text.Trim(),
                emailReaders = txtEmail.Text.Trim(),
                addressReaders = txtAddress.Text.Trim()
            };

            // Добавляем читателя в базу данных
            dataBaseContext.Readers.Add(newReader);
            dataBaseContext.SaveChanges();

            // Создаем и добавляем читательский билет
            LibraryCards newLibraryCard = new LibraryCards
            {
                cardNumber = newReader.idReaders,
                issueDateLibraryCards = txtIssueDateLibraryCards.SelectedDate ?? DateTime.Now,
                expirationDate = txtExpirationDate.SelectedDate,
                idCardStatuses = (int)txtCardStatuses.SelectedValue
            };

            dataBaseContext.LibraryCards.Add(newLibraryCard);
            dataBaseContext.SaveChanges();

            MessageBox.Show("Читатель успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }


        // Метод обработки клика по кнопке сохранения данных
        private void SaveButtonClick(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверка на пустые поля
                if (string.IsNullOrWhiteSpace(txtSurname.Text) ||
                    string.IsNullOrWhiteSpace(txtName.Text) ||
                    string.IsNullOrWhiteSpace(txtPatronymic.Text) ||
                    string.IsNullOrWhiteSpace(txtPhone.Text) ||
                    string.IsNullOrWhiteSpace(txtEmail.Text) ||
                    string.IsNullOrWhiteSpace(txtAddress.Text) ||
                    txtCardStatuses.SelectedValue == null ||
                    txtIssueDateLibraryCards.SelectedDate == null ||
                    txtExpirationDate.SelectedDate == null)
                {
                    MessageBox.Show("Пожалуйста, введите данные во все поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Если передан ID читателя, обновляем его данные, иначе добавляем нового
                if (readerId.HasValue)
                {
                    UpdateReader();
                }
                else
                {
                    AddReader();
                }

            }
            catch (Exception ex)
            {
                // Обработка ошибок при сохранении
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
