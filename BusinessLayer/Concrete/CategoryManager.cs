using BusinessLayer.Abstract;
using DataAccessLayer.Abstract;
using EntitiyLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Concrete
{
    public class CategoryManager : ICategoryService
    {
        //Burada ICategoryDal'ı kullanarak veri erişim katmanına bağımlılığı azaltıyoruz.
        //Yani CategoryManager sınıfı, ICategoryDal arayüzüne bağımlıdır ve bu arayüzü
        //kullanarak veri erişim işlemlerini gerçekleştirir.

        private readonly ICategoryDal _categoryDal;

        public CategoryManager(ICategoryDal categoryDal)
        {
            _categoryDal = categoryDal;
        }

        public void TDelete(Category entity)
        {
            _categoryDal.Delete(entity);
        }

        public List<Category> TGetAll()
        {
            return _categoryDal.GetAll();
        }

        public Category TGetById(int id)
        {
            return _categoryDal.GetById(id);
        }

        public void TInsert(Category entity)
        {
            _categoryDal.Insert(entity);
        }

        public void TUpdate(Category entity)
        {
            _categoryDal.Update(entity);
        }
    }


}

/*
Burada ne yaptık?

1. ICategoryDal arayüzünü kullanarak veri erişim katmanına bağımlılığı azalttık.
2. Constructor Injection yöntemiyle ICategoryDal türünde bir nesne alarak _categoryDal alanına atadık.
3. CRUD işlemlerini ICategoryDal arayüzü üzerinden gerçekleştirdik.

CRUD: Create, Read, Update, Delete

 */
