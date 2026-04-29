using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class Patient
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string? PhoneNumber { get; set; }
        public string Email { get; set; }
        public string? Address { get; set; }
        public string Gender { get; set; }
        public int Age { get; set; }

        public List<Order> Orders { get; set; }
        public List<Review> Reviews { get; set; }

        public AppUser User { get; set; }
    }
}
