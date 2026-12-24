namespace BankaYonetim.Entities;

public enum RolTipi { Admin, Gise }

public enum ParaBirimi { TRY, USD, EUR }

public enum HesapDurumu { Aktif, Kapali }

public enum IslemTuru
{
    Yatirma, Cekme, GidenHavale, GelenHavale, Faiz,
    /// <summary>İptal edilen çekme ya da giden havalenin parası hesaba geri döner.</summary>
    IptalGiris,
    /// <summary>İptal edilen yatırma ya da gelen havalenin parası hesaptan geri alınır.</summary>
    IptalCikis,
    KrediVerildi, KrediTaksiti
}

public enum IncelemeDurumu { Bekliyor, Temiz, Supheli }

/// <summary>Vade dolduğunda paraya ne yapılacağı: yeni dönem başlatılır ya da vadesiz hesaba aktarılır.</summary>
public enum VadeTalimati { Yenile, VadesizeAktar }
