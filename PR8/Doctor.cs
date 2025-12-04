using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PR8
{
    public class Doctor : INotifyPropertyChanged
    {
        private int id_;
        public int ID
        {
            get => id_;
            set
            {
                if (id_ != value)
                {
                    id_ = value;
                    OnPropertyChanged();
                }
            }
        }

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

        private string specialisation_ = "";
        public string Specialisation
        {
            get => specialisation_;
            set
            {
                if (specialisation_ != value)
                {
                    specialisation_ = value;
                    OnPropertyChanged();
                }
            }
        }

        private string password_ = "";
        public string Password
        {
            get => password_;
            set
            {
                if (password_ != value)
                {
                    password_ = value;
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