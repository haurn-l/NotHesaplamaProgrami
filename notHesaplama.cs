using System;
using System.Collections.Generic;
using System.Text;

namespace DenemeProje.NotHesaplama
{
    internal class notHesaplama
    {
        public void Calistir()
        {
            Console.WriteLine("*Not Hesaplama Programi*");
            bool state = true;
            while (state)
            {
                int secim = SecimAl();
                state = Yonlendir(secim);
                              
            }
        }
        public int SecimAl()
        {
            while (true)
            {
                Console.WriteLine("Yapmak istediğniz islemi seciniz");
                Console.WriteLine("1) Not Hesapla: ");
                Console.WriteLine("2) Cikis ");
                Console.Write("seciminizi giriniz: ");
                int choice = Convert.ToInt32(Console.ReadLine());
                if (choice == 1 || choice == 2)
                {
                    return choice;
                }
                else
                {
                    Console.WriteLine("Hatali tuslama tekrar deneyiniz!");
                }
            }
        }
        public bool Yonlendir(int choice) {
            if(choice == 1)
            {
                NotlariAlveHesapla();
                return true;
            }
            else
            {
                Cikis();
                return false;
            }
        }
        public void Cikis()
        {
            Console.WriteLine("Cikis yapiliyor");
        }
        public void NotlariAlveHesapla()
        {
            Console.WriteLine("Sirasiyla istenilen notlari giriniz!");
           double vize = VizeNotuAl();
           double final = FinalNotuAl();
           double ort = OrtHesaplama(vize, final);
            HarfNotuHesapla(ort);
        }
        public double VizeNotuAl()
        {
            while (true)
            {
                Console.Write("Vize notunuzu giriniz (0-100): ");
                double vize = Convert.ToDouble(Console.ReadLine());
                if(vize >= 0 && vize <= 100)
                {
                    return vize;
                }
                else
                {
                    Console.WriteLine("Gecersiz not girdiniz, notlar 0 ile 100 arasinde olmalidir!");
                }
            }
        }
        public double FinalNotuAl()
        {
            while (true) 
            {
                Console.Write("Final notunuzu giriniz (0-100): ");
                double final = Convert.ToDouble(Console.ReadLine()); 

                if (final >= 0 && final <= 100)
                {
                    return final; 
                }
                else
                {
                    Console.WriteLine("Gecersiz not girdiniz, notlar 0 ile 100 arasinda olmalidir!");
                }
            }
        }
        public double OrtHesaplama(double vizeNotu, double finalNotu)
        {
        double ortalama = (vizeNotu * 0.40) + (finalNotu * 0.60);
            return ortalama;
        }
        public void HarfNotuHesapla(double ortalama)
        {
            string harfNotu = ortalama switch
            {
                >= 0 and < 50 => "FF Kaldiniz!",
                >= 50 and < 60 => "FD",
                >= 60 and < 65 => "DD",
                >= 65 and < 70 => "DC",
                >= 70 and < 75 => "CC",
                >=75 and < 80 => "CB",
                >=80 and < 85 => "BB",
                >=85 and < 90 => "BA",
                >=90 and <= 100 => "AA",
                _ =>"Gecersiz ortalama"
            };
            Console.WriteLine($"{ortalama:0.##} olan ortalamaninizin harf notu {harfNotu}");
        }

    }
}
