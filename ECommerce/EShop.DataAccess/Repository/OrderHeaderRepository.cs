using System;
using System.Collections.Generic;
using System.Text;
using EShop.DataAccess.Data;
using EShop.DataAccess.Repository.IRepository;
using EShop.Models;

namespace EShop.DataAccess.Repository
{
    public class OrderHeaderRepository : Repository<OrderHeader>, IOrderHeaderRepository
    {
        private readonly ApplicationDbContext _db;

        public OrderHeaderRepository(ApplicationDbContext db) : base(db) 
        {
            _db = db;
        }
        public void Update(OrderHeader order)
        {
            _db.OrderHeaders.Update(order);
        }
    }
}
