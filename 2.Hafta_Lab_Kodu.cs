using System;
using System.Collections.Generic;

namespace AkilliEvYonetimi
{
    public interface IAyarlanabilir
    {
        void AyarYap();
    }

    public abstract class Cihaz
    {
        public int Kimlik { get; private set; }
        public string Ad { get; set; }
        public bool AcikMi { get; private set; }

        protected Cihaz(int kimlik, string ad)
        {
            Kimlik = kimlik;
            Ad = ad;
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

        public abstract void BilgileriGoster();
    }

    public class Lamba : Cihaz, IAyarlanabilir
    {
        public int Parlaklik { get; private set; } = 50;

        public Lamba(int kimlik, string ad) : base(kimlik, ad)
        {
        }

        public void AyarYap()
        {
            if (!AcikMi)
            {
                Console.WriteLine($"Hata! '{Ad}' kapalı olduğu için parlaklık ayarlanamaz. Önce cihazı açınız.");
                return;
            }

            Console.Write("Yeni parlaklık değerini giriniz (1-100): ");
            if (!int.TryParse(Console.ReadLine(), out int yeniDeger))
            {
                Console.WriteLine($"Hata! Geçerli bir tam sayı giriniz. Mevcut parlaklık (%{Parlaklik}) korundu.");
                return;
            }

            if (yeniDeger >= 1 && yeniDeger <= 100)
            {
                Parlaklik = yeniDeger;
                Console.WriteLine($"'{Ad}' parlaklığı %{Parlaklik} olarak ayarlandı.");
            }
            else
            {
                Console.WriteLine($"Hata! Parlaklık 1 ile 100 arasında olmalıdır. Mevcut parlaklık (%{Parlaklik}) korundu.");
            }
        }

        public override void BilgileriGoster()
        {
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Lamba | Durum: {(AcikMi ? "Açık" : "Kapalı")} | Parlaklık: %{Parlaklik}");
        }
    }

    public class Klima : Cihaz, IAyarlanabilir
    {
        public int HedefSicaklik { get; private set; } = 24;

        public Klima(int kimlik, string ad) : base(kimlik, ad)
        {
        }

        public void AyarYap()
        {
            if (!AcikMi)
            {
                Console.WriteLine($"Hata! '{Ad}' kapalı olduğu için hedef sıcaklık ayarlanamaz. Önce cihazı açınız.");
                return;
            }

            Console.Write("Yeni hedef sıcaklık değerini giriniz (16-30 °C): ");
            if (!int.TryParse(Console.ReadLine(), out int yeniDeger))
            {
                Console.WriteLine($"Hata! Geçerli bir tam sayı giriniz. Mevcut hedef sıcaklık ({HedefSicaklik} °C) korundu.");
                return;
            }

            if (yeniDeger >= 16 && yeniDeger <= 30)
            {
                HedefSicaklik = yeniDeger;
                Console.WriteLine($"'{Ad}' hedef sıcaklığı {HedefSicaklik} °C olarak ayarlandı.");
            }
            else
            {
                Console.WriteLine($"Hata! Hedef sıcaklık 16 ile 30 °C arasında olmalıdır. Mevcut hedef sıcaklık ({HedefSicaklik} °C) korundu.");
            }
        }

        public override void BilgileriGoster()
        {
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Klima | Durum: {(AcikMi ? "Açık" : "Kapalı")} | Hedef Sıcaklık: {HedefSicaklik} °C");
        }
    }

    public class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
        {
        }

        public override void BilgileriGoster()
        {
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Güvenlik Sistemi | Durum: {(AcikMi ? "Açık" : "Kapalı")}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Cihaz> cihazlar = new List<Cihaz>
            {
                new Lamba(1, "Salon Lambası"),
                new Klima(2, "Salon Kliması"),
                new GuvenlikSistemi(3, "Giriş Kapısı Alarmı")
            };

            bool devam = true;

            while (devam)
            {
                Console.WriteLine("\n--- Akıllı Ev Cihaz Yönetimi ---");
                Console.WriteLine("1. Cihazları Listele");
                Console.WriteLine("2. Yeni Cihaz Ekle");
                Console.WriteLine("3. Cihaz Aç");
                Console.WriteLine("4. Cihaz Kapat");
                Console.WriteLine("5. Cihaz Ayarla");
                Console.WriteLine("6. Çıkış");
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
                        CihazAyarla(cihazlar);
                        break;

                    case "6":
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

            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata! Geçerli bir sayısal kimlik giriniz.");
                return;
            }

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
            Console.WriteLine("3. Güvenlik Sistemi");
            Console.Write("Seçiminiz: ");

            string turSecimi = Console.ReadLine();
            Console.WriteLine();

            Cihaz yeniCihaz;

            switch (turSecimi)
            {
                case "1":
                    yeniCihaz = new Lamba(kimlik, ad);
                    break;
                case "2":
                    yeniCihaz = new Klima(kimlik, ad);
                    break;
                case "3":
                    yeniCihaz = new GuvenlikSistemi(kimlik, ad);
                    break;
                default:
                    Console.WriteLine("Hata! Geçersiz cihaz türü seçtiniz.");
                    return;
            }

            cihazlar.Add(yeniCihaz);
            Console.WriteLine("Yeni cihaz başarıyla eklendi.");
        }

        static void CihazDurumDegistir(List<Cihaz> cihazlar, bool acilsinMi)
        {
            Console.Write("Cihaz Kimliği: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata! Geçerli bir sayısal kimlik giriniz.");
                return;
            }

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

        static void CihazAyarla(List<Cihaz> cihazlar)
        {
            Console.Write("Ayarlanacak Cihaz Kimliği: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata! Geçerli bir sayısal kimlik giriniz.");
                return;
            }

            Cihaz hedefCihaz = CihazBul(cihazlar, kimlik);

            if (hedefCihaz == null)
            {
                Console.WriteLine($"Hata! {kimlik} kimliğine sahip bir cihaz bulunamadı.");
                return;
            }

            if (hedefCihaz is IAyarlanabilir ayarlanabilirCihaz)
            {
                ayarlanabilirCihaz.AyarYap();
            }
            else
            {
                Console.WriteLine($"Hata! '{hedefCihaz.Ad}' ayarlanabilir bir cihaz değildir.");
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
