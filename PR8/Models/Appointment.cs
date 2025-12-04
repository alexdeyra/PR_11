using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PR8.Models
{
    public class Appointment : INotifyPropertyChanged
    {
        private DateTime date_ = DateTime.Now;
        public DateTime Date
        {
            get => date_;
            set
            {
                if (date_ != value)
                {
                    date_ = value;
                    OnPropertyChanged();
                }
            }
        }

        private int doctorId_;
        public int DoctorId
        {
            get => doctorId_;
            set
            {
                if (doctorId_ != value)
                {
                    doctorId_ = value;
                    OnPropertyChanged();
                }
            }
        }

        private string diagnosis_ = "";
        public string Diagnosis
        {
            get => diagnosis_;
            set
            {
                if (diagnosis_ != value)
                {
                    diagnosis_ = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsValid));
                }
            }
        }

        private string recommendations_ = "";
        public string Recommendations
        {
            get => recommendations_;
            set
            {
                if (recommendations_ != value)
                {
                    recommendations_ = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsValid));
                }
            }
        }

        public bool IsValid => !string.IsNullOrWhiteSpace(Diagnosis) && !string.IsNullOrWhiteSpace(Recommendations);

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}