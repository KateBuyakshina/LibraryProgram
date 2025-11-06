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
    /// Логика взаимодействия для AddOrEditEmployee.xaml
    /// </summary>
    public partial class AddOrEditEmployee : Window
    {
        private int? employeeId; // Идентификатор сотрудника
        private MyDatabaseContext dataBaseContext = new MyDatabaseContext(); // Контекст базы данных
        public AddOrEditEmployee(int? employeeId = null)
        {
            InitializeComponent();

            this.employeeId = employeeId;

            // Загружаем список должностей
            LoadPositions();


            // Если ID сотрудника передан, то подгружаем данные для редактирования
            if (employeeId.HasValue)
            {
                LoadEmployeeData(employeeId.Value);
            }
        }

        // Метод для загрузки данных о сотруднике по его ID (для редактирования)
        private void LoadEmployeeData(int employeeId)
        {
            try
            {
                var employee = dataBaseContext.Employees
                    .Where(e => e.idEmployees == employeeId)
                    .FirstOrDefault();

                if (employee == null)
                {
                    MessageBox.Show("Сотрудник не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                else
                {
                    // Заполнение полей формы данными сотрудника
                    txtSurname.Text = employee.surnameEmployees;
                    txtName.Text = employee.nameEmployees;
                    txtPatronymic.Text = employee.patronymicEmployee;
                    txtPhone.Text = employee.phoneEmployees;
                    txtEmail.Text = employee.emailEmployees;
                    cbPosition.SelectedValue = employee.idPositions;
                }

                // Загрузка данных авторизации сотрудника
                var emloyeesAuthorization = dataBaseContext.EmployeesAuthorization
                      .Where(u => u.idEmployees == employeeId)
                      .FirstOrDefault();

                if (emloyeesAuthorization != null)
                {
                    txtLogin.Text = emloyeesAuthorization.login;
                    txtPassword.Password = emloyeesAuthorization.password; // Заполнение пароля
                    txtPasswordCheck.Password = emloyeesAuthorization.password; // Дублирование пароля для подтверждения
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных сотрудника: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Метод для загрузки списка должностей сотрудников
        private void LoadPositions()
        {
            try
            {
                var positions = dataBaseContext.Positions.Select(role => new { role.idPositions, role.namePositions }) .ToList();

                cbPosition.ItemsSource = positions;
                cbPosition.DisplayMemberPath = "namePositions";
                cbPosition.SelectedValuePath = "idPositions";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке должностей: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Метод для обновления данных о сотруднике в базе данных
        private void UpdateEmployee()
        {
            // Редактирование существующего сотрудника
            var employee = dataBaseContext.Employees
                .Where(ep => ep.idEmployees == employeeId.Value)
                .FirstOrDefault();

            if (employee != null)
            {
                // Обновление данных сотрудника
                employee.surnameEmployees = txtSurname.Text.Trim();
                employee.nameEmployees = txtName.Text.Trim();
                employee.patronymicEmployee = txtPatronymic.Text.Trim();
                employee.phoneEmployees = txtPhone.Text.Trim();
                employee.emailEmployees = txtEmail.Text.Trim();
                employee.idPositions = (int)cbPosition.SelectedValue;

                dataBaseContext.SaveChanges();

                // Обновление данных авторизации
                var userAuth = dataBaseContext.EmployeesAuthorization
                    .Where(u => u.idEmployees == employeeId.Value)
                    .FirstOrDefault();
                if (userAuth != null)
                {
                    userAuth.login = txtLogin.Text.Trim();
                    userAuth.password = txtPassword.Password;
                }

                dataBaseContext.SaveChanges();
                MessageBox.Show("Данные сотрудника успешно обновлены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // Метод для добавления нового сотрудника в базу данных
        private void AddEmployee()
        {
            Employees newEmployee = new Employees
            {
                surnameEmployees = txtSurname.Text.Trim(),
                nameEmployees = txtName.Text.Trim(),
                patronymicEmployee = txtPatronymic.Text.Trim(),
                phoneEmployees = txtPhone.Text.Trim(),
                emailEmployees = txtEmail.Text.Trim(),
                idPositions = (int)cbPosition.SelectedValue
            };

            // Добавление нового сотрудника в таблицу Employees
            dataBaseContext.Employees.Add(newEmployee);
            dataBaseContext.SaveChanges();

            // Добавление данных авторизации сотрудника
            EmployeesAuthorization newAuth = new EmployeesAuthorization
            {
                idEmployees = newEmployee.idEmployees,
                login = txtLogin.Text.Trim(),
                password = txtPassword.Password
            };

            dataBaseContext.EmployeesAuthorization.Add(newAuth);
            dataBaseContext.SaveChanges();

            MessageBox.Show("Аккаунт успешно создан!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Обработчик нажатия кнопки "Сохранить"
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
                    string.IsNullOrWhiteSpace(txtLogin.Text) ||
                    string.IsNullOrWhiteSpace(txtPassword.Password) ||
                    string.IsNullOrWhiteSpace(txtPasswordCheck.Password) ||
                    cbPosition.SelectedValue == null)
                {
                    MessageBox.Show("Пожалуйста, введите данные во все поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Проверка на совпадение паролей
                if (txtPassword.Password != txtPasswordCheck.Password)
                {
                    MessageBox.Show("Пароли не совпадают!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Проверка на уникальность логина
                var existingUser = dataBaseContext.EmployeesAuthorization
                    .FirstOrDefault(user => user.login == txtLogin.Text.Trim() && (employeeId == null || user.idEmployees != employeeId));

                if (existingUser != null)
                {
                    MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Если редактируем существующего сотрудника
                if (employeeId.HasValue)
                {
                    UpdateEmployee();
                }
                else
                {
                    // Добавляем нового сотрудника
                    AddEmployee();
                }

                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
