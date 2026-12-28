using System;
using System.Collections.Generic;
using System.Text;
using EShop.Models;

namespace EShop.DataAccess.Repository.IRepository
{
    public interface IOrderHeaderRepository : IRepository<OrderHeader>
    {
        void Update(OrderHeader orderHeader);
    }
}
