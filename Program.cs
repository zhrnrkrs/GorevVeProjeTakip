using System.Text;
using GorevVeProjeTakip.Hatalar;
using GorevVeProjeTakip.Modeller;
using GorevVeProjeTakip.Servisler;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var proje = new Proje("Görev ve Proje Takip Sistemi");
OrnekVerileriYukle(proje);

while (true)
{
    Console.WriteLine("\n==========================================");
    Console.WriteLine($"  {proje.Ad}");
    Console.WriteLine("==========================================");
    Console.WriteLine("1. Çalışan Ekle");
    Console.WriteLine("2. İş Kalemi Ekle (Görev / Hata / Araştırma)");
    Console.WriteLine("3. Çalışana İş Ata");
    Console.WriteLine("4. İşi Tamamla");
    Console.WriteLine("5. Tüm Çalışanları ve İşleri Listele");
    Console.WriteLine("6. Ara (İş / Çalışan)");
    Console.WriteLine("7. Geciken İşleri Raporla");
    Console.WriteLine("0. Çıkış");
    Console.Write("Seçiminiz: ");

    string? secim = Console.ReadLine()?.Trim();

    if (secim == "0")
    {
        Console.WriteLine("Programdan çıkılıyor...");
        break;
    }

    try
    {
        switch (secim)
        {
            case "1":
                CalisanEkleMenusu(proje);
                break;
            case "2":
                IsEkleMenusu(proje);
                break;
            case "3":
                IsAtaMenusu(proje);
                break;
            case "4":
                IsTamamlaMenusu(proje);
                break;
            case "5":
                ListeleMenusu(proje);
                break;
            case "6":
                AramaMenusu(proje);
                break;
            case "7":
                GecikenIslerMenusu(proje);
                break;
            default:
                Console.WriteLine("Geçersiz seçim! Lütfen 0-7 arasında bir değer girin.");
                break;
        }
    }
    catch (GecersizIslemException ex)
    {
        Console.WriteLine($"\n[İş Kuralı Hatası]: {ex.Message}");
    }
    catch (FormatException)
    {
        Console.WriteLine("\n[Giriş Hatası]: Lütfen geçerli bir sayısal değer girin.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n[Beklenmeyen Hata]: {ex.Message}");
    }
}

static void OrnekVerileriYukle(Proje proje)
{
    var c1 = proje.CalisanEkle("Ayşe Yılmaz", "Kıdemli Geliştirici");
    var c2 = proje.CalisanEkle("Mehmet Demir", "Backend Geliştirici");
    var c3 = proje.CalisanEkle("Zeynep Kaya", "Test Uzmanı");

    var g1 = new Gorev("Giriş Ekranı Tasarımı", "Kullanıcı giriş arayüzünü tamamla", 3, DateTime.Now.AddDays(-5)); // Gecikmiş (3 gün süresi dolmuş)
    var g2 = new Gorev("Veritabanı Yedekleme", "Haftalık otomatik yedekleme ayarla", 2, DateTime.Now.AddDays(-2));
    var h1 = new HataKaydi("Ödeme Hatası", "Kart doğrulamada zaman aşımı oluşuyor", true, DateTime.Now.AddDays(-3)); // Gecikmiş (kritik: 1 gün)
    var h2 = new HataKaydi("Menü Kayması", "Mobilde menü simgesi kayıyor", false, DateTime.Now);
    var a1 = new Arastirma("Önbellek Çözümleri", "Redis ve bellek içi önbellek karşılaştırması", "Performans", DateTime.Now.AddDays(-16)); // Gecikmiş (14 gün)

    proje.IsEkle(g1);
    proje.IsEkle(g2);
    proje.IsEkle(h1);
    proje.IsEkle(h2);
    proje.IsEkle(a1);

    proje.IsAta(g1.Id, c1.Id);
    proje.IsAta(g2.Id, c2.Id);
    proje.IsAta(h1.Id, c2.Id);
    proje.IsAta(a1.Id, c3.Id);
}

static void CalisanEkleMenusu(Proje proje)
{
    Console.Write("Ad Soyad: ");
    string adSoyad = Console.ReadLine() ?? string.Empty;

    Console.Write("Unvan: ");
    string unvan = Console.ReadLine() ?? string.Empty;

    var calisan = proje.CalisanEkle(adSoyad, unvan);
    Console.WriteLine($"Çalışan eklendi: {calisan}");
}

static void IsEkleMenusu(Proje proje)
{
    Console.WriteLine("İş Türü Seçin: 1- Görev | 2- Hata Kaydı | 3- Araştırma");
    Console.Write("Tür: ");
    string? tur = Console.ReadLine()?.Trim();

    Console.Write("Başlık: ");
    string baslik = Console.ReadLine() ?? string.Empty;

    Console.Write("Açıklama: ");
    string aciklama = Console.ReadLine() ?? string.Empty;

    IsKalemi yeniIs;
    switch (tur)
    {
        case "1":
            Console.Write("Öncelik (1: Düşük, 2: Orta, 3: Yüksek): ");
            int oncelik = int.Parse(Console.ReadLine() ?? "0");
            yeniIs = new Gorev(baslik, aciklama, oncelik);
            break;
        case "2":
            Console.Write("Kritik mi? (E/H): ");
            string kritikCevap = (Console.ReadLine() ?? string.Empty).Trim().ToUpperInvariant();
            bool kritikMi = kritikCevap == "E" || kritikCevap == "EVET";
            yeniIs = new HataKaydi(baslik, aciklama, kritikMi);
            break;
        case "3":
            Console.Write("Araştırma Konusu: ");
            string konu = Console.ReadLine() ?? string.Empty;
            yeniIs = new Arastirma(baslik, aciklama, konu);
            break;
        default:
            throw new GecersizIslemException("Geçersiz iş türü seçildi.");
    }

    proje.IsEkle(yeniIs);
    Console.WriteLine($"İş eklendi: {yeniIs}");
}

static void IsAtaMenusu(Proje proje)
{
    Console.Write("Atanacak İş ID: ");
    int isId = int.Parse(Console.ReadLine() ?? "0");

    Console.Write("Çalışan ID: ");
    int calisanId = int.Parse(Console.ReadLine() ?? "0");

    proje.IsAta(isId, calisanId);
    Console.WriteLine("İş başarıyla atandı.");
}

static void IsTamamlaMenusu(Proje proje)
{
    Console.Write("Tamamlanacak İş ID: ");
    int isId = int.Parse(Console.ReadLine() ?? "0");

    proje.IsTamamla(isId);
    Console.WriteLine("İş tamamlandı olarak işaretlendi.");
}

static void ListeleMenusu(Proje proje)
{
    Console.WriteLine("\n--- ÇALIŞANLAR ---");
    if (proje.Calisanlar.Count == 0)
        Console.WriteLine("Kayıtlı çalışan yok.");
    else
        foreach (var c in proje.Calisanlar)
            Console.WriteLine(c);

    Console.WriteLine("\n--- İŞ KALEMLERİ ---");
    if (proje.Isler.Count == 0)
        Console.WriteLine("Kayıtlı iş kalemi yok.");
    else
        foreach (var i in proje.Isler)
            Console.WriteLine(i);
}

static void AramaMenusu(Proje proje)
{
    Console.Write("Aranacak kelime: ");
    string metin = Console.ReadLine() ?? string.Empty;

    var sonuclar = proje.Ara(metin);
    Console.WriteLine($"\n--- ARAMA SONUÇLARI ({sonuclar.Count}) ---");
    if (sonuclar.Count == 0)
        Console.WriteLine("Eşleşen kayıt bulunamadı.");
    else
        foreach (var item in sonuclar)
            Console.WriteLine(item);
}

static void GecikenIslerMenusu(Proje proje)
{
    var gecikenler = proje.GecikenIsleriGetir();
    Console.WriteLine($"\n--- GECİKEN İŞLER ({gecikenler.Count}) ---");
    if (gecikenler.Count == 0)
        Console.WriteLine("Geciken iş bulunmuyor.");
    else
        foreach (var item in gecikenler)
            Console.WriteLine(item);
}