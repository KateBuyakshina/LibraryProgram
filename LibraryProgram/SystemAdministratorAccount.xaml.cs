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
    /// Логика взаимодействия для SystemAdministratorAccount.xaml
    /// </summary>
    public partial class SystemAdministratorAccount : Window
    {
        private MyDatabaseContext dataBaseContext = new MyDatabaseContext(); // Контекст базы данных
        public SystemAdministratorAccount()
        {
            InitializeComponent();
            LoadEmployeesList(); // Загрузка списка сотрудников при запуске окна
        }

        // Метод для загрузки списка сотрудников
        private void LoadEmployeesList()
        {
            try
            {
                // Загружаем список сотрудников с фильтром: только те, у которых есть данные авторизации и должности
                EmployeesList.ItemsSource = dataBaseContext.Employees
                  .Where(e => e.EmployeesAuthorization != null && e.Positions != null)
                    .Select(e => new
                    {
                        FullName = e.surnameEmployees + " " + e.nameEmployees + " " + e.patronymicEmployee,
                        e.phoneEmployees,
                        e.emailEmployees,
                        Position = e.Positions.namePositions,
                        Login = e.EmployeesAuthorization.login,
                        Password = e.EmployeesAuthorization.password,
                        e.idEmployees
                    })
                    .ToList();

                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке списка сотрудников: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик для изменения текста в поле поиска сотрудников
        private void SearchBoxTextChanged(object sender, TextChangedEventArgs e)
        {
            string searchQuery = searchBox.Text.ToLower(); // Получаем введённый текст в поле поиска и приводим его к нижнему регистру

            EmployeesList.ItemsSource = dataBaseContext.Employees         
                .Where(emp => (emp.surnameEmployees + " " + emp.nameEmployees + " " + emp.patronymicEmployee).ToLower().Contains(searchQuery)
                            && emp.EmployeesAuthorization != null && emp.Positions != null)
                .Select(emp => new
                {
                    FullName = emp.surnameEmployees + " " + emp.nameEmployees + " " + emp.patronymicEmployee,
                    emp.phoneEmployees,
                    emp.emailEmployees,
                    Position = emp.Positions.namePositions,
                    Login = emp.EmployeesAuthorization.login,
                    Password = emp.EmployeesAuthorization.password,
                    emp.idEmployees
                })
                .ToList();

           
        }

        // Обработчик для кнопки добавления нового сотрудника
        private void AddEmployeeButtonClick(object sender, RoutedEventArgs e)
        {
            // Открытие окна для добавления нового сотрудника
            AddOrEditEmployee addOrEditWindow = new AddOrEditEmployee();
            addOrEditWindow.ShowDialog(); 
            LoadEmployeesList(); // Перезагружаем список сотрудников после добавления
        }

        // Обработчик для кнопки редактирования выбранного сотрудника
        private void EditEmployeeButtonClick(object sender, RoutedEventArgs e)
        {
            // Получаем выбранного сотрудника из списка
            var selectedEmployee = EmployeesList.SelectedItem as dynamic; // Преобразуем в динамический тип

            if (selectedEmployee != null)
            {
                int idEmployees = selectedEmployee.idEmployees;
                // Открываем окно для редактирования сотрудника и передаем его ID
                AddOrEditEmployee addOrEditWindow = new AddOrEditEmployee(idEmployees);
                addOrEditWindow.ShowDialog(); // Открываем окно как модальное

                // Перезагружаем список сотрудников после редактирования
                LoadEmployeesList();
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите сотрудника для редактирования", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Обработчик для кнопки закрытия окна
        private void CloseButtonClick(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();

            this.Close();
        }

        // Обработчик для кнопки удаления выбранного сотрудника
        private void DeleteEmployeeButtonClick(object sender, RoutedEventArgs e)
        {
            var selectedEmployee = EmployeesList.SelectedItem as dynamic; // Получаем выбранного сотрудника

            if (selectedEmployee == null)
            {
                MessageBox.Show("Пожалуйста, выберите сотрудника для удаления", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int employeeId = selectedEmployee.idEmployees;

            try
            {
                // Проверка наличия активных выдач книг у сотрудника
                bool hasActiveIssues = dataBaseContext.IssueOfBooks
                    .Any(issue => issue.idEmployees == employeeId && issue.actualReturnDate == null);

                if (hasActiveIssues)
                {
                    // Если есть активные выдачи, выводим ошибку и запрещаем удаление
                    MessageBox.Show("Нельзя удалить сотрудника, так как у него есть активные выдачи книг!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Удаляем записи о выдачах книг, связанные с сотрудником
                var employeeIssues = dataBaseContext.IssueOfBooks.Where(issue => issue.idEmployees == employeeId).ToList();
                dataBaseContext.IssueOfBooks.RemoveRange(employeeIssues);

                // Удаляем запись авторизации сотрудника (если есть)
                var employeeAuth = dataBaseContext.EmployeesAuthorization.SingleOrDefault(auth => auth.idEmployees == employeeId);
                if (employeeAuth != null)
                {
                    dataBaseContext.EmployeesAuthorization.Remove(employeeAuth);
                }

                // Удаляем запись самого сотрудника
                var employee = dataBaseContext.Employees.Find(employeeId);
                if (employee != null)
                {
                    dataBaseContext.Employees.Remove(employee);
                }

                // Сохраняем изменения
                dataBaseContext.SaveChanges();

                MessageBox.Show("Сотрудник и связанные данные успешно удалены.", "Удаление", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadEmployeesList(); // Обновляем список
            }
            catch (Exception ex)
            {
                // В случае ошибки при удалении выводим сообщение об ошибке
                MessageBox.Show($"Ошибка при удалении сотрудника: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
