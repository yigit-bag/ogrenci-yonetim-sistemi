using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_OOP_Ogrenci_Yonetim_Sistemi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> ogrenciler = new List<Student>();
            int secim, silinecek;

            while (true)
            {
                Console.WriteLine("===== Öğrenci Yönetim Sistemi =====");
                Console.WriteLine("1. Öğrenci ekle");
                Console.WriteLine("2. Tüm öğrencileri listele");
                Console.WriteLine("3. Öğrenci Sil");
                Console.WriteLine("4. Başarılı öğrencileri listele");
                Console.WriteLine("0. Çıkış");
                Console.WriteLine();
                Console.Write("Seçiminiz: ");
                secim = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();

                if (secim == 1)
                {
                    Student newStudent = new Student();

                    Console.Write("Öğrencinin ismi: ");
                    newStudent.Name = Console.ReadLine();

                    Console.Write("Öğrencinin numarası: ");
                    newStudent.Number = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Öğrencinin ortalaması: ");
                    newStudent.Average = Convert.ToDouble(Console.ReadLine());

                    ogrenciler.Add(newStudent);
                    Console.WriteLine($"{newStudent.Name} sisteme eklendi. \n");
                }
                else if (secim == 2)
                {
                    if (ogrenciler.Count == 0)
                    {
                        Console.WriteLine("Kayıtlı öğrenci yok.");
                    }
                    else
                    {
                        foreach (Student student in ogrenciler)
                        {
                            student.BilgiYaz();
                        }
                        Console.WriteLine();
                    }
                }
                else if (secim == 3)
                {
                    Console.Write("Silmek istediğiniz öğrencinin numarası: ");
                    silinecek = Convert.ToInt32(Console.ReadLine());
                    Student bulunan = null;
                    foreach (Student student in ogrenciler)
                    {
                        if (student.Number == silinecek)
                        {
                            bulunan = student;
                        }
                    }
                    if (bulunan == null)
                    {
                        Console.WriteLine("Öğrenci bulunamadı!\n");
                    }
                    else
                    {
                        ogrenciler.Remove(bulunan);
                        Console.WriteLine($"{bulunan.Name} silindi.\n");
                    }
                }
                else if (secim == 4)
                {
                    bool basarili = false;

                    foreach (Student student in ogrenciler)
                    {
                        if (student.Average >= 3.50)
                        {
                            student.BilgiYaz();
                            basarili = true;
                        }
                    }
                    if (!basarili)
                    {
                        Console.WriteLine("Ortalaması 3.50 nin üstünde öğrenci yok.\n");
                    }
                    Console.WriteLine();
                }
                else if (secim == 0)
                {
                    Console.WriteLine("Çıkış yapılıyor...");
                    break;
                }
                else
                {
                    Console.WriteLine("Geçersiz seçim");
                }


                Console.ReadKey();
            }
        }
    }
}
