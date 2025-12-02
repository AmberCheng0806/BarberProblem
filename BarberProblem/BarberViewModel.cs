using BarberProblem.Enum;
using PropertyChanged;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using static BarberProblem.Contract.BarberContract;

namespace BarberProblem
{
    [AddINotifyPropertyChangedInterface]
    internal class BarberViewModel : IBarberView
    {
        public BarberStatus BarberStatus { get; set; }
        public string BarberChairStatus { get; set; } = "空位";
        public ObservableCollection<string> WaitingChairs { get; set; } = new ObservableCollection<string>()
        {
            "空位",
            "空位",
            "空位",
            "空位",
            "空位"
        };
        public ICommand AddCommand { get; set; }
        public ICommand AddSevenCommand { get; set; }
        public IBarberPresenter BarberPresenter { get; set; }
        public string CustomerName { get; set; }
        public string Message { get; set; }
        public BarberViewModel()
        {
            BarberPresenter = new BarberPresenter(this);
            BarberPresenter.BarberShopOpening();
            AddCommand = new RelayCommand<string>(this.BarberPresenter.AddCustomerNameRequest);
            AddSevenCommand = new RelayCommand(BarberPresenter.AddSevenCustomers);
        }

        public void RefreshWaitingChairs(List<string> customers)
        {
            Application.Current.Dispatcher.InvokeAsync(() =>
            {
                WaitingChairs.Clear();
                int diff = 5 - customers.Count;
                if (customers.Count > 0) customers.ForEach(x => WaitingChairs.Add(x));
                for (int i = 0; i < diff; i++) { WaitingChairs.Add("空位"); }
            });
        }

        public void UpdateMessage(string message)
        {
            Application.Current.Dispatcher.InvokeAsync(() =>
            {
                Message += message + "\r\n";
            });
        }

        public void UpdateBarberStatus(BarberStatus barberStatus)
        {
            Application.Current.Dispatcher.InvokeAsync(() =>
            {
                BarberStatus = barberStatus;
            });
        }

        public void UpdateBarberChairStatus(string status)
        {
            Application.Current.Dispatcher.InvokeAsync(() =>
            {
                BarberChairStatus = status;
            });
        }
    }
}
