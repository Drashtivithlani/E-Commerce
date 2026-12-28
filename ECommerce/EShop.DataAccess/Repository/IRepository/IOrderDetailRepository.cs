using System;
using System.Collections.Generic;
using System.Text;
using EShop.Models;

namespace EShop.DataAccess.Repository.IRepository
{
    public interface IOrderDetailRepository : IRepository<OrderDetail>
    {
        void Update(OrderDetail orderDetail);
    }
}
