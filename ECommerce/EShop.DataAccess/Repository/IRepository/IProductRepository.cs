using System;
using System.Collections.Generic;
using System.Text;
using EShop.Models;

namespace EShop.DataAccess.Repository.IRepository
{
    public interface IProductRepository : IRepository<Product>
    {
        void Update(Product product);
    }
}
