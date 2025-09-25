using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntitiyLayer.Concrete
{
    public class Customer
    {

        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerSurname { get; set; }
        public string CustomerDistrict { get; set; } 
        public string CustomerCity { get; set; }
        public List<Order> Orders { get; set; } // bir müşterinin birden fazla siparişi olabilir, ilişki kurmak için kullanılır.
        public bool CustomerStatus { get; set; } // Müşterinin aktif mi pasif mi olduğunu belirtir.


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

         
         */

    }
}
