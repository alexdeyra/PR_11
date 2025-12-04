using System;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace PR8.Pages
{
    public partial class RegisterPage : Page
    {
        private string doctorsPath;

        public RegisterPage()
        {
            InitializeComponent();
            doctorsPath = Path.Combine(AppContext.BaseDirectory, @"files\doctors\");
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string lastName = LastNameTextBox.Text.Trim();
                string name = NameTextBox.Text.Trim();
                string middleName = MiddleNameTextBox.Text.Trim();
                string specialisation = SpecialisationTextBox.Text.Trim();
                string password = PasswordTextBox.Password;

                if (string.IsNullOrWhiteSpace(lastName) ||
                    string.IsNullOrWhiteSpace(name) ||
                    string.IsNullOrWhiteSpace(middleName) ||
                    string.IsNullOrWhiteSpace(specialisation) ||
                    string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Заполните все поля", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (password.Length < 4)
                {
                    MessageBox.Show("Пароль должен содержать минимум 4 символа", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string doctorId = GenerateDoctorId();
                string filename = $"D_{doctorId}.json";
                string fullPath = Path.Combine(doctorsPath, filename);

                var doctorData = new Doctor
                {
                    LastName = CleanText(lastName),
                    Name = CleanText(name),
                    MiddleName = CleanText(middleName),
                    Specialisation = CleanText(specialisation),
                    Password = CleanText(password)
                };

                string json = JsonSerializer.Serialize(doctorData, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                File.WriteAllText(fullPath, json);

                MessageBox.Show($"Врач зарегистрирован!\nВаш ID: {doctorId}\nЗапомните его для входа!",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при регистрации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private string GenerateDoctorId()
        {
            Random rnd = new Random();
            string id;
            do
            {
                id = rnd.Next(10000, 99999).ToString();
            }
            while (File.Exists(Path.Combine(doctorsPath, $"D_{id}.json")));
            return id;
        }

        private string CleanText(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            char[] dangerousChars = { '<', '>', '|', '\"', ':', '?', '*' };
            foreach (char c in dangerousChars)
            {
                input = input.Replace(c.ToString(), "");
            }
            return input.Trim();
        }
    }
}