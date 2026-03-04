using System;
using System.Collections;
using System.Collections.Generic;

namespace değer_ve_refereans_tipleri_arayList_
{
    class Program
    {
        static void Main(string[] args)
        {
            //ArayListAcıklama();
            //TipGüvenlikliKoleksiyon();
            DictionaryUygulaması();
        }

        static void ArayListAcıklama()
        {

            ArrayList cities = new ArrayList();// obje tipinde alır
            cities.Add("ankara");
            cities.Add(1);
            cities.Add('A');
            cities.Add(1.345);
            cities.Add(new Customer { Id = 1, FirstName = "hüseyin" });
            foreach (var city in cities)
            {
                Console.WriteLine(city);
            }
            Customer customer = new Customer { Id = 1, FirstName = "cemal" };
            Console.WriteLine(customer.FirstName);
            //her tipi aldığı için tip güvenlikli değildir ve bu bazen sıkıntı yapabilir
            //
        }
        static void TipGüvenlikliKoleksiyon()
        {
            /*  List<string> cities = new List<string>();
              cities.Add("ankara");
              cities.Add("İstanbul");
              foreach (var city in cities)
              {
                  Console.WriteLine(city);
              }
          */

      //      List<Customer> customers = new List<Customer>();
      //      customers.Add(new Customer { Id = 2, FirstName = "hüseyin" });
      //      customers.Add(new Customer {Id=1,FirstName="cemal" });

            List<Customer> customers2 = new List<Customer> { 
                new Customer{Id=1,FirstName="azra" },
                new Customer {Id=2,FirstName="rükiye" } 
            };


            foreach (var item in customers2)
            {
                Console.WriteLine(item.FirstName);
            }
        }
        static void DictionaryUygulaması()
        {  // birnevi sözlük veya anahtar değer dir
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            dictionary.Add("book","kitap");
            dictionary.Add("table", "tablo");
            dictionary.Add("cumpoter", "bilgisayar");

            Console.WriteLine(dictionary["table"]);
            //Console.WriteLine(dictionary["glass"]);//hata verir
            foreach (var item in dictionary)
            {
                Console.WriteLine(item.Key);
                Console.WriteLine(item.Value);
                Console.WriteLine(item);
            }

            // dictionary ler de bir koleksiyondur yani koleksiyonlarda bulunan metotlara
            // sahiptir ama kendine has metodlarıda vardır
        }
    }
    class Customer
    {
        public int Id { get; set; }
        public string FirstName{ get; set; }
    }
}
