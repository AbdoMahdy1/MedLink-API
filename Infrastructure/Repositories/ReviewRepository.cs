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
    public class ReviewRepository : IReviewRepository
    {
        private readonly MedLinkDbContext Context;
        public ReviewRepository(MedLinkDbContext context)
        {
            Context = context;
        }
        public void Add(Review review)
        {
            Context.Reviews.Add(review);
            Context.SaveChanges();
        }

        public void Delete(Review review)
        {
            Context.Reviews.Remove(review);
            Context.SaveChanges();
        }

        public List<Review> GetAll()
        {
            var Reviews = Context.Reviews.ToList();
            return Reviews;
        }

        public Review GetById(string id)
        {
            return Context.Reviews.FirstOrDefault(o => o.Id == id);
        }

        public void Update(Review review)
        {
            Context.Reviews.Update(review);
            Context.SaveChanges();
        }
    }
}
