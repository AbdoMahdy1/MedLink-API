using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RepositoryInterfaces
{
    public interface IServiceRepository
    {
        List<NurseService> GetAll();
        NurseService GetById(string id);
        void Add(NurseService service);
        void Update(NurseService service);
        void Delete(NurseService service);
    }
}
