using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class NurseService
    {
        public string Id { get; set; }
        public string NurseId { get; set; }
        public string ServiceName { get; set; }
        public decimal Price { get; set; }

        public Nurse Nurse { get; set; }
        public List<Order> Orders { get; set; }

        public NurseService()
        {
            Id = Guid.NewGuid().ToString();
        }
    }
}
