using BarberProblem.Enum;
using BarberProblem.Model;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BarberProblem.Contract.BarberContract;

namespace BarberProblem
{
    internal class BarberPresenter : IBarberPresenter
    {
        public IBarberView View { get; set; }
        public ConcurrentQueue<Customer> CustomerNames { get; set; } = new ConcurrentQueue<Customer>();
        public BarberStatus BarberStatus { get; set; }
        public string BarberChairStatus { get; set; }

        public AutoResetEvent barberWakeSignal { get; set; } = new AutoResetEvent(false);
        public AutoResetEvent waitingSeatSignal { get; set; } = new AutoResetEvent(false);
        public object key = new object();
        public BarberPresenter(IBarberView barberView) { View = barberView; }

        public async void AddCustomerNameRequest(string customerName)
        {
            if (CustomerNames.Count >= 5)
            {
                View.UpdateMessage($"等待椅已滿，{customerName}離開店");
                return;
            }
            Customer customer = new Customer(customerName);
            CustomerNames.Enqueue(customer);
            View.RefreshWaitingChairs(CustomerNames.Select(x => x.Name).ToList());
            View.UpdateMessage($"{customerName}進入等待椅");
            if (BarberStatus == BarberStatus.睡覺)
            {
                barberWakeSignal.Set();
            }
            await customer.Ticket.Task;
            View.UpdateMessage($"{customer.Name}前往理髮椅");
            View.RefreshWaitingChairs(CustomerNames.Select(x => x.Name).ToList());
            await Task.Delay(2000);
        }

        public void BarberShopOpening()
        {
            Task.Run(async () =>
            {
                while (true)
                {
                    if (CustomerNames.Count == 0)
                    {
                        BarberStatus = Enum.BarberStatus.睡覺;
                        View.UpdateBarberStatus(BarberStatus);
                        View.UpdateMessage("理髮師睡覺中");
                        barberWakeSignal.WaitOne();
                        BarberStatus = Enum.BarberStatus.準備中;
                        View.UpdateMessage("Barber準備工作中");
                        await Task.Delay(2000);
                    }
                    if (!CustomerNames.TryDequeue(out Customer? customer) && (customer == null))
                        continue;
                    customer.Ticket.SetResult(true);
                    View.UpdateBarberChairStatus(customer.Name);
                    View.UpdateBarberStatus(BarberStatus.工作);
                    View.UpdateMessage($"{customer.Name}進入理髮椅，理髮師工作中，預計耗時10秒");
                    await Task.Delay(10000);
                    View.UpdateMessage($"{customer.Name}的理髮工作完成");
                }
            });
        }

        public void AddSevenCustomers()
        {
            Parallel.For(0, 7, async (i, token) =>
            {
                string name = i.ToString();
                lock (key)
                    AddCustomerNameRequest(name);
            });
        }
    }
}
