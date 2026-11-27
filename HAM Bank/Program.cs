using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Ana_Proje
{
    internal class Program
    {
        static void BaslikYaz()
        {
            Console.WriteLine();
            Console.WriteLine("==================================================");
            Console.WriteLine("                    HAM BANK");
            Console.WriteLine("                  Hoş Geldiniz");
            Console.WriteLine("==================================================");
            Console.WriteLine();
        }

        static void Bekle()
        {
            Console.WriteLine();
            Console.WriteLine("Devam etmek için bir tuşa basınız..");
            Console.ReadKey();
        }

        static void Main(string[] args)
        {
            List<BankKullanıcıları> Musteriler =
                new List<BankKullanıcıları>();

            int AnaMenü = 0;

            while (AnaMenü != 3)
            {
                Console.Clear();
                BaslikYaz();

                Console.WriteLine("1- Giriş Yap");
                Console.WriteLine("2- Hesap Oluştur");
                Console.WriteLine("3- Çıkış");

                Console.Write("\nSeçiminiz: ");

                if (!int.TryParse(Console.ReadLine(), out AnaMenü))
                {
                    Console.WriteLine("Lütfen geçerli bir sayı giriniz");
                    Thread.Sleep(1500);
                    continue;
                }

                switch (AnaMenü)
                {

                    // Giriş Yapım Bölümü (Hamza Altuntaş (HAM Bank CEO'su))

                    case 1:

                        int yanlisDeneme = 0;
                        bool girisBasarili = false;

                        string kullaniciAdi_G = "";
                        int girisKodu_G = 0;

                        BankKullanıcıları girisYapanMusteri = null;

                        while (!girisBasarili)
                        {
                            // Hesap Girişi Güvenliğinin Sağlandığı Bölüm (Hamza Altuntaş (HAM Bank CEO'su))

                            if (yanlisDeneme >= 3)
                            {
                                Console.Clear();
                                BaslikYaz();

                                Console.WriteLine("!!! Şüpheli giriş tespit edildi  !!!");
                                Console.WriteLine("! Sistem 1 Saat boyunca kilitlendi !");

                                DateTime kilitBitis =
                                    DateTime.Now.AddMinutes(60);

                                while (DateTime.Now < kilitBitis)
                                {
                                    TimeSpan kalanSure =
                                        kilitBitis - DateTime.Now;

                                    Console.Write(
                                        $"\rKalan süre: {(int)kalanSure.TotalMinutes:D2}:{kalanSure.Seconds:D2}");

                                    Thread.Sleep(1000);
                                }

                                Console.Clear();
                                BaslikYaz();

                                Console.WriteLine("Kilit kaldırıldı");
                                Console.WriteLine("Tekrar giriş yapabilirsiniz");

                                yanlisDeneme = 0;

                                Thread.Sleep(2000);

                                continue;
                            }

                            Console.Clear();
                            BaslikYaz();

                            Console.Write("Kullanıcı Adı: ");
                            kullaniciAdi_G = Console.ReadLine() ?? "";

                            Console.Write("Giriş Kodunuz: ");

                            if (!int.TryParse(
                                Console.ReadLine(),
                                out girisKodu_G))
                            {
                                yanlisDeneme++;

                                Console.WriteLine("Giriş kodu geçersiz");
                                Console.WriteLine(
                                    $"Kalan deneme hakkınız: {3 - yanlisDeneme}");

                                Thread.Sleep(2000);
                                continue;
                            }

                            // Müşteriyi LİST yapısından Arayıp Bulma İŞlemini Gerçekleştiği Nokta (Hamza Altuntaş (HAM Bank CEO'su))

                            girisYapanMusteri = Musteriler.FirstOrDefault(m =>
                                m.KullanıcıAdı == kullaniciAdi_G &&
                                m.GirişKodu == girisKodu_G);

                            if (girisYapanMusteri != null)
                            {
                                girisBasarili = true;
                            }
                            else
                            {
                                yanlisDeneme++;

                                Console.WriteLine(
                                    "Kullanıcı adı veya giriş kodu hatalı");

                                Console.WriteLine(
                                    $"Kalan deneme hakkınız: {3 - yanlisDeneme}");

                                Thread.Sleep(1500);
                            }
                        }

                        // Başarılı giriş sonrası hesap menüsüne yönlendirme (Hamza Altuntaş (HAM Bank CEO'su))

                        if (girisBasarili)
                        {
                            Console.Clear();
                            BaslikYaz();

                            Console.WriteLine("Giriş başarılı");
                            Console.WriteLine(
                                $"Hoş geldiniz {girisYapanMusteri.Ad} {girisYapanMusteri.Soyad}");

                            Console.WriteLine(
                                "Hesap ekranına yönlendiriliyorsunuz..");

                            Thread.Sleep(2000);

                            int HesapMenüsü = 0;

                            // Hesap Menüsü Ana Kısımı (Hamza Altuntaş (HAM Bank CEO'su))

                            while (HesapMenüsü != 2)
                            {
                                Console.Clear();
                                BaslikYaz();

                                Console.WriteLine(
                                    $"Merhaba {girisYapanMusteri.Ad}");

                                Console.WriteLine();
                                Console.WriteLine("1- Hesabım");
                                Console.WriteLine("2- Çıkış Yap");

                                Console.Write("\nSeçiminiz: ");

                                if (!int.TryParse(
                                    Console.ReadLine(),
                                    out HesapMenüsü))
                                {
                                    HesapMenüsü = 0;

                                    Console.WriteLine("Geçersiz seçim");
                                    Thread.Sleep(1500);
                                    continue;
                                }

                                switch (HesapMenüsü)
                                {

                                    // Hesabım Sayfası (Hamza Altuntaş (HAM Bank CEO'su))

                                    case 1:

                                        Console.Clear();
                                        BaslikYaz();

                                        Console.WriteLine("Hesabım");
                                        Console.WriteLine("------------------------------");

                                        Console.WriteLine(
                                            "1- Hesap Bilgilerimi Talep Et");

                                        Console.WriteLine(
                                            "2- Kredi Paketleri");

                                        Console.WriteLine(
                                            "3- Kredi Durumumu Görüntüle");

                                        Console.WriteLine(
                                            "4- Geri Dön");

                                        Console.Write("\nSeçiminiz: ");

                                        if (!int.TryParse(
                                            Console.ReadLine(),
                                            out int BilgiMenüsü))
                                        {
                                            Console.WriteLine(
                                                "Geçersiz seçim");

                                            Thread.Sleep(1500);
                                            break;
                                        }

                                        switch (BilgiMenüsü)
                                        {

                                            // Kişisel Hesap Verilerinin Bulunduğu Bölüm (Hamza Altuntaş (HAM Bank CEO'su))

                                            case 1:

                                                Console.Clear();
                                                BaslikYaz();

                                                Console.WriteLine(
                                                    "Hesap Bilgilerim");

                                                Console.WriteLine(
                                                    "------------------------------");

                                                Console.WriteLine(
                                                    $"Ad: {girisYapanMusteri.Ad}");

                                                Console.WriteLine(
                                                    $"Soyad: {girisYapanMusteri.Soyad}");

                                                Console.WriteLine(
                                                    $"Yaş: {girisYapanMusteri.Yas}");

                                                Console.WriteLine(
                                                    $"Doğum Tarihi: {girisYapanMusteri.DogumTarihi.ToShortDateString()}");

                                                Console.WriteLine(
                                                    $"TC Kimlik No: {girisYapanMusteri.Tc}");

                                                Console.WriteLine(
                                                    $"Telefon: {girisYapanMusteri.Telefon}");

                                                Console.WriteLine(
                                                    $"Adres: {girisYapanMusteri.Adres}");

                                                Console.WriteLine(
                                                    $"Aylık Gelir: {girisYapanMusteri.AylikGelir:N2} TL");

                                                Bekle();

                                                break;

                                            // Kredi Paketlerinin Bulunduğu Bölüm (Hamza Altuntaş (HAM Bank CEO'su))

                                            case 2:

                                                Console.Clear();
                                                BaslikYaz();

                                                Console.WriteLine(
                                                    "HAM Bank Kredi Paketleri");

                                                Console.WriteLine(
                                                    "--------------------------------");

                                                Console.WriteLine(
                                                    "1- Başlangıç Kredisi");

                                                Console.WriteLine(
                                                    "Tutar: 10.000 TL");

                                                Console.WriteLine(
                                                    "Minimum Gelir: 15.000 TL");

                                                Console.WriteLine(
                                                    "Vade: 12 Ay");

                                                Console.WriteLine();

                                                Console.WriteLine(
                                                    "2- Standart Kredisi");

                                                Console.WriteLine(
                                                    "Tutar: 25.000 TL");

                                                Console.WriteLine(
                                                    "Minimum Gelir: 30.000 TL");

                                                Console.WriteLine(
                                                    "Vade: 18 Ay");

                                                Console.WriteLine();

                                                Console.WriteLine(
                                                    "3- Gelişmiş Kredisi");

                                                Console.WriteLine(
                                                    "Tutar: 50.000 TL");

                                                Console.WriteLine(
                                                    "Minimum Gelir: 60.000 TL");

                                                Console.WriteLine(
                                                    "Vade: 24 Ay");

                                                Console.WriteLine();

                                                Console.WriteLine(
                                                    "4- Geri Dön");

                                                Console.Write(
                                                    "\nKredi paketi seçiniz: ");

                                                if (!int.TryParse(
                                                    Console.ReadLine(),
                                                    out int krediSecim))
                                                {
                                                    Console.WriteLine(
                                                        "Geçersiz seçim");

                                                    Thread.Sleep(1500);
                                                    break;
                                                }

                                                if (krediSecim == 4)
                                                {
                                                    break;
                                                }

                                                decimal krediTutari = 0;
                                                decimal minimumGelir = 0;

                                                int krediVadesi = 0;

                                                string paketAdi = "";

                                                // kRedi paketlerinin seçildiği ve gerekli bilgilerin atandığı switch-case yapısı (Hamza Altuntaş (HAM Bank CEO'su))

                                                switch (krediSecim)
                                                {
                                                    case 1:

                                                        krediTutari = 10000;
                                                        minimumGelir = 15000;
                                                        krediVadesi = 12;

                                                        paketAdi =
                                                            "Başlangıç Kredisi";

                                                        break;

                                                    case 2:

                                                        krediTutari = 25000;
                                                        minimumGelir = 30000;
                                                        krediVadesi = 18;

                                                        paketAdi =
                                                            "Standart Kredisi";

                                                        break;

                                                    case 3:

                                                        krediTutari = 50000;
                                                        minimumGelir = 60000;
                                                        krediVadesi = 24;

                                                        paketAdi =
                                                            "Gelişmiş Kredisi";

                                                        break;

                                                    default:

                                                        Console.WriteLine(
                                                            "Böyle bir paket bulunamadı");

                                                        Thread.Sleep(1500);
                                                        break;
                                                }

                                                if (krediSecim < 1 ||
                                                    krediSecim > 3)
                                                {
                                                    break;
                                                }

                                                // Kredi başvurusunun değerlendirildiği ve onaylandığı veya reddedildiği bölüm (Hamza Altuntaş (HAM Bank CEO'su))

                                                Console.Clear();
                                                BaslikYaz();

                                                Console.WriteLine(
                                                    "Özel Kredi Değerlendirme Sistemi (HAM Bank CEO'su Trafından Oluşturulmuştur)");

                                                Console.WriteLine(
                                                    "--------------------------------");

                                                Console.WriteLine(
                                                    $"Müşteri: {girisYapanMusteri.Ad} {girisYapanMusteri.Soyad}");

                                                Console.WriteLine(
                                                    $"Paket: {paketAdi}");

                                                Console.WriteLine(
                                                    $"Kredi Tutarı: {krediTutari:N2} TL");

                                                Console.WriteLine(
                                                    "\nBaşvuru kontrol ediliyor..");

                                                Thread.Sleep(2000);

                                                // Yaş Kontrolü Bölmü (Hamza Altuntaş (HAM Bank CEO'su))    

                                                if (girisYapanMusteri.Yas < 18)
                                                {
                                                    Console.WriteLine(
                                                        "\nYapılan Başvuru Reddedildi");

                                                    Console.WriteLine(
                                                        "Sistem Mesajı: Yaş şartı karşılanmıyor");
                                                }

                                                // Önceden Kullanılınan KrediKontrolü Bölümü (Hamza Altuntaş (HAM Bank CEO'su))

                                                else if (
                                                    girisYapanMusteri.KrediKullanildi)
                                                {
                                                    Console.WriteLine(
                                                        "\nYapılan Başvuru Reddedildi");

                                                    Console.WriteLine(
                                                        "Sistem Mesajı: Daha önce kredi kullanmışsınız");
                                                }

                                                // Kredinin Aylık Geliri Karşılauyıp Karşılamadığını Kontrol Eden Bölüm (Hamza Altuntaş (HAM Bank CEO'su))

                                                else if (
                                                    girisYapanMusteri.AylikGelir <
                                                    minimumGelir)
                                                {
                                                    Console.WriteLine(
                                                        "\nYapılan Başvuru Reddedildi");

                                                    Console.WriteLine(
                                                        "Sistem Mesajı: Aylık geliriniz yeterli değil");

                                                    Console.WriteLine(
                                                        $"Gerekli gelir: {minimumGelir:N2} TL");

                                                    Console.WriteLine(
                                                        $"Mevcut gelir: {girisYapanMusteri.AylikGelir:N2} TL");
                                                }

                                                // İşlemin Onaylayıp Kontrol Eden Bölüm (Hamza Altuntaş (HAM Bank CEO'su))

                                                else
                                                {
                                                    Console.WriteLine(
                                                        "\nBaşvuru şartları karşılandı");

                                                    Console.Write(
                                                        "Kredi talebinizi onaylıyor musunuz? (E/H): ");

                                                    string onay =
                                                        (Console.ReadLine() ?? "")
                                                        .Trim()
                                                        .ToUpper();

                                                    if (onay == "E")
                                                    {
                                                        girisYapanMusteri.KrediKullanildi = true;

                                                        girisYapanMusteri.KrediPaketi =
                                                            paketAdi;

                                                        girisYapanMusteri.KrediTutari =
                                                            krediTutari;

                                                        girisYapanMusteri.KrediVadesi =
                                                            krediVadesi;

                                                        Console.WriteLine(
                                                            "\nTalebini Onaylandı");

                                                        Console.WriteLine(
                                                            $"Paket: {paketAdi}");

                                                        Console.WriteLine(
                                                            $"Tutar: {krediTutari:N2} TL");

                                                        Console.WriteLine(
                                                            $"Vade: {krediVadesi} Ay");

                                                        Console.WriteLine(
                                                            $"Faizsiz örnek aylık taksit: {krediTutari / krediVadesi:N2} TL");
                                                    }
                                                    else
                                                    {
                                                        Console.WriteLine(
                                                            "\nKredi talebiniz iptal edildi");
                                                    }
                                                }

                                                Bekle();

                                                break;

                                            // Kredi durumunun görüntülendiği bölüm (Hamza Altuntaş (HAM Bank CEO'su))

                                            case 3:

                                                Console.Clear();
                                                BaslikYaz();

                                                Console.WriteLine(
                                                    "Alınan Kredi Paketleri");

                                                Console.WriteLine(
                                                    "--------------------------------");

                                                if (girisYapanMusteri.KrediKullanildi)
                                                {
                                                    Console.WriteLine(
                                                        "Kredi kaydınız bulunmaktadır");

                                                    Console.WriteLine(
                                                        $"Paket: {girisYapanMusteri.KrediPaketi}");

                                                    Console.WriteLine(
                                                        $"Kredi Tutarı: {girisYapanMusteri.KrediTutari:N2} TL");

                                                    Console.WriteLine(
                                                        $"Vade: {girisYapanMusteri.KrediVadesi} Ay");

                                                    Console.WriteLine(
                                                        $"Faizsiz örnek aylık taksit: {girisYapanMusteri.KrediTutari / girisYapanMusteri.KrediVadesi:N2} TL");
                                                }
                                                else
                                                {
                                                    Console.WriteLine(
                                                        "Henüz bir kredi kullanmadınız");
                                                }

                                                Bekle();

                                                break;

                                            // Geşi dön seçeneği ile Hesabım alt menüsünden çıkış yapılıp hesap ana menüsüne dönülür (Hamza Altuntaş (HAM Bank CEO'su))

                                            case 4:

                                                break;

                                            default:

                                                Console.WriteLine(
                                                    "Geçersiz seçim");

                                                Thread.Sleep(1500);

                                                break;
                                        }

                                        // Bu break Hesabım alt menüsünden
                                        // çıkar ve hesap ana menüsüne döner.

                                        break;

                                    // Oturum kapatma seçeneği ile kullanıcı çıkış yapar ve ana menüye döner (Hamza Altuntaş (HAM Bank CEO'su))

                                    case 2:

                                        Console.Clear();
                                        BaslikYaz();

                                        Console.WriteLine(
                                            "Oturumunuz kapatılıyor..");

                                        Thread.Sleep(2000);

                                        break;

                                    default:

                                        Console.WriteLine(
                                            "Geçersiz seçim");

                                        Thread.Sleep(1500);

                                        break;
                                }
                            }
                        }

                        break;

                    //Hesap Oluşturma Bölümü (Hamza Altuntaş (HAM Bank CEO'su))

                    case 2:

                        Console.Clear();
                        BaslikYaz();

                        Console.WriteLine("Hesap Oluşturma");
                        Console.WriteLine("------------------------------");

                        Console.Write("Adınızı giriniz: ");
                        string ad = Console.ReadLine() ?? "";

                        Console.Write("Soyadınızı giriniz: ");
                        string soyad = Console.ReadLine() ?? "";

                        int yas;

                        Console.Write("Yaşınızı giriniz: ");

                        while (!int.TryParse(
                            Console.ReadLine(),
                            out yas) || yas <= 0)
                        {
                            Console.Write(
                                "Geçerli bir yaş giriniz: ");
                        }

                        DateTime dogumTarihi;

                        Console.Write("Doğum Tarihinizi giriniz (GG.AA.YYYY): ");

                        while (!DateTime.TryParse(
                            Console.ReadLine(),
                            out dogumTarihi) ||
                            dogumTarihi > DateTime.Today)
                        {
                            Console.Write(
                                "Geçerli bir tarih giriniz: ");
                        }

                        Console.Write("TC Kimlik Numaranızı giriniz: ");
                        string tc = Console.ReadLine() ?? "";

                        Console.Write("Telefon Numaranızı giriniz: ");
                        string telefon = Console.ReadLine() ?? "";

                        Console.Write("Adresinizi giriniz: ");
                        string adres = Console.ReadLine() ?? "";

                        decimal aylikGelir;

                        Console.Write("Aylık Gelirinizi giriniz: ");

                        while (!decimal.TryParse(
                            Console.ReadLine(),
                            out aylikGelir) || aylikGelir < 0)
                        {
                            Console.Write(
                                "Geçerli bir gelir giriniz: ");
                        }

                        Console.WriteLine();

                        string kullaniciAdi_H;

                        while (true)
                        {
                            Console.Write("Kullanıcı Adınızı giriniz: ");

                            kullaniciAdi_H =
                                Console.ReadLine() ?? "";

                            if (string.IsNullOrWhiteSpace(kullaniciAdi_H))
                            {
                                Console.WriteLine(
                                    "Kullanıcı adı boş bırakılamaz");

                                continue;
                            }

                            if (Musteriler.Any(m =>
                                m.KullanıcıAdı == kullaniciAdi_H))
                            {
                                Console.WriteLine(
                                    "Bu kullanıcı adı zaten kullanılıyor");

                                continue;
                            }

                            break;
                        }

                        int girisKodu_H;

                        Console.Write("Giriş Kodunuzu giriniz: ");

                        while (!int.TryParse(
                            Console.ReadLine(),
                            out girisKodu_H))
                        {
                            Console.Write(
                                "Geçerli bir giriş kodu giriniz: ");
                        }

                        Console.Clear();
                        BaslikYaz();

                        Console.WriteLine(
                            "Hesap bilgileriniz kontrol ediliyor..");

                        Thread.Sleep(2000);

                        // Müsteri Oluşturma ve Listeye Ekleme Bölümü (Hamza Altuntaş (HAM Bank CEO'su))

                        Musteriler.Add(new BankKullanıcıları()
                        {
                            Ad = ad,
                            Soyad = soyad,
                            Yas = yas,
                            DogumTarihi = dogumTarihi,
                            Tc = tc,
                            Telefon = telefon,
                            Adres = adres,

                            KullanıcıAdı = kullaniciAdi_H,
                            GirişKodu = girisKodu_H,

                            AylikGelir = aylikGelir,

                            KrediKullanildi = false,
                            KrediPaketi = "",
                            KrediTutari = 0,
                            KrediVadesi = 0
                        });

                        Console.Clear();
                        BaslikYaz();

                        Console.WriteLine(
                            "Hesabınız başarıyla oluşturuldu");

                        Console.WriteLine(
                            "Giriş sayfasına yönlendiriliyorsunuz..");

                        Thread.Sleep(2500);

                        break;

                    // Ham Bank sisteminden çıkış yapıldığı bölüm (Hamza Altuntaş (HAM Bank CEO'su))

                    case 3:

                        Console.Clear();
                        BaslikYaz();

                        Console.WriteLine(
                            "HAM Bank sisteminden çıkış yapılıyor..");

                        Thread.Sleep(2000);

                        break;

                    default:

                        Console.WriteLine("Geçersiz seçim");

                        Thread.Sleep(1500);

                        break;
                }
            }
        }
    }

}

// 15 Yaşıma Kadar Yazdığım Bu Banka Uygulaması İlk Profesyonel Uygulamamdır.
// Daha İyisini Yapabilmek İçin Çalışmalarımı Sürdürüyorum. 
// Bu Uygulama C# Programlama Dili ile Kodlanmıştır.
// Bunu Yaparken Bana Yardımcı Olan;
// Erken Türk (Hocam)
// Yapay Zeka 
// Teşekkürlerimi Sunarım. (Hamza Altuntaş (HAM Bank CEO'su))

// Bu Program Daha İyi Versiyonlar İçin Güncellenmeye Devam Edeceğim.
// Başka Kodlanacak Uygulamalarımda GitHub Hesabım Üzerinden Takip Edebilirsiniz.
// Bu Programın Ve Benzerleri Daha İyi Versiyonları İçin Beni Takip Ediniz.

//Proje süresi Yaklaşık 2 Ay Sürdü.


//Geliştiren: Hamza Altuntaş
//Proje Adı: HAM Bank