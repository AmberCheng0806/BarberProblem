using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarberProblem.Model
{
    internal class Customer
    {
        public string Name { get; set; }
        public TaskCompletionSource<bool> Ticket { get; set; } = new TaskCompletionSource<bool>(false);
        public Customer(string name) { Name = name; }
    }
}
