using DataAccessLayer.Abstract;
using DataAccessLayer.Context;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories
{
    public class GenericRepository<T> : IGenericDal<T> where T : class
    {
        CampContext context = new CampContext();
        private readonly DbSet<T> _object;
        public GenericRepository()
        {
            _object = context.Set<T>();
        }
        public void Delete(T entity)
        {

            var deletedEntity = context.Entry(entity);
            deletedEntity.State= EntityState.Deleted;
            context.SaveChanges();

        }

        public List<T> GetAll()
        {
            return _object.ToList();
        }

        public T GetById(int id)
        {
            return _object.Find(id);
        }

        public void Insert(T entity)
        {
            var addedEntity = context.Entry(entity);
            addedEntity.State = EntityState.Added;
            context.SaveChanges();
        }

        public void Update(T entity)
        {
            var updatedEntity = context.Entry(entity);
            updatedEntity.State = EntityState.Modified;
            context.SaveChanges();
        }
    }
}
/*
 burada ne yaptık?
    1. GenericRepository sınıfı, IGenericDal arayüzünü uygulayarak CRUD işlemlerini gerçekleştiren genel bir depo sınıfıdır.
    2. CampContext sınıfını kullanarak veritabanı işlemlerini yönetiriz.
    3. DbSet<T> türünde bir _object alanı tanımlayarak, T türündeki varlıklar üzerinde işlemler yaparız.
    4. CRUD işlemlerini Entity Framework'ün sağladığı yöntemlerle gerçekleştiririz.
    CRUD: Create, Read, Update, Delete
    
 */