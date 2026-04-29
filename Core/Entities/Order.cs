using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class Order
    {
        public string Id { get; set; }
        public string PatientId { get; set; }
        public string NurseId { get; set; }
        public string ServiceId { get; set; }
        public DateTime Date { get; set; }
        public string Type { get; set; }
        public string Address { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public decimal TotalPrice { get; set; }

        public Patient Patient { get; set; }
        public Nurse Nurse { get; set; }
        public NurseService NurseService { get; set; }

        public Order()
        {
            Id = Guid.NewGuid().ToString();
        }
    }
}
