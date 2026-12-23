namespace KargoDesiHesaplama
{
    internal class Program
    {
        // ---- SINIF DÜZEYİ (GLOBAL) DEĞİŞKENLER ----
        // "static" oldukları için tüm metotlar bunlara erişebilir.
        // Bu, ödevdeki "değişken kapsamı" şartının global örneği.
        const int MAKS_KAYIT = 100;                       // sabit: değiştirilemez
        static string[] takipNo = new string[MAKS_KAYIT];
        static string[] gonderici = new string[MAKS_KAYIT];
        static string[] alici = new string[MAKS_KAYIT];
        static double[] desi = new double[MAKS_KAYIT];
        static string[] paketSinifi = new string[MAKS_KAYIT];
        static double[] ucret = new double[MAKS_KAYIT];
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
                Console.WriteLine("6. Toplam kazancı göster");
                Console.WriteLine("7. En pahalı gönderiyi göster");
                Console.Write("Seçiminiz: ");
                string secim = Console.ReadLine();

                // Karar yapısı: switch-case
                switch (secim)
                {
                    case "1":
                        GonderiEkle();
                        break;
                    case "2":
                        Listele();
                        break;
                    case "3":
                        Ara();
                        break;
                    case "4":
                        Sirala();
                        break;
                    case "5":
                        devam = false;               // döngüyü bitirir
                        Console.WriteLine("Programdan çıkılıyor...");
                        break;
                    case "6":
                        ToplamKazanc();
                        break;
                    case "7":
                        EnPahali();

                        break;
                    default:
                        Console.WriteLine("Hatalı seçim! 1-7 arasında bir sayı girin.");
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
        {
            switch (sinif)
            {
                case "Küçük": return 50;
                case "Orta": return 100;
                case "Büyük": return 200;
                default: return 0;
            }
        }
        // ---- AKTARMA EK ÜCRETİ (ÖZ YİNELEMELİ / RECURSIVE METOT) ----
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

        // ---- YENİ GÖNDERİ EKLEME ----
        static void GonderiEkle()
        {
            // Dizi dolduysa yeni kayıt alma
            if (kayitSayisi >= MAKS_KAYIT)
            {
                Console.WriteLine("Kayıt kapasitesi doldu!");
                return;
            }

            Console.Write("Gönderici adı: ");
            string gondericiAdi = Console.ReadLine() ?? "";
            Console.Write("Alıcı adı: ");
            string aliciAdi = Console.ReadLine() ?? "";

            // Ölçüler: 0 veya negatif girilirse PozitifSayiAl tekrar sorar
            double en = PozitifSayiAl("En (cm): ");
            double boy = PozitifSayiAl("Boy (cm): ");
            double yukseklik = PozitifSayiAl("Yükseklik (cm): ");

            // Aktarma bölgesi 0 olabilir, bu yüzden ayrı bir TryParse döngüsü
            int bolge;
            Console.Write("Aktarma bölgesi sayısı (0 veya üzeri): ");
            while (!int.TryParse(Console.ReadLine(), out bolge) || bolge < 0)
            {
                Console.Write("Hatalı giriş! 0 veya daha büyük bir tam sayı girin: ");
            }

            // Arkadaşımın yazdığı metotlar burada kullanılıyor
            double hesaplananDesi = DesiHesapla(en, boy, yukseklik);
            string sinif = PaketSinifiBul(hesaplananDesi);
            double taban = TabanUcret(sinif);
            double ekUcret = AktarmaUcreti(bolge);   // recursive
            double toplam = taban + ekUcret;

            // Otomatik takip numarası: KRG1001, KRG1002 ...
            string yeniTakipNo = "KRG" + (1001 + kayitSayisi);

            // Bilgileri dizilerin sıradaki boş yerine kaydet
            takipNo[kayitSayisi] = yeniTakipNo;
            gonderici[kayitSayisi] = gondericiAdi;
            alici[kayitSayisi] = aliciAdi;
            desi[kayitSayisi] = hesaplananDesi;
            paketSinifi[kayitSayisi] = sinif;
            ucret[kayitSayisi] = toplam;
            kayitSayisi++;   // bir sonraki kayıt için sayacı artır

            Console.WriteLine();
            Console.WriteLine("--- GÖNDERİ KAYDEDİLDİ ---");
            Console.WriteLine($"Takip No     : {yeniTakipNo}");
            Console.WriteLine($"Desi         : {hesaplananDesi:F2}");
            Console.WriteLine($"Paket Sınıfı : {sinif}");
            Console.WriteLine($"Taban Ücret  : {taban:F2} TL");
            Console.WriteLine($"Aktarma Ücr. : {ekUcret:F2} TL ({bolge} bölge)");
            Console.WriteLine($"TOPLAM       : {toplam:F2} TL");
        }

        // ---- TÜM GÖNDERİLERİ LİSTELEME (for döngüsü) ----
        static void Listele()
        {
            if (kayitSayisi == 0)
            {
                Console.WriteLine("Henüz kayıtlı gönderi yok.");
                return;
            }

            // Başlık satırı: -10 sola, 8 sağa hizalı sütun genişliği
            Console.WriteLine($"{"Takip No",-10}{"Gönderici",-15}{"Alıcı",-15}{"Desi",8}{"Sınıf",8}{"Ücret (TL)",12}");
            Console.WriteLine(new string('-', 68));

            for (int i = 0; i < kayitSayisi; i++)
            {
                Console.WriteLine($"{takipNo[i],-10}{gonderici[i],-15}{alici[i],-15}{desi[i],8:F2}{paketSinifi[i],8}{ucret[i],12:F2}");
            }
        }
        // ---- GÖNDERİ ARAMA (string metotları: Trim, ToUpper, Contains) ----
        static void Ara()
        {
            if (kayitSayisi == 0)
            {
                Console.WriteLine("Henüz kayıtlı gönderi yok.");
                return;
            }

            Console.Write("Aranacak takip no veya alıcı adı: ");
            // Trim: baştaki/sondaki boşlukları siler, ToUpper: büyük harfe çevirir
            string aranan = (Console.ReadLine() ?? "").Trim().ToUpper();

            if (aranan == "")
            {
                Console.WriteLine("Boş arama yapılamaz.");
                return;
            }

            bool bulundu = false;
            for (int i = 0; i < kayitSayisi; i++)
            {
                // Takip no tam eşleşmeli, alıcı adında ise parça araması (Contains)
                if (takipNo[i].ToUpper() == aranan || alici[i].ToUpper().Contains(aranan))
                {
                    Console.WriteLine($"{takipNo[i]} | {gonderici[i]} -> {alici[i]} | {desi[i]:F2} desi | {paketSinifi[i]} | {ucret[i]:F2} TL");
                    bulundu = true;
                }
            }

            if (!bulundu)
                Console.WriteLine("Aranan kriterde gönderi bulunamadı.");
        }

        // ---- ÜCRETE GÖRE SIRALAMA (Array.Sort + foreach) ----
        static void Sirala()
        {
            if (kayitSayisi == 0)
            {
                Console.WriteLine("Henüz kayıtlı gönderi yok.");
                return;
            }

            // Asıl dizileri bozmamak için ücretlerin bir kopyasını ve
            // her kaydın sıra numarasını (indeks) tutan bir dizi oluşturuyoruz
            double[] siraliUcret = new double[kayitSayisi];
            int[] indeks = new int[kayitSayisi];
            for (int i = 0; i < kayitSayisi; i++)
            {
                siraliUcret[i] = ucret[i];
                indeks[i] = i;
            }

            // Array.Sort(anahtar, eşlik eden): ücretleri küçükten büyüğe sıralar,
            // indeks dizisi de ücretlerle birlikte aynı şekilde yer değiştirir
            Array.Sort(siraliUcret, indeks);

            Console.WriteLine("--- ÜCRETE GÖRE SIRALI GÖNDERİLER (artan) ---");
            foreach (int i in indeks)
            {
                Console.WriteLine($"{takipNo[i]} | {alici[i]} | {paketSinifi[i]} | {ucret[i]:F2} TL");
            }
        }
        // ---- TOPLAM KAZANÇ ----
        static void ToplamKazanc()
        {
            if (kayitSayisi == 0)
            {
                Console.WriteLine("Kayıt bulunamadı");
                return;
            }

            double toplam = 0;
            for (int i = 0; i < kayitSayisi; i++)
            {
                toplam += ucret[i];
            }

            Console.WriteLine($"Toplam kazanç: {toplam:F2} TL");
        }
                // ---- EN PAHALI GÖNDERİ ----
        static void EnPahali()
        {
            if (kayitSayisi == 0)
            {
                Console.WriteLine("Kayıt bulunamadı");
                return;
            }

            int enBuyuk = 0;
            for (int i = 1; i < kayitSayisi; i++)
            {
                if (ucret[i] > ucret[enBuyuk])
                {
                    enBuyuk = i;
                }
            }

            Console.WriteLine($"En pahalı: {takipNo[enBuyuk]} | {alici[enBuyuk]} | {ucret[enBuyuk]:F2} TL");
        }

    }
}