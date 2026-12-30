# Görev ve Proje Takip Sistemi

C# ve .NET kullanılarak **Nesne Yönelimli Programlama (OOP)** ilkeleriyle geliştirilmiş konsol tabanlı görev, hata kaydı ve araştırma takip uygulamasıdır.

## Geliştirici Bilgileri

- **Ad Soyad:** Zehranur Karaş
- **Öğrenci Numarası:** 251109012
- **GitHub Kullanıcı Adı:** `zhrnrkrs`
- **Bölüm:** Yazılım Geliştirme
- **Seçilen Konu:** Görev ve Proje Takip Uygulaması
- **Görev Dağılımı:** Bireysel proje 

## Çalıştırma Adımları

1. Depoyu bilgisayarına klonla veya indir:

```bash
git clone https://github.com/zhrnrkrs/GorevVeProjeTakip.git
```

2. `GorevVeProjeTakip.csproj` dosyasını Visual Studio ile aç (veya proje klasöründe komut satırı / terminal aç).
3. .NET 8 veya üzeri SDK ile uygulamayı çalıştır:

```bash
dotnet build
dotnet run
```

## Kullanılan OOP İlkeleri

- **Soyutlama (Abstraction):** `IsKalemi` soyut sınıfı ve `IAranabilir` arayüzü ile ortak yapı tanımlanmıştır.
- **Kalıtım (Inheritance):** `Gorev`, `HataKaydi` ve `Arastirma` sınıfları `IsKalemi` temel sınıfından türetilmiştir.
- **Çok Biçimlilik (Polymorphism):** `TeslimSuresiGun()`, `Eslesir()` ve `ToString()` metotları alt sınıflarda ihtiyaca göre `override` edilmiştir.
- **Kapsülleme (Encapsulation):** Alanlar `private` olarak tanımlanmış, geçersiz veri girişleri property set bloklarında `GecersizIslemException` ile engellenmiştir.
- **Özel Hata Yönetimi:** İş kurallarına aykırı durumlar için `GecersizIslemException` sınıfı oluşturulmuş ve `Program.cs` içinde `try-catch` bloklarıyla yakalanmıştır.

## Proje Yapısı

- `Modeller/`
  - `IsDurumu.cs`: İş kalemlerinin durumlarını tutan `enum` (`Yapilacak`, `DevamEdiyor`, `Tamamlandi`).
  - `Calisan.cs`: Çalışan bilgilerini ve atanan işleri yöneten sınıf.
  - `IsKalemi.cs`: Tüm iş türleri için ortak özellik ve metotları barındıran soyut (`abstract`) temel sınıf.
  - `Gorev.cs`: Öncelik seviyesine göre (3, 7, 14 gün) teslim süresi hesaplayan iş türü.
  - `HataKaydi.cs`: Kritik olup olmamasına göre (1 veya 3 gün) teslim süresi hesaplayan iş türü.
  - `Arastirma.cs`: Araştırma konusu bilgisini tutan ve 14 gün teslim süresine sahip iş türü.
- `Arayuzler/`
  - `IAranabilir.cs`: Metin bazlı arama yapılabilen sınıflar için arayüz.
- `Hatalar/`
  - `GecersizIslemException.cs`: Özel iş kuralı hatası sınıfı.
- `Servisler/`
  - `Proje.cs`: Çalışan/iş ekleme, atama, tamamlama, arama ve gecikme raporlama işlemlerini yöneten servis sınıfı.
- `Program.cs`: 7 seçenekli konsol menüsü, örnek başlangıç verileri ve hata yakalama akışı.

## Uygulama Menüsü

- **1.** Çalışan Ekle
- **2.** İş Kalemi Ekle (Görev / Hata Kaydı / Araştırma)
- **3.** Çalışana İş Ata
- **4.** İşi Tamamla
- **5.** Tüm Çalışanları ve İşleri Listele
- **6.** Ara (İş / Çalışan)
- **7.** Geciken İşleri Raporla
- **0.** Çıkış