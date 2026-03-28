using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RepositoryInterfaces
{
    public interface IPatientRepository
    {
        Patient GetById(string id);
        Patient GetByUsername(string username);
        void Add(Patient patient);
        void Update(Patient patient);
        void Delete(Patient patient);
    }
}
