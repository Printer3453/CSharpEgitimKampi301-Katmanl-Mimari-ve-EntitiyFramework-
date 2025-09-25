using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace EntitiyLayer.Concrete
{
    public class Category
    {

        public int CategoryId { get; set; }// kendi kendine artan birincil anahtar olduğunu anlaması class ile aynı ada sahip olmalı ve sonuna Id eklenmeli 

        public string CategoryName { get; set; }

        public bool CategoryStatus { get; set; }
        public List<Product> Products { get; set; } // bir kategorinin birden fazla ürünü olabilir, ilişki kurmak için kullanılır.





        #region Field, Property, Variable, Method, Class, Interface, Enum, Struct, Namespace, Object, Constructor
        /*
        int x; //field, class içine tanımlanırsa

        public int y {  get; set; }//property, get set ile tanımlanırsa

        void fonksyon() 
        {
            int x;// değişken, fonksyon içine tanımlanırsa
        }

        Accses Modifier(Erişim Belirleyiciler)
        Public : Her yerden erişilebilir
        Private : Sadece tanımlandığı class içinden erişilebilir
        Internal : Sadece bulunduğu proje içinden erişilebilir
        Protected : Sadece tanımlandığı class ve o class'tan kalıtım alan class'lardan erişilebilir
        Protected Internal : Sadece bulunduğu proje içinden ve o class'tan kalıtım alan class'lardan erişilebilir
        Default : Sadece bulunduğu proje içinden erişilebilir (internal ile aynı)
        property : get set ile tanımlanır,
        field : class içine tanımlanır(int x;),
        değişken : fonksyon içine tanımlanır(int x; fonksyon içinde),
        Variable : değişken, fonksyon içine tanımlanır(int x; fonksyon içinde)
        Method : fonksyon, class içine tanımlanır(void fonksyon() {}),
        Class : Sınıf, class içine tanımlanır(public class Category {}),
        Interface : Arayüz, class içine tanımlanır(public interface ICategory {}),
        Enum : Sınıf, class içine tanımlanır(public enum CategoryType {}),
        Struct : Yapı, class içine tanımlanır(public struct CategoryStruct {}),
        Namespace : Ad alanı, class içine tanımlanır(namespace EntitiyLayer.Concrete {}),
        Object : Nesne, class içine tanımlanır(public class Category {}),
        Constructor : Yapıcı, class içine tanımlanır(public Category() {}),

        */
        #endregion

    }
}
