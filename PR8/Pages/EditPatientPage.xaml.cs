using PR8.Models;
using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace PR8.Pages
{
    public partial class EditPatientPage : Page
    {
        private NewPatient currentPatient;
        private NewPatient originalPatient;
        private string patientsPath;

        public EditPatientPage(NewPatient patient)
        {
            InitializeComponent();
            currentPatient = patient;
            patientsPath = Path.Combine(AppContext.BaseDirectory, "files", "patients");

            // Сохраняем оригинальные данные
            originalPatient = new NewPatient
            {
                LastName = patient.LastName,
                Name = patient.Name,
                MiddleName = patient.MiddleName,
                Birthday = patient.Birthday,
                PhoneNumber = patient.PhoneNumber,
                AppointmentStories = patient.AppointmentStories
            };

            LoadPatientData();
        }

        private void LoadPatientData()
        {
            LastNameTextBox.Text = currentPatient.LastName;
            NameTextBox.Text = currentPatient.Name;
            MiddleNameTextBox.Text = currentPatient.MiddleName;
            BirthdayDatePicker.SelectedDate = currentPatient.Birthday;
            PhoneTextBox.Text = currentPatient.PhoneNumber;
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

                if (birthday < DateTime.Now.AddYears(-150))
                {
                    MessageBox.Show("Дата рождения указана некорректно!", "Ошибка",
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

                // Проверка формата телефона
                if (!IsValidPhoneNumber(phone))
                {
                    MessageBox.Show("Пожалуйста, введите корректный номер телефона!\n\nПримеры:\n+7 (900) 123-45-67\n89001234567\n9001234567",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    PhoneTextBox.Focus();
                    return;
                }

                // Очистка данных
                lastName = CleanText(lastName);
                name = CleanText(name);
                middleName = CleanText(middleName);
                phone = CleanText(phone);

                // Нормализация номера телефона
                phone = NormalizePhoneNumber(phone);

                // Обновляем данные
                currentPatient.LastName = lastName;
                currentPatient.Name = name;
                currentPatient.MiddleName = middleName;
                currentPatient.Birthday = birthday;
                currentPatient.PhoneNumber = phone;

                // Сохраняем в файл
                SavePatientToFile();

                MessageBox.Show("Информация о пациенте успешно обновлена!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SavePatientToFile()
        {
            try
            {
                // Находим файл пациента по оригинальным данным
                var patientFiles = Directory.GetFiles(patientsPath, "P_*.json");
                foreach (var file in patientFiles)
                {
                    string json = File.ReadAllText(file);
                    var patient = JsonSerializer.Deserialize<NewPatient>(json);

                    if (patient != null &&
                        patient.LastName == originalPatient.LastName &&
                        patient.Name == originalPatient.Name &&
                        patient.MiddleName == originalPatient.MiddleName)
                    {
                        // Обновляем данные
                        patient.LastName = currentPatient.LastName;
                        patient.Name = currentPatient.Name;
                        patient.MiddleName = currentPatient.MiddleName;
                        patient.Birthday = currentPatient.Birthday;
                        patient.PhoneNumber = currentPatient.PhoneNumber;

                        // Сохраняем обратно
                        string updatedJson = JsonSerializer.Serialize(patient, new JsonSerializerOptions
                        {
                            WriteIndented = true
                        });

                        File.WriteAllText(file, updatedJson);
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            // Восстанавливаем оригинальные данные
            currentPatient.LastName = originalPatient.LastName;
            currentPatient.Name = originalPatient.Name;
            currentPatient.MiddleName = originalPatient.MiddleName;
            currentPatient.Birthday = originalPatient.Birthday;
            currentPatient.PhoneNumber = originalPatient.PhoneNumber;

            NavigationService.GoBack();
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

        private bool IsValidPhoneNumber(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            var digits = new string(phone.Where(char.IsDigit).ToArray());
            return digits.Length == 11 && (digits.StartsWith("7") || digits.StartsWith("8")) ||
                   digits.Length == 10;
        }

        private string NormalizePhoneNumber(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return phone;

            var digits = new string(phone.Where(char.IsDigit).ToArray());

            if (digits.Length == 11 && digits.StartsWith("8"))
            {
                return "7" + digits.Substring(1);
            }
            else if (digits.Length == 10)
            {
                return "7" + digits;
            }

            return digits;
        }
    }
}