using System;
using System.Collections.Generic;
using System.Text;
using EShop.DataAccess.Data;
using EShop.DataAccess.Repository.IRepository;
using EShop.Models;

namespace EShop.DataAccess.Repository
{
    public class ProductImageRepository : Repository<ProductImage>, IProductImageRepository
    {
        private readonly ApplicationDbContext _db;

        public ProductImageRepository(ApplicationDbContext db) : base(db) 
        {
            _db = db;
        }
        public void Update(ProductImage image)
        {
            _db.ProductImages.Update(image);
        }
    }
}
