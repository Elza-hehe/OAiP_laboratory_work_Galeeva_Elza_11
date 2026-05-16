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
    /// Логика взаимодействия для InputDialog.xaml
    /// </summary>
    public partial class InputDialog : Window
    {
        public string SelectedValue { get; private set; }
        public InputDialog(string prompt, string[] options)
        {
            InitializeComponent();
            PromptText.Text = prompt;
            ComboBox.ItemsSource = options;
            if (options.Length > 0) ComboBox.SelectedIndex = 0;
        }
        private void Ok_Click(object sender, RoutedEventArgs e) { SelectedValue = ComboBox.SelectedItem as string; DialogResult = true; Close(); }
        private void Cancel_Click(object sender, RoutedEventArgs e) { DialogResult = false; Close(); }
    }
}
