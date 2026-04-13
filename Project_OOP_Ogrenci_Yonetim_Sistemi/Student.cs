using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_OOP_Ogrenci_Yonetim_Sistemi
{
    internal class Student
    {
        public string Name { get; set; }
        public int Number { get; set; }
        private double average;
        public double Average
        {
            get { return average; }
            set
            {
                if (value < 0.00 || value > 4.00)
                    Console.WriteLine("Ortalama 0 ile 4 arasında olmalı!");
                else
                    average = value;
            }
        }
        public void BilgiYaz()
        {
            Console.WriteLine($"Ad: {Name} | Numara: {Number} | Ortalama: {Average}");
        }
    }
}
