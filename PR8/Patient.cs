using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PR8
{
    public class Patient : INotifyPropertyChanged
    {
        private string name_ = "";
        public string Name
        {
            get => name_;
            set
            {
                if (name_ != value)
                {
                    name_ = value;
                    OnPropertyChanged();
                }
            }
        }

        private string lastname_ = "";
        public string LastName
        {
            get => lastname_;
            set
            {
                if (lastname_ != value)
                {
                    lastname_ = value;
                    OnPropertyChanged();
                }
            }
        }

        private string middlename_ = "";
        public string MiddleName
        {
            get => middlename_;
            set
            {
                if (middlename_ != value)
                {
                    middlename_ = value;
                    OnPropertyChanged();
                }
            }
        }

        private DateTime birthday_ = DateTime.Now;
        public DateTime Birthday
        {
            get => birthday_;
            set
            {
                if (birthday_ != value)
                {
                    birthday_ = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}