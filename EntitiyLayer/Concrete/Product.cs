using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntitiyLayer.Concrete
{
    public class Product
    {

        public int ProductId { get; set; }
        public string Productname { get; set; }
        public int  ProductStock { get; set; }
        public decimal ProductPrice { get; set; }
        public string ProductDescription { get; set; }
        public int CategoryId { get; set; }
        public virtual Category Category { get; set; }
        //virtual: Category class'ından gelen özellikleri kullanabilmek için kullanılır.
        public List<Order> Orders { get; set; }
        // bir ürünün birden fazla siparişi olabilir, ilişki kurmak için kullanılır.

        //[NotMapped]
       // public string CategoryName { get; set; }

    }
}
