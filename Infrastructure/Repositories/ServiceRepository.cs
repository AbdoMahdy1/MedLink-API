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
    public class ServiceRepository : IServiceRepository
    {
        private readonly MedLinkDbContext Context;
        public ServiceRepository(MedLinkDbContext context)
        {
            Context = context;
        }
        public void Add(NurseService service)
        {
            Context.Add(service);
            Context.SaveChanges();
        }

        public void Delete(NurseService service)
        {
            Context.Remove(service);
            Context.SaveChanges();
        }

        public List<NurseService> GetAll()
        {
            var Services = Context.NurseServices.ToList();
            return Services;
        }

        public NurseService GetById(string id)
        {
            return Context.NurseServices.FirstOrDefault(s => s.Id == id);
        }

        public void Update(NurseService service)
        {
            Context.NurseServices.Update(service);
            Context.SaveChanges();
        }
    }
}
