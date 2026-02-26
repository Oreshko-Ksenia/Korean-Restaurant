using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Korean.ViewModel
{
    public class ReserveViewModel : INotifyPropertyChanged
    {
        private string _reserveEmail;
        public string ReserveEmail
        {
            get { return _reserveEmail; }
            set
            {
                if (_reserveEmail != value)
                {
                    _reserveEmail = value;
                    OnPropertyChanged(nameof(ReserveEmail));
                }
            }
        }

        private DateTime _reserveDate;
        public DateTime ReserveDate
        {
            get { return _reserveDate; }
            set
            {
                if (_reserveDate != value)
                {
                    _reserveDate = value;
                    OnPropertyChanged(nameof(ReserveDate));
                }
            }
        }

        private int _reserveTable;
        public int ReserveTable
        {
            get { return _reserveTable; }
            set
            {
                if (_reserveTable != value)
                {
                    _reserveTable = value;
                    OnPropertyChanged(nameof(ReserveTable));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

