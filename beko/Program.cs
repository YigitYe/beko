using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<double> islem_sureler = new List<double>();
        List<double> kesme_sureler = new List<double>();
        List<double> etiket_bantlama_sureler = new List<double>();
        List<double> paketleme_sureler = new List<double>();

        Console.WriteLine("Seçim yapınız:");
        Console.WriteLine("İşlem süresi için       + ");
        Console.WriteLine("Kesme süresi için       - ");
        Console.WriteLine("Etiket bantlama süresi  * ");
        Console.WriteLine("Paketleme süresi için   / ");

        char islem = Convert.ToChar(Console.ReadLine());

        List<double> secilenListe = null;
        string islemAdi = "";

        if (islem == '+')
        {
            secilenListe = islem_sureler;
            islemAdi = "İşlem";
        }
        else if (islem == '-')
        {
            secilenListe = kesme_sureler;
            islemAdi = "Kesme";
        }
        else if (islem == '*')
        {
            secilenListe = etiket_bantlama_sureler;
            islemAdi = "Etiket Bantlama";
        }
        else if (islem == '/')
        {
            secilenListe = paketleme_sureler;
            islemAdi = "Paketleme";
        }
        else
        {
            Console.WriteLine("Hatalı seçim yaptınız!");
            return;
        }

        Console.WriteLine($"\nLütfen 4 adet {islemAdi} süresi giriniz (saniye cinsinden):");

        for (int i = 0; i < 4; i++)
        {
            Console.Write($"{islemAdi} {i + 1} süresi: ");
            double sure = Convert.ToDouble(Console.ReadLine());
            secilenListe.Add(sure);
        }

        double ortalama = secilenListe.Average();
        double maksimum = secilenListe.Max();
        double minimum = secilenListe.Min();

        Console.WriteLine($"\n{islemAdi} sürelerinin ortalaması: {ortalama:F2} saniye");
        Console.WriteLine($"{islemAdi} sürelerinin maksimumu: {maksimum:F2} saniye");
        Console.WriteLine($"{islemAdi} sürelerinin minimumu: {minimum:F2} saniye");
    }
}