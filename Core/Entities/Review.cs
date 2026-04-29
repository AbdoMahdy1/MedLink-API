using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class Review
    {
        public string Id { get; set; }
        public string PatientId { get; set; }
        public string NurseId { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime Date { get; set; }

        public Patient Patient { get; set; }
        public Nurse Nurse { get; set; }

        public Review()
        {
            Id = Guid.NewGuid().ToString();
            Date = DateTime.UtcNow;
        }
    }
}
