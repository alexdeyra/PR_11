using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace PR8.Pages
{
    public partial class MainDoctorPage : Page, INotifyPropertyChanged
    {
        private Doctor currentDoctor;
        private string doctorId;
        private string patientsPath;

        private ObservableCollection<Models.NewPatient> patients_ = new ObservableCollection<Models.NewPatient>();
        public ObservableCollection<Models.NewPatient> Patients
        {
            get => patients_;
            set
            {
                patients_ = value;
                OnPropertyChanged(nameof(Patients));
            }
        }

        private Models.NewPatient selectedPatient_;
        public Models.NewPatient SelectedPatient
        {
            get => selectedPatient_;
            set
            {
                selectedPatient_ = value;
                OnPropertyChanged(nameof(SelectedPatient));
            }
        }

        public string DoctorInfo => $"{currentDoctor.LastName} {currentDoctor.Name} {currentDoctor.MiddleName} - {currentDoctor.Specialisation}";
        public string DoctorId => $"ID: {doctorId}";

        public MainDoctorPage(Doctor doctor, string id)
        {
            InitializeComponent();
            currentDoctor = doctor;
            doctorId = id;
            patientsPath = Path.Combine(AppContext.BaseDirectory, @"files\patients\");
            Directory.CreateDirectory(patientsPath);

            LoadPatients();
            DataContext = this;
        }

        private void LoadPatients()
        {
            try
            {
                Patients.Clear();
                if (Directory.Exists(patientsPath))
                {
                    var patientFiles = Directory.GetFiles(patientsPath, "P_*.json");
                    foreach (var file in patientFiles)
                    {
                        try
                        {
                            string json = File.ReadAllText(file);
                            var patientData = JsonSerializer.Deserialize<Models.NewPatient>(json);
                            if (patientData != null)
                            {
                                string fileName = Path.GetFileNameWithoutExtension(file);
                                string id = fileName.Substring(2);
                                patientData.Id = id;
                                Patients.Add(patientData);
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Ошибка загрузки файла {file}: {ex.Message}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пациентов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CreatePatient_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CreatePatientPage());
        }

        private void StartAppointment_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPatient == null)
            {
                MessageBox.Show("Выберите пациента из списка", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            NavigationService.Navigate(new AppointmentPage(SelectedPatient));
        }

        private void EditPatient_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPatient == null)
            {
                MessageBox.Show("Выберите пациента из списка", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            NavigationService.Navigate(new EditPatientPage(SelectedPatient));
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}