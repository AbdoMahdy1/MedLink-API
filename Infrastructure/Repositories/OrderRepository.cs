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
    public class OrderRepository : IOrderRepository
    {
        private readonly MedLinkDbContext Context;
        public OrderRepository(MedLinkDbContext context)
        {
            Context = context;
        }
        public void Add(Order order)
        {
            Context.Orders.Add(order);
            Context.SaveChanges();
        }

        public void Delete(Order order)
        {
            Context.Orders.Remove(order);
            Context.SaveChanges();
        }

        public List<Order> GetAllByNurseId(string id)
        {
            var Orders = Context.Orders
                .Where(o => o.NurseId == id)
                .ToList();
            return Orders;
        }

        public Order GetById(string id)
        {
            return Context.Orders.FirstOrDefault(o => o.Id == id);
        }

        public void Update(Order order)
        {
            Context.Orders.Update(order);
            Context.SaveChanges();
        }
    }
}
