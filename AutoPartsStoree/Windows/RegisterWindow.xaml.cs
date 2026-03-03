using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace AutoPartsStoree.Windows
{
    /// <summary>
    /// Логика взаимодействия для RegisterWindow.xaml
    /// </summary>
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
        private bool IsValidPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                return false;
            bool hasDigit = Regex.IsMatch(password, @"[0-9]");
            bool hasLetter = Regex.IsMatch(password, @"[a-zA-Zа-яА-Я]");
            bool hasSpecial = Regex.IsMatch(password, @"[!@#?$]");

            return hasDigit && hasLetter && hasSpecial && password.Length >= 6;
        }
        private bool IsEmailUnique(string email)
        {
            var existingUser = Connection.Connection.db.Users
                .FirstOrDefault(u => u.Email == email);
            return existingUser == null;
        }
        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    MessageBox.Show("Введите email!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtEmail.Focus();
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtPassword.Password))
                {
                    MessageBox.Show("Введите пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtPassword.Focus();
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtConfirmPassword.Password))
                {
                    MessageBox.Show("Подтвердите пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtConfirmPassword.Focus();
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtLastName.Text))
                {
                    MessageBox.Show("Введите фамилию!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtLastName.Focus();
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtFirstName.Text))
                {
                    MessageBox.Show("Введите имя!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtFirstName.Focus();
                    return;
                }
                if (!IsValidEmail(txtEmail.Text))
                {
                    MessageBox.Show("Введите корректный email адрес!", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtEmail.Focus();
                    return;
                }
                if (!IsEmailUnique(txtEmail.Text))
                {
                    MessageBox.Show("Пользователь с таким email уже существует!", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtEmail.Focus();
                    return;
                }
                if (!IsValidPassword(txtPassword.Password))
                {
                    MessageBox.Show("Пароль должен содержать хотя бы одну цифру, одну букву и один из символов: ! @ # ? $",
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtPassword.Focus();
                    return;
                }
                if (txtPassword.Password != txtConfirmPassword.Password)
                {
                    MessageBox.Show("Пароли не совпадают!", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtConfirmPassword.Focus();
                    return;
                }
                var newUser = new Connection.Users
                {
                    Email = txtEmail.Text,
                    PasswordHash = txtPassword.Password, 
                    PhoneNumber = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text,
                    UserRole = "Customer", 
                    IsActive = true
                };
                Connection.Connection.db.Users.Add(newUser);
                Connection.Connection.db.SaveChanges();
                var newProfile = new Connection.UserProfiles
                {
                    UserID = newUser.UserID,
                    LastName = txtLastName.Text,
                    FirstName = txtFirstName.Text,
                    MiddleName = string.IsNullOrWhiteSpace(txtMiddleName.Text) ? null : txtMiddleName.Text,
                };

                Connection.Connection.db.UserProfiles.Add(newProfile);
                Connection.Connection.db.SaveChanges();

                MessageBox.Show("Регистрация прошла успешно! Теперь вы можете войти в систему.",
                              "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при регистрации: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
