using System;
using System.Collections.Generic;

namespace AkilliEvYonetimi
{
    public interface IAyarlanabilir
    {
        string AyarYap();
    }

    public interface IBildirimServisi
    {
        void BildirimGonder(string mesaj);
    }

    public class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.WriteLine($"[BİLDİRİM] {mesaj}");
        }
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

        public Lamba(int kimlik, string ad) : base(kimlik, ad) { }

        public string AyarYap()
        {
            if (!AcikMi)
            {
                Console.WriteLine($"Hata! '{Ad}' kapalı olduğu için parlaklık ayarlanamaz. Önce cihazı açınız.");
                return null;
            }

            Console.Write("Yeni parlaklık değerini giriniz (1-100): ");
            if (!int.TryParse(Console.ReadLine(), out int yeniDeger))
            {
                Console.WriteLine($"Hata! Geçerli bir tam sayı giriniz. Mevcut parlaklık (%{Parlaklik}) korundu.");
                return null;
            }

            if (yeniDeger >= 1 && yeniDeger <= 100)
            {
                Parlaklik = yeniDeger;
                return $"%{Parlaklik} parlaklığa ayarlandı";
            }

            Console.WriteLine($"Hata! Parlaklık 1 ile 100 arasında olmalıdır. Mevcut parlaklık (%{Parlaklik}) korundu.");
            return null;
        }

        public override void BilgileriGoster()
        {
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Lamba | Durum: {(AcikMi ? "Açık" : "Kapalı")} | Parlaklık: %{Parlaklik}");
        }
    }

    public class Klima : Cihaz, IAyarlanabilir
    {
        public int HedefSicaklik { get; private set; } = 24;

        public Klima(int kimlik, string ad) : base(kimlik, ad) { }

        public string AyarYap()
        {
            if (!AcikMi)
            {
                Console.WriteLine($"Hata! '{Ad}' kapalı olduğu için hedef sıcaklık ayarlanamaz. Önce cihazı açınız.");
                return null;
            }

            Console.Write("Yeni hedef sıcaklık değerini giriniz (16-30 °C): ");
            if (!int.TryParse(Console.ReadLine(), out int yeniDeger))
            {
                Console.WriteLine($"Hata! Geçerli bir tam sayı giriniz. Mevcut hedef sıcaklık ({HedefSicaklik} °C) korundu.");
                return null;
            }

            if (yeniDeger >= 16 && yeniDeger <= 30)
            {
                HedefSicaklik = yeniDeger;
                return $"{HedefSicaklik} °C olarak ayarlandı";
            }

            Console.WriteLine($"Hata! Hedef sıcaklık 16 ile 30 °C arasında olmalıdır. Mevcut hedef sıcaklık ({HedefSicaklik} °C) korundu.");
            return null;
        }

        public override void BilgileriGoster()
        {
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Klima | Durum: {(AcikMi ? "Açık" : "Kapalı")} | Sıcaklık: {HedefSicaklik} °C");
        }
    }

    public class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad) { }

        public override void BilgileriGoster()
        {
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Güvenlik Sistemi | Durum: {(AcikMi ? "Açık" : "Kapalı")}");
        }
    }

    public class CihazYoneticisi
    {
        private readonly List<Cihaz> _cihazlar;
        private readonly IBildirimServisi _bildirimServisi;

        public CihazYoneticisi(IBildirimServisi bildirimServisi)
        {
            _bildirimServisi = bildirimServisi;
            _cihazlar = new List<Cihaz>
            {
                new Lamba(1, "Salon Lambası"),
                new Klima(2, "Salon Kliması"),
                new GuvenlikSistemi(3, "Giriş Kapısı Alarmı")
            };
        }

        public Cihaz CihazBul(int kimlik)
        {
            foreach (Cihaz cihaz in _cihazlar)
            {
                if (cihaz.Kimlik == kimlik)
                    return cihaz;
            }
            return null;
        }

        public void CihazlariListele()
        {
            if (_cihazlar.Count == 0)
            {
                Console.WriteLine("Sistemde kayıtlı cihaz bulunmamaktadır.");
                return;
            }

            Console.WriteLine("--- Kayıtlı Cihazlar ---");
            foreach (Cihaz cihaz in _cihazlar)
                cihaz.BilgileriGoster();
        }

        public void CihazEkle(Cihaz yeniCihaz)
        {
            if (CihazBul(yeniCihaz.Kimlik) != null)
            {
                Console.WriteLine($"Hata! {yeniCihaz.Kimlik} kimliğine sahip bir cihaz zaten sistemde bulunmaktadır.");
                return;
            }

            _cihazlar.Add(yeniCihaz);
            _bildirimServisi.BildirimGonder($"'{yeniCihaz.Ad}' sisteme eklendi.");
        }

        public void CihazAc(int kimlik)
        {
            Cihaz hedefCihaz = CihazBul(kimlik);
            if (hedefCihaz == null)
            {
                Console.WriteLine($"Hata! {kimlik} kimliğine sahip bir cihaz bulunamadı.");
                return;
            }

            hedefCihaz.Ac();
            _bildirimServisi.BildirimGonder($"'{hedefCihaz.Ad}' açıldı.");
        }

        public void CihazKapat(int kimlik)
        {
            Cihaz hedefCihaz = CihazBul(kimlik);
            if (hedefCihaz == null)
            {
                Console.WriteLine($"Hata! {kimlik} kimliğine sahip bir cihaz bulunamadı.");
                return;
            }

            hedefCihaz.Kapat();
            _bildirimServisi.BildirimGonder($"'{hedefCihaz.Ad}' kapatıldı.");
        }

        public void CihazAyarla(int kimlik)
        {
            Cihaz hedefCihaz = CihazBul(kimlik);
            if (hedefCihaz == null)
            {
                Console.WriteLine($"Hata! {kimlik} kimliğine sahip bir cihaz bulunamadı.");
                return;
            }

            if (hedefCihaz is IAyarlanabilir ayarlanabilirCihaz)
            {
                string ayarSonucu = ayarlanabilirCihaz.AyarYap();
                if (ayarSonucu != null)
                    _bildirimServisi.BildirimGonder($"'{hedefCihaz.Ad}' {ayarSonucu}.");
            }
            else
            {
                Console.WriteLine($"Hata! '{hedefCihaz.Ad}' ayarlanabilir bir cihaz değildir.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);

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
                        yonetici.CihazlariListele();
                        break;

                    case "2":
                        YeniCihazEkleMenusu(yonetici);
                        break;

                    case "3":
                        if (KimlikAl("Cihaz Kimliği: ", out int acilacakId))
                            yonetici.CihazAc(acilacakId);
                        break;

                    case "4":
                        if (KimlikAl("Cihaz Kimliği: ", out int kapatilacakId))
                            yonetici.CihazKapat(kapatilacakId);
                        break;

                    case "5":
                        if (KimlikAl("Ayarlanacak Cihaz Kimliği: ", out int ayarlanacakId))
                            yonetici.CihazAyarla(ayarlanacakId);  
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

        static bool KimlikAl(string mesaj, out int kimlik)
        {
            Console.Write(mesaj);
            if (!int.TryParse(Console.ReadLine(), out kimlik))
            {
                Console.WriteLine("Hata! Geçerli bir sayısal kimlik giriniz.");
                return false;
            }
            return true;
        }

        static void YeniCihazEkleMenusu(CihazYoneticisi yonetici)
        {
            if (!KimlikAl("Cihaz Kimliği: ", out int kimlik))
                return;

            if (yonetici.CihazBul(kimlik) != null)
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

            Console.WriteLine("Cihaz Türü Seçiniz:\n1. Lamba\n2. Klima\n3. Güvenlik Sistemi");
            Console.Write("Seçiminiz: ");
            string turSecimi = Console.ReadLine();
            Console.WriteLine();

            Cihaz yeniCihaz;
            switch (turSecimi)
            {
                case "1": yeniCihaz = new Lamba(kimlik, ad); break;
                case "2": yeniCihaz = new Klima(kimlik, ad); break;
                case "3": yeniCihaz = new GuvenlikSistemi(kimlik, ad); break;
                default:
                    Console.WriteLine("Hata! Geçersiz cihaz türü seçtiniz.");
                    return;
            }

            yonetici.CihazEkle(yeniCihaz);
        }
    }
}
