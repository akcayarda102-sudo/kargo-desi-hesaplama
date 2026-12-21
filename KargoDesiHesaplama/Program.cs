namespace KargoDesiHesaplama
{
    internal class Program
    {
        // ---- SINIF DÜZEYİ (GLOBAL) DEĞİŞKENLER ----
        // "static" oldukları için tüm metotlar bunlara erişebilir.
        // Bu, ödevdeki "değişken kapsamı" şartının global örneği.
        const int MAKS_KAYIT = 100;                       // sabit: değiştirilemez
        static string[] takipNo     = new string[MAKS_KAYIT];
        static string[] gonderici   = new string[MAKS_KAYIT];
        static string[] alici       = new string[MAKS_KAYIT];
        static double[] desi        = new double[MAKS_KAYIT];
        static string[] paketSinifi = new string[MAKS_KAYIT];
        static double[] ucret       = new double[MAKS_KAYIT];
        static int kayitSayisi = 0;                       // kaç gönderi kaydedildi

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; // Türkçe karakterler için

            // YEREL değişken: sadece Main içinde geçerli (kapsamın yerel örneği)
            bool devam = true;

            // Menü döngüsü: kullanıcı 5'i seçene kadar tekrar eder
            while (devam)
            {
                Console.WriteLine();
                Console.WriteLine("===== KARGO DESİ VE ÜCRET HESAPLAMA =====");
                Console.WriteLine("1. Yeni gönderi ekle");
                Console.WriteLine("2. Gönderileri listele");
                Console.WriteLine("3. Gönderi ara");
                Console.WriteLine("4. Ücrete göre sırala");
                Console.WriteLine("5. Çıkış");
                Console.Write("Seçiminiz: ");
                string secim = Console.ReadLine();

                // Karar yapısı: switch-case
                switch (secim)
                {
                    case "1":
                        Console.WriteLine("(Gönderi ekleme yakında eklenecek)");
                        break;
                    case "2":
                        Console.WriteLine("(Listeleme yakında eklenecek)");
                        break;
                    case "3":
                        Console.WriteLine("(Arama yakında eklenecek)");
                        break;
                    case "4":
                        Console.WriteLine("(Sıralama yakında eklenecek)");
                        break;
                    case "5":
                        devam = false;               // döngüyü bitirir
                        Console.WriteLine("Programdan çıkılıyor...");
                        break;
                    default:
                        Console.WriteLine("Hatalı seçim! 1-5 arasında bir sayı girin.");
                        break;
                }
            }
        }

        // ---- GEÇERLİ VERİ KONTROLÜ (TryParse + döngü) ----
        // Kullanıcı sayı olmayan bir şey, 0 ya da negatif sayı girerse
        // hata mesajı verip tekrar sorar. Doğru değer gelince onu döndürür.
        static double PozitifSayiAl(string mesaj)
        {
            double sayi;
            while (true)
            {
                Console.Write(mesaj);
                string giris = Console.ReadLine();

                // TryParse: metni sayıya çevirmeyi DENER, başarılıysa true döner
                if (double.TryParse(giris, out sayi) && sayi > 0)
                {
                    return sayi;   // geçerli değer → metottan çık
                }
                Console.WriteLine("Hatalı giriş! Lütfen 0'dan büyük bir sayı girin.");
            }
        }
                // ---- DESİ HESAPLAMA (değer döndüren metot + aritmetik operatörler) ----
        // Formül: (En x Boy x Yükseklik) / 3000
        static double DesiHesapla(double en, double boy, double yukseklik)
        {
            return (en * boy * yukseklik) / 3000;
        }

        // ---- PAKET SINIFI (if - else if - else) ----
        static string PaketSinifiBul(double desiDegeri)
        {
            if (desiDegeri <= 5)
                return "Küçük";
            else if (desiDegeri <= 20)
                return "Orta";
            else
                return "Büyük";
        }

        // ---- TABAN ÜCRET (switch-case) ----
        static double TabanUcret(string sinif)
        {        // ---- AKTARMA EK ÜCRETİ (ÖZ YİNELEMELİ / RECURSIVE METOT) ----
        // Kargo her aktarma bölgesinden geçtiğinde ek ücret artarak eklenir:
        // 1. bölge 10 TL, 2. bölge 20 TL, 3. bölge 30 TL ...
        // Örnek: 3 bölge -> 30 + 20 + 10 = 60 TL
        static double AktarmaUcreti(int bolgeSayisi)
        {
            // Durma koşulu (base case): bölge kalmadıysa ek ücret yok
            if (bolgeSayisi <= 0)
                return 0;

            // Metot KENDİNİ bir eksik bölgeyle tekrar çağırıyor
            return bolgeSayisi * 10 + AktarmaUcreti(bolgeSayisi - 1);
        }
            switch (sinif)
            {
                case "Küçük": return 50;
                case "Orta":  return 100;
                case "Büyük": return 200;
                default:      return 0;
            }
        }
    }
}