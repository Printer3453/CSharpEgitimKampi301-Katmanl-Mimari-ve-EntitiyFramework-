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
    public class CustomerManager : ICustomerService
    {
        private readonly ICustomerDal _customerDal;

        public CustomerManager(ICustomerDal customerDal)
        {
            _customerDal = customerDal;
        }

        public void TDelete(Customer entity)
        {
            _customerDal.Delete(entity);
        }

        public List<Customer> TGetAll()
        {
            return _customerDal.GetAll();
        }

        public Customer TGetById(int id)
        {
            return _customerDal.GetById(id);
        }

        public void TInsert(Customer entity)
        {
            if (entity.CustomerName!="" && entity.CustomerName.Length>=3 &&
                entity.CustomerCity!=" " && entity.CustomerSurname!="" && 
                entity.CustomerName.Length<=30)
            {
                _customerDal.Update(entity);
            }
            else
            {
                //hata mesajı
            }
        }

        public void TUpdate(Customer entity)
        {
            if (entity.CustomerName != "" && entity.CustomerName.Length >= 3 &&
                entity.CustomerCity != " " && entity.CustomerSurname != "" &&
                entity.CustomerName.Length <= 30)
            {
                _customerDal.Update(entity);
            }
            else
            {
                //hata mesajı
            }
            
        }
    }
}
/*
 
    SOLID Prensipleri
        S : Single Responsibility Principle (Tek Sorumluluk Prensibi)
        ÖRNEK: Bir class sadece bir iş yapmalı ve o işi en iyi şekilde yapmalı.
        
        O : Open/Closed Principle (Açık/Kapalı Prensibi)
        ÖRNEK: Bir class yeni özellikler eklenerek genişletilebilir olmalı, ancak mevcut kodu değiştirmeden yapılmalı.
        
        L : Liskov Substitution Principle (Liskov Yerine Geçme Prensibi)
        ÖRNEK: Bir alt sınıf, üst sınıfın yerine geçebilmeli ve aynı işlevselliği sağlamalı.
        
        I : Interface Segregation Principle (Arayüz Ayrımı Prensibi)
        ÖRNEK: Büyük ve genel arayüzler yerine, daha küçük ve spesifik arayüzler kullanılmalı.
        
        D : Dependency Inversion Principle (Bağımlılıkların Tersine Çevrilmesi Prensibi)
        ÖRNEK: Yüksek seviyeli modüller, düşük seviyeli modüllere bağımlı olmamalı; her ikisi de soyutlamalara bağımlı olmalı.


Peki biz burada ne yaptık?
İlk baktıpımızda CategoryManager ile birebir aynı görünüyor. Evet, çünkü ikisi de aynı işi yapıyor.
Ama arada bir fark var. O da müşteri eklerken ve güncellerken bazı kurallar uyguluyoruz.
Örneğin:
CustomerManager'da ; müşteri adı boş olamaz, 3 karakterden az olamaz, 30 karakterden fazla olamaz, 
şehir boş olamaz, soyadı boş olamaz gibi bazı kurallar koyduk.

CategoryManager'da ise böyle bir kural yok, onun kuralları başkadır. Mesela kategoride müşteri sınıfından farklı olarak
ne gibi kurallar Olabilir? Yetkisiz bir kullanıcı kategori ekleyemez, kategori adı boş olamaz, 3 karakterden az olamaz, 20 karakterden fazla olamaz gibi.

Bu kuralları neden koyduk?
Çünkü iş kuralları (business rules) uygulamanın doğru ve tutarlı çalışmasını sağlar.


 */