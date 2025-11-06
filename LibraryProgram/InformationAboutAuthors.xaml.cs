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
    /// Логика взаимодействия для InformationAboutAuthors.xaml
    /// </summary>
    public partial class InformationAboutAuthors : Window
    {
        private MyDatabaseContext dataBaseContext = new MyDatabaseContext(); // Контекст базы данных
        public InformationAboutAuthors()
        {
            InitializeComponent();
            LoadAuthorsList(); // Загружаем список авторов при инициализации окна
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
                MessageBox.Show($"Ошибка при загрузке списка авторов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик события изменения текста в поле поиска
        private void SearchBoxTextChanged(object sender, TextChangedEventArgs e)
        {
            string searchQuery = searchBox.Text.ToLower(); // Получаем текст из поля поиска и приводим его к нижнему регистру

            AuthorsList.ItemsSource = dataBaseContext.Authors
                .Where(author => (author.surnameAuthors + " " + author.nameAuthors + " " + author.patronymicAuthors).ToLower().Contains(searchQuery))
                .Select(author => new
                {
                    FullName = author.surnameAuthors + " " + author.nameAuthors + " " + author.patronymicAuthors,
                    author.idAuthors
                })
                .ToList();
        }

        // Обработчик клика на кнопку "Добавить автора"
        private void AddAuthorButtonClick(object sender, RoutedEventArgs e)
        {
            // Открываем окно для добавления нового автора
            AddOrEditAuthors addOrEditAuthors = new AddOrEditAuthors();
            addOrEditAuthors.ShowDialog();

            // После добавления нового автора, перезагружаем список авторов
            LoadAuthorsList();
        }

        // Обработчик клика на кнопку "Редактировать автора"
        private void EditAuthorButtonClick(object sender, RoutedEventArgs e)
        {
            // Получаем выбранного автора из списка
            var selectedAuthor = AuthorsList.SelectedItem as dynamic;  // Преобразуем выбранный элемент в динамический тип

            if (selectedAuthor != null)
            {
                int idAuthors = selectedAuthor.idAuthors; // Получаем ID выбранного автора
               
                // Открываем окно для редактирования выбранного автора, передав его ID
                AddOrEditAuthors addOrEditWindow = new AddOrEditAuthors(idAuthors);
                addOrEditWindow.ShowDialog(); // Открываем окно как модальное

                // После редактирования перезагружаем список авторов
                LoadAuthorsList();
            }
            else
            {
                // Если автор не выбран, выводим сообщение
                MessageBox.Show("Пожалуйста, выберите автора для редактирования", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
