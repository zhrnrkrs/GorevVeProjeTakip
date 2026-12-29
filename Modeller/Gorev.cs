using GorevVeProjeTakip.Hatalar;

namespace GorevVeProjeTakip.Modeller;

public class Gorev : IsKalemi
{
    private int _oncelik;

    public int Oncelik
    {
        get => _oncelik;
        set
        {
            if (value < 1 || value > 3)
                throw new GecersizIslemException("Öncelik 1 (düşük), 2 (orta) veya 3 (yüksek) olmalıdır.");
            _oncelik = value;
        }
    }

    public Gorev(string baslik, string aciklama, int oncelik, DateTime? olusturmaTarihi = null)
        : base(baslik, aciklama, olusturmaTarihi)
    {
        Oncelik = oncelik;
    }

    public override int TeslimSuresiGun()
    {
        return Oncelik switch
        {
            3 => 3,
            2 => 7,
            _ => 14
        };
    }

    public override string ToString()
    {
        string oncelikMetni = Oncelik switch
        {
            3 => "Yüksek",
            2 => "Orta",
            _ => "Düşük"
        };
        return $"[Görev] {base.ToString()} | Öncelik: {oncelikMetni}";
    }
}