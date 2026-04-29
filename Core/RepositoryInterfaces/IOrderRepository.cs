using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RepositoryInterfaces
{
    public interface IOrderRepository
    {
        List<Order> GetAllByNurseId(string id);
        Order GetById(string id);
        void Add(Order order);
        void Update(Order order);
        void Delete(Order order);
    }
}
