using Core.Entities;
using Core.RepositoryInterfaces;
using Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class NurseRepository : INurseRepository
    {
        private readonly MedLinkDbContext Context;
        public NurseRepository(MedLinkDbContext context)
        {
            Context = context;
        }

        public void Add(Nurse nurse)
        {
            Context.Add(nurse);
            Context.SaveChanges();
        }

        public void Delete(Nurse nurse)
        {
            Context.Remove(nurse);
            Context.SaveChanges();
        }

        public  List<Nurse> GetAll()
        {
            var Nurses = Context.Nurses.ToList();
            return Nurses;
        }

        public Nurse GetById(string id)
        {
            return Context.Nurses.FirstOrDefault(n => n.Id == id);
        }

        public Nurse GetByUserName(string username)
        {
            return Context.Nurses.FirstOrDefault(n => n.Name == username);
        }

        public void Update(Nurse nurse)
        {
            Context.Update(nurse);
            Context.SaveChanges();
        }
    }
}
