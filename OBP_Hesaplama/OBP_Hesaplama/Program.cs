using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OBP_Hesaplama
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Baslık

            Console.WriteLine("***** OBP Hesaplama Sistemi *****");

            // Yıl Sonu Notları

            Console.WriteLine();
            Console.WriteLine();

            double s9, s10, s11, s12, ortalama, obp;   // Terimler Girildi.

            Console.Write("9. Sınıf Yıl Sonu Ortalamanızı Giriniz: "); // 9. Sınıf Bilgileri Girilmesi İstendi.
            s9 = Convert.ToDouble(Console.ReadLine());


            Console.Write("10. Sınıf Yıl Sonu Ortalamanızı Giriniz: "); // 10. Sınıf Bilgileri Girilmesi İstendi.
            s10 = Convert.ToDouble(Console.ReadLine());


            Console.Write("11. Sınıf Yıl Sonu Ortalamanızı Giriniz: "); // 11. Sınıf Bilgileri Girilmesi İstendi.
            s11 = Convert.ToDouble(Console.ReadLine());


            Console.Write("12. Sınıf Yıl Sonu Ortalamanızı Giriniz: "); // 12. Sınıf Bilgileri Girilmesi İstendi.
            s12 = Convert.ToDouble(Console.ReadLine());


            bool gecensene;

            Console.Write("Geçen Sene Bir Programa Yerleştin Mi? "); // Geçen sene kullanıldıysa bu sene kullanamıyor.
            gecensene = Convert.ToBoolean(Console.ReadLine());

            if (gecensene == true)
            {
                Console.Write("\n" + "\n" + "-Bu Sene OBP Eklenmeyecek!-");
            }
            else 
            {
                ortalama = (s9 + s10 + s11 + s12) / 4; // 4 Yılın Ortalaması Hesaplandı.

                obp = ortalama * 60 / 100; // Ortalamanın Yüzde 60'ı alındı.


                Console.WriteLine("\n" + "\n" + "Lise Ortalamanız: " + ortalama); // Ortalama Ekrana Yazıldı.


                Console.WriteLine("\n" + "OBP: " + obp); // OBP Ekrana Yazıldı.
            }
            
            Console.ReadKey();

        }
    }
}
