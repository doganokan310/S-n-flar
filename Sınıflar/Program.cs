using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sınıflar
{
    class Program
    {
        static void Main(string[] args)
        {
            Araba arbsnf = new Araba();
            arbsnf.Renk = "siyah";
            arbsnf.fiyat = 150000;
            arbsnf.model = "2016";
            arbsnf.vites = "otomatik";
            arbsnf.plaka = "16-Bursa";
            Console.WriteLine("Araba Rengi:" + arbsnf.Renk);
            Console.WriteLine("Araba Fiyat:" + arbsnf.fiyat);
            Console.WriteLine("Araba Model Yılı:" + arbsnf.model);
            Console.WriteLine(" Vites Türü" + arbsnf.vites);
            Console.WriteLine("Plaka:" + arbsnf.plaka);
            Console.Read();
        }
    }
}
