using System;
using System.Collections.Generic;

namespace AkilliEvYonetimi
{
    public enum CihazTuru
    {
        Lamba,
        Klima,
        GuvenlikSistemi
    }

    public class Cihaz
    {
        public int Kimlik { get; private set; }
        public string Ad { get; set; }
        public CihazTuru Tur { get; set; }
        public bool AcikMi { get; private set; }

        public Cihaz(int kimlik, string ad, CihazTuru tur)
        {
            Kimlik = kimlik;
            Ad = ad;
            Tur = tur;
            AcikMi = false;
        }

        public void Ac()
        {
            AcikMi = true;
        }

        public void Kapat()
        {
            AcikMi = false;
        }

        public void BilgileriGoster()
        {
            string durum;

            if (AcikMi)
            {
                durum = "Açık";
            }
            else
            {
                durum = "Kapalı";
            }
            
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: {Tur} | Durum: {durum}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Cihaz> cihazlar = new List<Cihaz>
            {
                new Cihaz(1, "Salon Lambası", CihazTuru.Lamba),
                new Cihaz(2, "Salon Kliması", CihazTuru.Klima),
                new Cihaz(3, "Giriş Kapısı Alarmı", CihazTuru.GuvenlikSistemi)
            };

            bool devam = true;

            while (devam)
            {
                Console.WriteLine("\n--- Akıllı Ev Cihaz Yönetimi ---");
                Console.WriteLine("1. Cihazları Listele");
                Console.WriteLine("2. Yeni Cihaz Ekle");
                Console.WriteLine("3. Cihaz Aç");
                Console.WriteLine("4. Cihaz Kapat");
                Console.WriteLine("5. Çıkış");
                Console.Write("Seçiminiz: ");

                string secim = Console.ReadLine();
                Console.WriteLine();

                switch (secim)
                {
                    case "1":
                        CihazlariListele(cihazlar);
                        break;

                    case "2":
                        YeniCihazEkle(cihazlar);
                        break;

                    case "3":
                        CihazDurumDegistir(cihazlar, true);
                        break;

                    case "4":
                        CihazDurumDegistir(cihazlar, false);
                        break;

                    case "5":
                        devam = false;
                        Console.WriteLine("Programdan çıkılıyor...");
                        break;

                    default:
                        Console.WriteLine("Hata! Geçersiz bir seçim yaptınız.");
                        break;
                }
            }
        }

        static void CihazlariListele(List<Cihaz> cihazlar)
        {
            if (cihazlar.Count == 0)
            {
                Console.WriteLine("Sistemde kayıtlı cihaz bulunmamaktadır.");
                return;
            }

            Console.WriteLine("--- Kayıtlı Cihazlar ---");
            foreach (Cihaz cihaz in cihazlar)
            {
                cihaz.BilgileriGoster();
            }
        }

        static void YeniCihazEkle(List<Cihaz> cihazlar)
        {
            Console.Write("Cihaz Kimliği: ");
            int kimlik = Convert.ToInt32(Console.ReadLine());

            if (CihazBul(cihazlar, kimlik) != null)
            {
                Console.WriteLine($"Hata! {kimlik} kimliğine sahip bir cihaz zaten sistemde bulunmaktadır.");
                return;
            }

            Console.Write("Cihaz Adı: ");
            string ad = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(ad))
            {
                Console.WriteLine("Hata! Cihaz adı boş bırakılamaz.");
                return;
            }

            Console.WriteLine("Cihaz Türü Seçiniz:");
            Console.WriteLine("1. Lamba");
            Console.WriteLine("2. Klima");
            Console.WriteLine("3. GuvenlikSistemi");
            Console.Write("Seçiminiz: ");

            string turSecimi = Console.ReadLine();
            Console.WriteLine();

            CihazTuru secilenTur;

            switch (turSecimi)
            {
                case "1":
                    secilenTur = CihazTuru.Lamba;
                    break;
                case "2":
                    secilenTur = CihazTuru.Klima;
                    break;
                case "3":
                    secilenTur = CihazTuru.GuvenlikSistemi;
                    break;
                default:
                    Console.WriteLine("Hata! Geçersiz cihaz türü seçtiniz.");
                    return;
            }

            Cihaz yeniCihaz = new Cihaz(kimlik, ad, secilenTur);
            cihazlar.Add(yeniCihaz);
            Console.WriteLine("Yeni cihaz başarıyla eklendi.");
        }

        static void CihazDurumDegistir(List<Cihaz> cihazlar, bool acilsinMi)
        {
            Console.Write("Cihaz Kimliği: ");
            int kimlik = Convert.ToInt32(Console.ReadLine());

            Cihaz hedefCihaz = CihazBul(cihazlar, kimlik);

            if (hedefCihaz == null)
            {
                Console.WriteLine($"Hata! {kimlik} kimliğine sahip bir cihaz bulunamadı.");
                return;
            }

            if (acilsinMi)
            {
                hedefCihaz.Ac();
                Console.WriteLine($"'{hedefCihaz.Ad}' açıldı.");
            }
            else
            {
                hedefCihaz.Kapat();
                Console.WriteLine($"'{hedefCihaz.Ad}' kapatıldı.");
            }
        }

        static Cihaz CihazBul(List<Cihaz> cihazlar, int kimlik)
        {
            foreach (Cihaz cihaz in cihazlar)
            {
                if (cihaz.Kimlik == kimlik)
                {
                    return cihaz;
                }
            }
            return null;
        }
    }
}
