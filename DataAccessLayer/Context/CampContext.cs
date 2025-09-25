using EntitiyLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Context
{
    public class CampContext:DbContext
    {
        public DbSet<Category> Categories { get; set; }// Category class'ını temsil eder ve veritabanında Categories tablosu oluşturur.
        public DbSet<Product> Products { get; set; }// Product class'ını temsil eder ve veritabanında Products tablosu oluşturur.
        public DbSet<Order> Orders { get; set; }// Order class'ını temsil eder ve veritabanında Orders tablosu oluşturur.
        public DbSet<Customer> Customers { get; set; }// Customer class'ını temsil eder ve veritabanında Customers tablosu oluşturur.
        public DbSet<Admin> Admins { get; set; }
    }
}
/* 
  burada ne yaptık?
    1. CampContext sınıfı, Entity Framework'ün DbContext sınıfından türetilmiştir ve veritabanı işlemlerini yönetir.
    2. DbSet<T> türünde özellikler tanımlayarak, her bir varlık türü için bir tablo oluşturulmasını sağlar.
    3. Veritabanı bağlantısı ve yapılandırması DbContext tarafından otomatik olarak yönetilir.
    
 */