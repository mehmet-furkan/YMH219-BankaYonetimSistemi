# Banka Yönetim Sistemi

YMH219 Nesne Tabanlı Programlama dersi dönem projesi. Bir banka şubesinde çalışan personelin kullandığı masaüstü uygulaması.

Personel müşteri kaydeder, hesap açar, para yatırıp çeker, havale yapar ve hesap dökümü alır. Yapay zekâ her işleme bir risk puanı verir ve olağan dışı olanları işaretler. Yönetici ayrıca personeli ve şubeleri yönetir.

![Panel ekranı](docs/ekranlar/02-panel.png)

Tasarım belgesi: [docs/tasarim.md](docs/tasarim.md)

## Özellikler
- **Müşteriler:** bireysel ve kurumsal müşteri ekleme, düzenleme, silme ya da pasife alma; TCKN, e-posta ve telefon doğrulaması.
- **Hesaplar:** vadesiz, vadeli ve döviz hesabı; IBAN otomatik üretilir, vade sonu faizi ve stopajı önceden gösterilir.
- **Para işlemleri:** yatırma, çekme ve havale. Havale tek veritabanı işlemiyle yapılır: ya iki hesap birden güncellenir ya hiçbiri.
- **İşlem geçmişi:** tarih, tür, tutar ve metne göre filtreleme.
- **Panel:** özet kartlar, 30 günlük para akışı grafiği, şubelere göre mevduat.
- **Şüpheli işlemler:** risk puanı ve nedenleri, inceleme kararı, modeli yeniden eğitme.
- **Hesap dökümü:** önizleme, PDF ve Excel çıktısı. Tablolar sağ tıkla Excel'e aktarılır.
- **Kasa:** gişe güne kasasını açarak başlar, akşam parayı sayıp kapatır; program farkı gösterir. Yatırma ve çekme kasayı da değiştirir, kasa kapalıyken nakit işlem yapılamaz.
- **İhtiyaç kredisi:** başvuru, nedenleri görünen puan kartı, yönetici kararı, eşit taksitli ödeme planı, taksit tahsilatı ve gecikme bedeli.
- **İşlem iptali:** kayıt silinmez, ters kaydı atılır. Havalenin iki tarafı birlikte geri alınır.
- **Müşteri özeti:** hesaplar, krediler ve son işlemler tek pencerede.
- **Onay merkezi:** gişenin günlük limiti aşan ya da yapay zekânın şüpheli bulduğu çekme ve havalesi hemen yapılmaz, yöneticinin onayına düşer. Onay anında bakiye ve bütün kurallar yeniden denetlenir.
- **Gün sonu:** banka kendi iş gününü tutar. Yönetici günü kapatınca kredi taksitleri çekilir, vadesi dolan hesapların faizi stopaj düşülerek yatar, hesap yenilenir ya da para vadesiz hesaba geçer. Hepsi tek veritabanı işlemidir.
- **Denetim kaydı:** kim, ne zaman, ne yaptı. Yalnızca eklenir; değiştirilemez ve silinemez.
- **Roller:** personel, şube, gün sonu ve denetim ekranlarını yalnızca yönetici görür; onayı da yalnızca yönetici verir.

## Ekran görüntüleri
Görüntülerdeki bütün kişi, kimlik ve hesap bilgileri uydurmadır.

| | |
|---|---|
| **Giriş**<br>![Giriş](docs/ekranlar/01-giris.png) | **Müşteriler**<br>![Müşteriler](docs/ekranlar/03-musteriler.png) |
| **Müşteri formu**<br>![Müşteri formu](docs/ekranlar/04-musteri-formu.png) | **Hesaplar**<br>![Hesaplar](docs/ekranlar/05-hesaplar.png) |
| **Hesap açma**<br>![Hesap açma](docs/ekranlar/06-hesap-ac.png) | **Para yatır / çek**<br>![Para yatır / çek](docs/ekranlar/07-para-yatir-cek.png) |
| **Havale**<br>![Havale](docs/ekranlar/08-havale.png) | **İşlem geçmişi**<br>![İşlem geçmişi](docs/ekranlar/09-islem-gecmisi.png) |
| **Hesap dökümü**<br>![Hesap dökümü](docs/ekranlar/10-hesap-dokumu.png) | **Şüpheli işlemler**<br>![Şüpheli işlemler](docs/ekranlar/11-supheli-islemler.png) |
| **Şüpheli işlem uyarısı**<br>![Şüpheli işlem uyarısı](docs/ekranlar/12-supheli-uyari.png) | **Personel (yönetici)**<br>![Personel](docs/ekranlar/13-personel.png) |
| **Personel formu (yönetici)**<br>![Personel formu](docs/ekranlar/15-personel-formu.png) | **Şubeler (yönetici)**<br>![Şubeler](docs/ekranlar/14-subeler.png) |
| **Onay merkezi**<br>![Onay merkezi](docs/ekranlar/18-onay-merkezi.png) | **Gün sonu (yönetici)**<br>![Gün sonu](docs/ekranlar/19-gun-sonu.png) |
| **Denetim kaydı (yönetici)**<br>![Denetim kaydı](docs/ekranlar/20-denetim-kaydi.png) | **Kasa**<br>![Kasa](docs/ekranlar/21-kasa.png) |
| **Kasa sayımı**<br>![Kasa sayımı](docs/ekranlar/22-kasa-sayim.png) | **Krediler**<br>![Krediler](docs/ekranlar/23-krediler.png) |
| **Kredi başvurusu**<br>![Kredi başvurusu](docs/ekranlar/24-kredi-basvuru.png) | **Ödeme planı**<br>![Ödeme planı](docs/ekranlar/25-odeme-plani.png) |
| **Müşteri özeti**<br>![Müşteri özeti](docs/ekranlar/26-musteri-ozeti.png) | |
| **Şube formu (yönetici)**<br>![Şube formu](docs/ekranlar/16-sube-formu.png) | **Koyu tema**<br>![Koyu tema](docs/ekranlar/17-panel-koyu.png) |

## Kurulum ve çalıştırma
Gerekenler: Windows 10/11 (64 bit), .NET 10 SDK, Visual Studio 2026 ve DevExpress WinForms 26.1.5. DevExpress paketleri nuget.org'da değildir; DevExpress kurulumu bunları bilgisayara yerel NuGet kaynağı olarak ekler.

```powershell
git clone https://github.com/mehmet-furkan/YMH219-BankaYonetimSistemi.git
cd YMH219-BankaYonetimSistemi
dotnet run --project src/BankaYonetim.UI
```

Testler için: `dotnet test`

İlk açılışta veritabanı oluşturulur, örnek veri yüklenir ve yapay zekâ modeli eğitilir; bu yüzden ilk açılış birkaç saniye uzun sürer. Veriler `%LOCALAPPDATA%\BankaYonetim` klasöründe durur. Uygulama kapalıyken bu klasör silinirse örnek veri baştan yüklenir.

Eski bir sürümün veritabanı varsa açılışta yeni sürüme taşınır; önce aynı klasöre `banka-yedek-….db` adıyla kopyası alınır. Program birkaç gün açılmadıysa yönetici önce Gün Sonu ekranından geride kalan günleri kapatır.

Derlemek için etkin bir DevExpress lisansı gerekir; lisanssız derlemede deneme uyarısı görünür.

### Demo kullanıcıları
**Yalnızca demo içindir**; gerçek bir hesaba ya da kişiye ait değildir.

| Rol | Kullanıcı adı | Parola |
|---|---|---|
| Yönetici | `admin` | `Admin2026` |
| Gişe | `gise1` … `gise5` | `Gise2026` |

### Kurulum dosyası (setup .exe) üretme
Inno Setup 6 kuruluyken:

```powershell
powershell -ExecutionPolicy Bypass -File kurulum/paketle.ps1
```

Çıktı `artifacts/kurulum` klasörüne yazılır. Hazır kurulum dosyası [Releases](https://github.com/mehmet-furkan/YMH219-BankaYonetimSistemi/releases) sayfasındadır; kurmak için .NET ya da DevExpress gerekmez.

## Teknolojiler
- C# / .NET 10, Windows Forms
- DevExpress WinForms ve XtraReports 26.1.5
- SQLite + Entity Framework Core 10
- ML.NET (FastTree ile şüpheli işlem tespiti)
- xUnit (birim testleri)
- Inno Setup 6 (kurulum dosyası)

## Proje yapısı
```
src/BankaYonetim.Entities   → varlık sınıfları, alan kuralları, doğrulama
src/BankaYonetim.Data       → DbContext, repository, migration'lar, örnek veri
src/BankaYonetim.Business   → servisler ve yapay zekâ
src/BankaYonetim.UI         → WinForms + DevExpress arayüzü
tests/BankaYonetim.Tests    → birim testleri
kurulum                     → Inno Setup betiği ve paketleme betiği
docs                        → tasarım belgesi, diyagramlar ve ekran görüntüleri
```
Bağımlılık tek yönlüdür: UI → Business → Data → Entities.

### Nesne tabanlı programlama kavramları nerede?
| Kavram | Projedeki yeri |
|---|---|
| Soyut sınıf ve kalıtım | `Hesap` → `VadesizHesap`, `VadeliHesap`, `DovizHesap`; `Musteri` → `BireyselMusteri`, `KurumsalMusteri` |
| Çok biçimlilik | `FaizHesapla` ve `CekimEngeli` hesap türüne göre farklı çalışır (ör. vadeli hesaptan vade dolmadan para çekilemez) |
| Kapsülleme | `Bakiye` dışarıdan değiştirilemez, yalnızca `ParaYatir` ve `ParaCek` ile değişir |
| Çok biçimlilik (arayüzle) | `IGunSonuAdimi`: gün sonu, adımların ne yaptığını bilmeden hepsini sırayla çalıştırır (`KasaKontrolAdimi`, `BekleyenTalepAdimi`, `TaksitAdimi`, `VadeAdimi`) |
| Arayüz | `IIsGunu`, `IDenetim`, `IKasa`, `IRepository<T>`, `IMusteriServisi`, `IHesapServisi`, `IIslemServisi`, `IRiskAnalizcisi` |
| Generic yapı | `Repository<T> where T : VarlikTabani`, `HesapServisi.Ac<T> where T : Hesap` |
| İstisna yönetimi | `BankaException` ve ondan türeyen hatalar (ör. `YetersizBakiyeException`) |

## Diyagramlar
- [Sınıf diyagramı: varlıklar](docs/diyagramlar/01-sinif-varliklar.png)
- [Sınıf diyagramı: servisler, yapay zekâ ve veri katmanı](docs/diyagramlar/02-sinif-servisler.png)
- [Sınıf diyagramı: hata sınıfları](docs/diyagramlar/03-sinif-istisnalar.png)
- [Kullanım durumu (use-case)](docs/diyagramlar/04-kullanim-durumu.png)
- [Aktivite: havale](docs/diyagramlar/05-aktivite-havale.png)
- [Sıralama (sequence): havale](docs/diyagramlar/06-siralama-havale.png)
- [Etkileşim (interaction): şüpheli işlem inceleme ve modeli yeniden eğitme](docs/diyagramlar/07-etkilesim-inceleme.png)
- [ER diyagramı: temel tablolar](docs/diyagramlar/08-er.png)
- [Sınıf diyagramı: şube işleyişi (kasa, kredi, onay, gün sonu)](docs/diyagramlar/10-sinif-sube.png)
- [ER diyagramı: şube işleyişi tabloları](docs/diyagramlar/11-er-sube.png)

![ER diyagramı](docs/diyagramlar/08-er.png)

## Yapay zekâ kullanımı
Bu projede yapay zekâ iki ayrı şekilde yer alıyor:

1. **Uygulamanın özelliği olarak:** ML.NET ile eğitilen bir sınıflandırma modeli her para işlemine 0–100 arası bir risk puanı verir ve olağan dışı işlemleri "şüpheli" olarak işaretler. Model uygulamanın içinde çalışır, internet gerektirmez. Eğitim verisi gerçek banka verisi değildir; örnek veri yükleyicinin ürettiği sentetik veridir. Çapraz doğrulamada (modelin hiç görmediği müşterilerle) şüpheli işlemlerin yaklaşık %67'si yakalandı, "şüpheli" uyarılarının yaklaşık %94'ü doğru çıktı; bu oranlar yalnızca sentetik veri için geçerlidir. Kredi puanı yapay zekâ değildir; gerçek kredi verisi olmadığı için kuralları açık bir puan kartı kullanıldı.
2. **Geliştirme aracı olarak:** Kodun yazımında, birim testlerinde ve belgelerde Anthropic'in **Claude Code** yapay zekâ asistanından yararlanıldı. Arayüzün son görünümünün taslağını (renkler, yerleşim) OpenAI'nin **Codex** aracı hazırladı; 1.2 ve 2.0 sürümlerinin kodunu da Codex inceledi. Konu, kapsam, ekranlar ve tasarım kararları öğrenci tarafından belirlendi; üretilen kod derlenip testlerle denetlendi. Ayrıntılar yazılı raporda yer alıyor.

---
**Mehmet Furkan Akyar** — 240541056
