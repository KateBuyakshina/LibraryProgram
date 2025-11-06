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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace LibraryProgram
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private MyDatabaseContext myData = new MyDatabaseContext(); // Контекст базы данных
        public MainWindow()
        {
            InitializeComponent();
        }

        private void AuthorizationButtonClick(object sender, RoutedEventArgs e)
        {
            // Получаем логин и пароль, введённые пользователем, и удаляем лишние пробелы
            string login = loginTextBox.Text.Trim();
            string password = inputPasswordBox.Password.Trim();

            // Проверяем, что поля для логина и пароля не пустые
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // LINQ-запрос для поиска пользователя по логину и паролю в базе данных
            var user = myData.EmployeesAuthorization
                .Where(u => u.login == login && u.password == password)
                .Select(u => new
                {
                    u.Employees.idEmployees,
                    u.Employees.nameEmployees,
                    u.Employees.surnameEmployees,
                    u.Employees.idPositions
                })
                .FirstOrDefault(); // Возвращаем первого подходящего пользователя, если такой найден

            // Если пользователь найден
            if (user != null)
            {
                // Открываем окно в зависимости от роли пользователя (idPositions)
                if (user.idPositions == 1) // Если роль - библиотекарь
                {
                    LibrarianAccount librarianWindow = new LibrarianAccount(user.idEmployees);
                    librarianWindow.Show();
                }
                else if (user.idPositions == 2) // Если роль - системный администратор
                {
                    SystemAdministratorAccount adminWindow = new SystemAdministratorAccount();
                    adminWindow.Show();
                }
                else
                {
                    // Если роль не совпадает с библиотекарем или администратором, выводим ошибку
                    MessageBox.Show("Неизвестная роль пользователя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                this.Close(); // Закрываем текущее окно после успешного входа
            }
            else
            {
                // Если пользователь не найден, выводим сообщение об ошибке
                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
