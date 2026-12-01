using System;
using System.Collections.Generic;

namespace AkilliEvYonetimi
{
    public interface IAyarlanabilir
    {
        string AyarAciklamasi { get; }
        void AyarYap(int yeniDeger);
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

        protected string DurumMetniGetir()
        {
            if (AcikMi)
            {
                return "Açık";
            }
            else
            {
                return "Kapalı";
            }
        }

        public abstract void BilgileriGoster();
    }

    public class Lamba : Cihaz, IAyarlanabilir
    {
        private int _parlaklik = 50;
        public int Parlaklik
        {
            get { return _parlaklik; }
            set
            {
                if (value >= 1 && value <= 100)
                {
                    _parlaklik = value;
                }
            }
        }

        public string AyarAciklamasi
        {
            get
            {
                return "Parlaklık (1-100)";
            }
        }

        public Lamba(int kimlik, string ad) : base(kimlik, ad)
        {
        }

        public void AyarYap(int yeniDeger)
        {
            if (yeniDeger >= 1 && yeniDeger <= 100)
            {
                Parlaklik = yeniDeger;
                Console.WriteLine($"'{Ad}' parlaklığı %{Parlaklik} olarak ayarlandı.");
            }
            else
            {
                Console.WriteLine("Hata! Parlaklık 1 ile 100 arasında olmalıdır.");
            }
        }

        public override void BilgileriGoster()
        {
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Lamba | Durum: {DurumMetniGetir()} | Parlaklık: %{Parlaklik}");
        }
    }

    public class Klima : Cihaz, IAyarlanabilir
    {
        private int _hedefSicaklik = 24;
        public int HedefSicaklik
        {
            get { return _hedefSicaklik; }
            set
            {
                if (value >= 16 && value <= 30)
                {
                    _hedefSicaklik = value;
                }
            }
        }

        public string AyarAciklamasi
        {
            get
            {
                return "Hedef Sıcaklık (16-30 °C)";
            }
        }

        public Klima(int kimlik, string ad) : base(kimlik, ad)
        {
        }

        public void AyarYap(int yeniDeger)
        {
            if (yeniDeger >= 16 && yeniDeger <= 30)
            {
                HedefSicaklik = yeniDeger;
                Console.WriteLine($"'{Ad}' hedef sıcaklığı {HedefSicaklik} °C olarak ayarlandı.");
            }
            else
            {
                Console.WriteLine("Hata! Hedef sıcaklık 16 ile 30 °C arasında olmalıdır.");
            }
        }

        public override void BilgileriGoster()
        {
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Klima | Durum: {DurumMetniGetir()} | Hedef Sıcaklık: {HedefSicaklik} °C");
        }
    }

    public class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
        {
        }

        public override void BilgileriGoster()
        {
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Güvenlik Sistemi | Durum: {DurumMetniGetir()}");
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
                Console.Write($"Yeni {ayarlanabilirCihaz.AyarAciklamasi} değerini giriniz: ");
                if (!int.TryParse(Console.ReadLine(), out int yeniDeger))
                {
                    Console.WriteLine("Hata! Geçerli bir tam sayı değeri giriniz.");
                    return;
                }

                ayarlanabilirCihaz.AyarYap(yeniDeger);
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
