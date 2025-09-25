using DataAccessLayer.Abstract;
using DataAccessLayer.Context;
using DataAccessLayer.Repositories;
using EntitiyLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.EntityFraemwork
{
    public class EFProductDal : GenericRepository<Product>, IProductDal
    {
        public List<Object> GetProductWithCategory()
        {
            var context = new CampContext();
            var values = context.Products
                .Select(p => new 
                {
                    ProductId = p.ProductId,
                    Productname = p.Productname,
                    ProductStock = p.ProductStock,
                    ProductPrice = p.ProductPrice,
                    ProductDescription = p.ProductDescription,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category.CategoryName,
                }).ToList();
            return values.Cast<Object>().ToList();
        }
    }
}
