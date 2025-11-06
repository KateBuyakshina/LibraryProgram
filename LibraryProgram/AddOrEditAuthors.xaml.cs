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
using System.Xml.Linq;

namespace LibraryProgram
{
    /// <summary>
    /// Логика взаимодействия для AddOrEditAuthors.xaml
    /// </summary>
    public partial class AddOrEditAuthors : Window
    {
        private int? authorId; // Переменная для хранения идентификатора автора
        private MyDatabaseContext dataBaseContext = new MyDatabaseContext(); // Контекст базы данных
        public AddOrEditAuthors(int? authorId = null)
        {
            InitializeComponent(); // Инициализация компонентов окна

            this.authorId = authorId; // Присваиваем переданный идентификатор автора

            // Если передан идентификатор автора, загружаем данные для редактирования
            if (authorId.HasValue)
            {
                LoadAuthorData(authorId.Value);
            }
        }

        // Метод для редактирования существующего автора в базе данных
        private void UpdateAuthor()
        {
            // Находим автора по его ID
            var author = dataBaseContext.Authors
                .Where(a => a.idAuthors == authorId.Value)
                .FirstOrDefault();

            if (author != null)
            {
                // Обновляем данные автора, которые были введены в текстовые поля
                author.nameAuthors = txtName.Text.Trim();
                author.surnameAuthors = txtSurname.Text.Trim();
                author.patronymicAuthors = txtPatronymic.Text.Trim();

                // Сохраняем изменения в базе данных
                dataBaseContext.SaveChanges();
                MessageBox.Show("Данные автора успешно обновлены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // Метод для добавления нового автора в базу данных
        private void AddAuthor()
        {
            // Создаем нового автора на основе данных из текстовых полей
            Authors newAuthor = new Authors
            {
                nameAuthors = txtName.Text.Trim(),
                surnameAuthors = txtSurname.Text.Trim(),
                patronymicAuthors = txtPatronymic.Text.Trim()
            };

            // Добавляем нового автора в таблицу Authors
            dataBaseContext.Authors.Add(newAuthor);
            dataBaseContext.SaveChanges();

            MessageBox.Show("Автор успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Метод для загрузки данных автора в поля для редактирования
        private void LoadAuthorData(int authorId)
        {
            try
            {
                // Ищем автора по его ID
                var author = dataBaseContext.Authors
                    .Where(a => a.idAuthors == authorId)
                    .FirstOrDefault();

                if (author == null)
                {
                    // Если автор не найден, выводим сообщение об ошибке
                    MessageBox.Show("Автор не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                else
                {
                    // Если автор найден, загружаем его данные в текстовые поля
                    txtName.Text = author.nameAuthors;
                    txtSurname.Text = author.surnameAuthors;
                    txtPatronymic.Text = author.patronymicAuthors;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных автора: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Метод для обработки нажатия кнопки "Сохранить"
        private void SaveButtonClick(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверка на пустые поля: если хотя бы одно поле пустое, выводится сообщение
                if (string.IsNullOrWhiteSpace(txtName.Text) ||
                    string.IsNullOrWhiteSpace(txtSurname.Text) ||
                    string.IsNullOrWhiteSpace(txtPatronymic.Text))
                {
                    MessageBox.Show("Пожалуйста, введите данные во все поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Если передан id автора, обновляем данные, иначе добавляем нового автора
                if (authorId.HasValue)
                {
                    UpdateAuthor(); // Редактируем существующего автора
                }
                else
                {
                    AddAuthor();  // Добавляем нового автора
                }
            }
            catch (Exception ex)
            {
                // Обрабатываем ошибки при сохранении данных
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
