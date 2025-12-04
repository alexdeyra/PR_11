using System;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace PR8.Pages
{
    public partial class LoginPage : Page
    {
        private string doctorsPath;

        public LoginPage()
        {
            InitializeComponent();
            doctorsPath = System.IO.Path.Combine(AppContext.BaseDirectory, @"files\doctors\");
            System.IO.Directory.CreateDirectory(doctorsPath);
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string id = LoginIdTextBox.Text.Trim();
                string password = LoginPasswordTextBox.Password;

                if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Заполните все поля", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!int.TryParse(id, out int doctorId) || doctorId < 10000 || doctorId > 99999)
                {
                    MessageBox.Show("ID доктора должен быть 5-значным числом", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string filename = $"D_{id}.json";
                string fullPath = System.IO.Path.Combine(doctorsPath, filename);

                if (!System.IO.File.Exists(fullPath))
                {
                    MessageBox.Show("Доктор с таким ID не найден", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string json = System.IO.File.ReadAllText(fullPath);
                var doctorData = JsonSerializer.Deserialize<Doctor>(json);

                if (doctorData == null || doctorData.Password != password)
                {
                    MessageBox.Show("Неверный пароль", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                NavigationService.Navigate(new MainDoctorPage(doctorData, id));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при входе: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegisterPage());
        }
    }
}