using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.RepositoryInterfaces
{
    public interface IReviewRepository
    {
        List<Review> GetAll();
        Review GetById(string id);
        void Add(Review review);
        void Update(Review review);
        void Delete(Review review);
    }
}
