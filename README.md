# Kargo Desi ve Ücret Hesaplama Otomasyonu

BLI 1117 Programlama Temelleri dersi ekip projesi (2026-2027 Güz).
C# konsol uygulaması.

## Ekip
| Üye | GitHub | Sorumlu olduğu kısımlar |
|---|---|---|
| Arda Akçay | @akcayarda102-sudo | Projenin ilk sürümü: menü, veri kontrolü, gönderi ekleme, listeleme, desi ve ücret hesaplama, arama, sıralama |
| Arda Can Kaya | @kayaarda697-cloud | Toplam kazanç ve en pahalı gönderi özellikleri |

Not: İlk sürüm tek bilgisayarda geliştirildi. Bu nedenle Arda Can Kaya adına görünen ilk 4 commit de aynı bilgisayardan gönderildi.

## Özellikler
1. Yeni gönderi ekleme (gönderici, alıcı, en/boy/yükseklik, aktarma bölgesi)
2. Tüm gönderileri tablo halinde listeleme
3. Takip numarası veya alıcı adına göre arama
4. Ücrete göre küçükten büyüğe sıralama
5. Toplam kazancı gösterme
6. En pahalı gönderiyi gösterme

## Hesaplama Kuralları
- **Desi** = (En × Boy × Yükseklik) / 3000
- **Paket sınıfı ve taban ücret:**
  | Desi | Sınıf | Taban Ücret |
  |---|---|---|
  | ≤ 5 | Küçük | 50 TL |
  | 5 – 20 | Orta | 100 TL |
  | > 20 | Büyük | 200 TL |
- **Aktarma ek ücreti (recursive):** n. bölge n × 10 TL ekler.
  Örnek: 3 bölge → 30 + 20 + 10 = 60 TL
- **Toplam ücret** = Taban ücret + Aktarma ek ücreti

## Kullanılan Programlama Yapıları
| Yapı | Nerede |
|---|---|
| Global / yerel değişken kapsamı | Sınıf düzeyi diziler, `Main` içindeki `devam` |
| Operatörler | `DesiHesapla`, toplam ücret hesabı |
| if - else if | `PaketSinifiBul` |
| switch-case | Ana menü, `TabanUcret` |
| Döngüler (while, for, foreach) | Menü, `PozitifSayiAl`, `Listele`, `Sirala` |
| Diziler | Takip no, gönderici, alıcı, desi, sınıf, ücret |
| String metotları | `Ara` (Trim, ToUpper, Contains) |
| TryParse ile veri doğrulama | `PozitifSayiAl`, aktarma bölgesi girişi |
| Öz yinelemeli (recursive) metot | `AktarmaUcreti` |
| Array.Sort | `Sirala` |

## Çalıştırma
```
dotnet run --project KargoDesiHesaplama
```
veya `KargoDesiHesaplama.sln` dosyasını IDE'de açıp çalıştırın.