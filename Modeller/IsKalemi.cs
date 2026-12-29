using GorevVeProjeTakip.Arayuzler;
using GorevVeProjeTakip.Hatalar;

namespace GorevVeProjeTakip.Modeller;

public abstract class IsKalemi : IAranabilir
{
    private static int _sayac = 1;
    private string _baslik = string.Empty;
    private string _aciklama = string.Empty;
    private DateTime _olusturmaTarihi;
    private IsDurumu _durum;
    private Calisan? _atananCalisan;

    public int Id { get; }

    public string Baslik
    {
        get => _baslik;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new GecersizIslemException("İş başlığı boş olamaz.");
            _baslik = value.Trim();
        }
    }

    public string Aciklama
    {
        get => _aciklama;
        set => _aciklama = value?.Trim() ?? string.Empty;
    }

    public DateTime OlusturmaTarihi
    {
        get => _olusturmaTarihi;
        private set => _olusturmaTarihi = value;
    }

    public IsDurumu Durum
    {
        get => _durum;
        set => _durum = value;
    }

    public Calisan? AtananCalisan
    {
        get => _atananCalisan;
        set => _atananCalisan = value;
    }

    protected IsKalemi(string baslik, string aciklama, DateTime? olusturmaTarihi = null)
    {
        Id = _sayac++;
        Baslik = baslik;
        Aciklama = aciklama;
        OlusturmaTarihi = olusturmaTarihi ?? DateTime.Now;
        Durum = IsDurumu.Yapilacak;
    }

    public abstract int TeslimSuresiGun();

    public DateTime SonTarih => OlusturmaTarihi.AddDays(TeslimSuresiGun());

    public bool GeciktiMi()
    {
        return Durum != IsDurumu.Tamamlandi && DateTime.Now > SonTarih;
    }

    public virtual bool Eslesir(string metin)
    {
        if (string.IsNullOrWhiteSpace(metin)) return false;
        return Baslik.Contains(metin, StringComparison.OrdinalIgnoreCase)
            || Aciklama.Contains(metin, StringComparison.OrdinalIgnoreCase);
    }

    public override string ToString()
    {
        string atanan = AtananCalisan != null ? AtananCalisan.AdSoyad : "Atanmadı";
        string gecikme = GeciktiMi() ? " [GECİKTİ]" : "";
        return $"[#{Id}] {Baslik} | Durum: {Durum} | Atanan: {atanan} | Son Tarih: {SonTarih:dd.MM.yyyy}{gecikme}";
    }
}