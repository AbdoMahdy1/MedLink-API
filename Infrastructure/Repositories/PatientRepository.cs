using Core.Entities;
using Core.RepositoryInterfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class PatientRepository : IPatientRepository
    {
        private readonly MedLinkDbContext Context;
        public PatientRepository(MedLinkDbContext context)
        {
            Context = context;
        }
        public void Add(Patient patient)
        {
            Context.Add(patient);
            Context.SaveChanges();
        }

        public void Delete(Patient patient)
        {
            Context.Remove(patient);
            Context.SaveChanges();
        }

        public Patient GetById(string id)
        {
            return Context.Patients.FirstOrDefault(p => p.Id == id);
        }

        public Patient GetByUsername(string username)
        {
            return Context.Patients.FirstOrDefault(p => p.Name == username);
        }

        public void Update(Patient patient)
        {
            Context.Update(patient);
            Context.SaveChanges();
        }
    }
}
