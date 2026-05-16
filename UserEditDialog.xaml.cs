using Lab_11_be.Models;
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

namespace Lab_11_be
{
    /// <summary>
    /// Логика взаимодействия для UserEditDialog.xaml
    /// </summary>
    public partial class UserEditDialog : Window
    {
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public string Email { get; private set; }
        public string PhoneNumber { get; private set; }
        public string DeliveryAddress { get; private set; }
        public string Role { get; private set; }

        public UserEditDialog(Customer user, bool isAdminMode = true)
        {
            InitializeComponent();
            FirstNameBox.Text = user.FirstName;
            LastNameBox.Text = user.LastName;
            EmailBox.Text = user.Email;
            PhoneBox.Text = user.PhoneNumber;
            AddressBox.Text = user.DeliveryAddress;
            if (isAdminMode)
                RoleCombo.SelectedItem = user.Role == "Admin" ? RoleCombo.Items[1] : RoleCombo.Items[0];
            else
            {
                RoleLabel.Visibility = Visibility.Collapsed;
                RoleCombo.Visibility = Visibility.Collapsed;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FirstNameBox.Text) || string.IsNullOrWhiteSpace(LastNameBox.Text) ||
                string.IsNullOrWhiteSpace(EmailBox.Text) || string.IsNullOrWhiteSpace(PhoneBox.Text) ||
                string.IsNullOrWhiteSpace(AddressBox.Text))
            {
                MessageBox.Show("Заполните все поля.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            FirstName = FirstNameBox.Text.Trim();
            LastName = LastNameBox.Text.Trim();
            Email = EmailBox.Text.Trim();
            PhoneNumber = PhoneBox.Text.Trim();
            DeliveryAddress = AddressBox.Text.Trim();
            Role = (RoleCombo.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Customer";
            DialogResult = true;
            Close();
        }
        private void Cancel_Click(object sender, RoutedEventArgs e) { DialogResult = false; Close(); }
    }
}
