using MVVM_demo.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MVVM_demo.ViewModels
{
    internal class MainWindowViewModel : BaseViewModel
    {
        private readonly Calculator _calculator = new();
        private decimal _price = 5000m;
        private decimal _persent = 10m;
        private bool _isNDS = true;

        public decimal TotalPrice => _calculator.FinalPrice(_price, _persent, _isNDS);
        public decimal Price
        {
            get => _price;
            set
            {
                if (SetProperty(ref _price, value))
                    NotifyAnoutChangeTotalPrice();
            }
        }
        public decimal Persent
        {
            get => _persent;
            set
            {
                if (SetProperty(ref _persent, value))
                    NotifyAnoutChangeTotalPrice();
            }
        }
    
    
        public bool IsNDS
        {
            get => _isNDS;
            set
            {
                if (SetProperty(ref _isNDS, value))
                    NotifyAnoutChangeTotalPrice();
            }
        }

        private void NotifyAnoutChangeTotalPrice()
        {
            OnPropertyChanged(nameof(TotalPrice));
        }
    }
}
