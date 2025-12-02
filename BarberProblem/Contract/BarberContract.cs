using BarberProblem.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarberProblem.Contract
{
    internal class BarberContract
    {
        public interface IBarberPresenter
        {
            void AddCustomerNameRequest(string customerName);
            void BarberShopOpening();
            void AddSevenCustomers();
        }
        public interface IBarberView
        {
            void RefreshWaitingChairs(List<string> customers);
            void UpdateMessage(string message);
            void UpdateBarberStatus(BarberStatus barberStatus);
            void UpdateBarberChairStatus(string status);
        }
    }
}
