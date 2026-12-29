using GorevVeProjeTakip.Hatalar;
using GorevVeProjeTakip.Modeller;

namespace GorevVeProjeTakip.Servisler;

public class Proje
{
    private readonly List<Calisan> _calisanlar = new();
    private readonly List<IsKalemi> _isler = new();

    public string Ad { get; }
    public IReadOnlyList<Calisan> Calisanlar => _calisanlar.AsReadOnly();
    public IReadOnlyList<IsKalemi> Isler => _isler.AsReadOnly();

    public Proje(string ad)
    {
        if (string.IsNullOrWhiteSpace(ad))
            throw new GecersizIslemException("Proje adı boş olamaz.");
        Ad = ad.Trim();
    }

    public Calisan CalisanEkle(string adSoyad, string unvan)
    {
        var calisan = new Calisan(adSoyad, unvan);
        _calisanlar.Add(calisan);
        return calisan;
    }

    public void IsEkle(IsKalemi isKalemi)
    {
        if (isKalemi == null)
            throw new GecersizIslemException("Eklenecek iş boş olamaz.");
        _isler.Add(isKalemi);
    }

    public Calisan CalisanBul(int calisanId)
    {
        var calisan = _calisanlar.FirstOrDefault(c => c.Id == calisanId);
        if (calisan == null)
            throw new GecersizIslemException($"#{calisanId} numaralı çalışan bulunamadı.");
        return calisan;
    }

    public IsKalemi IsBul(int isId)
    {
        var isKalemi = _isler.FirstOrDefault(i => i.Id == isId);
        if (isKalemi == null)
            throw new GecersizIslemException($"#{isId} numaralı iş kalemi bulunamadı.");
        return isKalemi;
    }

    public void IsAta(int isId, int calisanId)
    {
        var isKalemi = IsBul(isId);
        var calisan = CalisanBul(calisanId);

        if (isKalemi.Durum == IsDurumu.Tamamlandi)
            throw new GecersizIslemException("Tamamlanmış bir iş yeniden atanamaz.");

        isKalemi.AtananCalisan = calisan;
        if (isKalemi.Durum == IsDurumu.Yapilacak)
            isKalemi.Durum = IsDurumu.DevamEdiyor;

        calisan.IsEkle(isKalemi);
    }

    public void IsTamamla(int isId)
    {
        var isKalemi = IsBul(isId);

        if (isKalemi.AtananCalisan == null)
            throw new GecersizIslemException("Çalışana atanmamış bir iş tamamlanamaz.");

        if (isKalemi.Durum == IsDurumu.Tamamlandi)
            throw new GecersizIslemException("Bu iş zaten tamamlanmış.");

        isKalemi.Durum = IsDurumu.Tamamlandi;
    }

    public List<IsKalemi> Ara(string metin)
    {
        if (string.IsNullOrWhiteSpace(metin))
            return new List<IsKalemi>();

        return _isler.Where(i => i.Eslesir(metin) || (i.AtananCalisan != null && i.AtananCalisan.Eslesir(metin))).ToList();
    }

    public List<IsKalemi> GecikenIsleriGetir()
    {
        return _isler.Where(i => i.GeciktiMi()).ToList();
    }
}