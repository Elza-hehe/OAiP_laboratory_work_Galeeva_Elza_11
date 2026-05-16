using Lab_11_be.Data;
using Lab_11_be.Models;
using System;
using System.Collections.Generic;
using System.Linq;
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

namespace Lab_11_be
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

        private void RegisterUser_Click(object sender, RoutedEventArgs e)
        {
            string firstName = FirstNameBox.Text.Trim();
            string lastName = LastNameBox.Text.Trim();
            DateTime? birthDate = BirthDatePicker.SelectedDate;
            string email = EmailBox.Text.Trim();
            string password = PasswordBox.Password;
            string phone = PhoneBox.Text.Trim();
            string address = AddressBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(firstName))
            {
                MessageBox.Show("имя обязательно для заполнения.", "ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            string namePattern = @"^[A-Za-zА-Яа-яЁё]+(?:[-'][A-Za-zА-Яа-яЁё]+)*$";
            if (!Regex.IsMatch(firstName, namePattern))
            {
                MessageBox.Show("имя может содержать только буквы и один дефис",
                    "ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(lastName))
            {
                MessageBox.Show("фамилия обязательна для заполнения.", "ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!Regex.IsMatch(lastName, namePattern))
            {
                MessageBox.Show("фамилия может содержать только буквы и один дефис",
                    "ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (birthDate == null)
            {
                MessageBox.Show("выберите дату рождения.", "ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            DateTime today = DateTime.Today;
            DateTime minDate = new DateTime(1920, 1, 1);
            if (birthDate.Value < minDate)
            {
                MessageBox.Show("дата рождения не может быть раньше 1920 года.", "ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (birthDate.Value > today)
            {
                MessageBox.Show("дата рождения не может быть в будущем.", "ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            int age = today.Year - birthDate.Value.Year;
            if (birthDate.Value.Date > today.AddYears(-age)) age--;
            if (age < 5)
            {
                MessageBox.Show("возраст должен быть не менее 5 лет.", "ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (age > 120)
            {
                MessageBox.Show("проверьте правильность даты рождения.", "ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("email обязателен для заполнения.","ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                if (addr.Address != email)
                    throw new Exception();
            }
            catch
            {
                MessageBox.Show("введите корректный email", "ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("пароль обязателен для заполнения.", "ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (password.Length < 6)
            {
                MessageBox.Show("пароль должен содержать не менее 6 символов.", "ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!Regex.IsMatch(password, @"[A-Za-z]") || !Regex.IsMatch(password, @"[0-9]"))
            {
                MessageBox.Show("пароль должен содержать хотя бы одну букву и одну цифру.", "ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("номер телефона обязателен для заполнения.", "ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            string phonePattern = @"^\+?[0-9]{10,15}$";
            if (!Regex.IsMatch(phone, phonePattern))
            {
                MessageBox.Show("Номер телефона должен содержать от 10 до 15 цифр",
                                            "ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(address))
            {
                MessageBox.Show("адрес доставки обязателен для заполнения.", "ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (address.Length < 5)
            {
                MessageBox.Show("адрес доставки слишком короткий, должно быть не менее 5 символов", "ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var context = new AppDbContext())
            {
                if (context.Customers.Any(c => c.Email == email))
                {
                    MessageBox.Show("пользователь с таким email уже зарегистрирован.", "ошибка ", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var newCustomer = new Customer
                {
                    FirstName = firstName,
                    LastName = lastName,
                    BirthDate = birthDate.Value,
                    Email = email,
                    Password = password, 
                    PhoneNumber = phone,
                    DeliveryAddress = address,
                    Role = "Admin"
                };

                context.Customers.Add(newCustomer);
                context.SaveChanges();

                MessageBox.Show("регистрация успешно завершена!", "Ура", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
        }

        private void BackToLogin_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
