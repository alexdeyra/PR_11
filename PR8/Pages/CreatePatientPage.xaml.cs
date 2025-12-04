using System;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace PR8.Pages
{
    public partial class CreatePatientPage : Page
    {
        private string patientsPath;

        public CreatePatientPage()
        {
            try
            {
                InitializeComponent();

                patientsPath = Path.Combine(AppContext.BaseDirectory, "files", "patients");
                Directory.CreateDirectory(patientsPath);

                // Устанавливаем дату рождения по умолчанию (30 лет назад)
                BirthdayDatePicker.SelectedDate = DateTime.Now.AddYears(-30);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации страницы: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string lastName = LastNameTextBox.Text.Trim();
                string name = NameTextBox.Text.Trim();
                string middleName = MiddleNameTextBox.Text.Trim();
                DateTime birthday = BirthdayDatePicker.SelectedDate ?? DateTime.Now.AddYears(-30);
                string phone = PhoneTextBox.Text.Trim();

                // Валидация
                if (string.IsNullOrWhiteSpace(lastName))
                {
                    MessageBox.Show("Пожалуйста, введите фамилию пациента!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    LastNameTextBox.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Пожалуйста, введите имя пациента!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    NameTextBox.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(middleName))
                {
                    MessageBox.Show("Пожалуйста, введите отчество пациента!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    MiddleNameTextBox.Focus();
                    return;
                }

                if (birthday > DateTime.Now)
                {
                    MessageBox.Show("Дата рождения не может быть в будущем!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    BirthdayDatePicker.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(phone))
                {
                    MessageBox.Show("Пожалуйста, введите телефон пациента!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    PhoneTextBox.Focus();
                    return;
                }

                // Очистка данных
                lastName = CleanText(lastName);
                name = CleanText(name);
                middleName = CleanText(middleName);
                phone = CleanText(phone);

                // Генерация ID пациента
                string patientId = GeneratePatientId();

                // Создание объекта пациента
                var patientData = new Models.NewPatient
                {
                    Id = patientId,
                    LastName = lastName,
                    Name = name,
                    MiddleName = middleName,
                    Birthday = birthday,
                    PhoneNumber = phone
                };

                // Сохранение в файл
                string filename = $"P_{patientId}.json";
                string fullPath = Path.Combine(patientsPath, filename);

                string json = JsonSerializer.Serialize(patientData, new JsonSerializerOptions
                {
                    WriteIndented = true
                });

                File.WriteAllText(fullPath, json);

                MessageBox.Show($"Пациент успешно создан!\nID пациента: {patientId}", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании пациента: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private string GeneratePatientId()
        {
            Random random = new Random();
            string id;

            do
            {
                id = random.Next(1000000, 9999999).ToString();
            }
            while (File.Exists(Path.Combine(patientsPath, $"P_{id}.json")));

            return id;
        }

        private string CleanText(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            char[] dangerousChars = { '<', '>', '|', '\"', ':', '?', '*', '/', '\\' };
            foreach (char c in dangerousChars)
            {
                text = text.Replace(c.ToString(), "");
            }

            return text.Trim();
        }
    }
}