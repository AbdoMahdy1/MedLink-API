using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RepositoryInterfaces
{
    public interface INurseRepository
    {
        List<Nurse> GetAll();
        Nurse GetById(string id);
        Nurse GetByUserName(string username);
        void Add(Nurse nurse);
        void Update(Nurse nurse);
        void Delete(Nurse nurse);
    }
}
