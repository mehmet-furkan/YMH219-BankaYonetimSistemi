# Banka Yönetim Sistemi — Tasarım

YMH219 Nesne Tabanlı Programlama dönem projesi. Bireysel.

## 1. Amaç

Bir banka şubesinde çalışan personelin kullandığı bir masaüstü uygulaması. Personel müşteri kaydeder, hesap açar, para yatırır, para çeker, havale yapar ve hesap dökümü alır. Yönetici ayrıca personeli ve şubeleri yönetir.

- Göze hoş gelen bir arayüz.
- Şüpheli işlemleri bulan yapay zekâ özelliği.
- Ders kavramlarının (kalıtım, arayüz, istisna vb.) kodda açıkça görünmesi.

## 2. Hedefler

- Föydeki zorunlu şartların hepsi: WinForms + DevExpress, veritabanı, GitHub, yapay zekâ.
- Rubrikte puan getiren her şey görünür olacak:
  - CRUD işlemleri ve birbirine bağlı tablolar.
  - Katmanlı mimari ve OOP kavramları.
  - Girdi doğrulama ve anlaşılır hata mesajları.
  - Raporlama ve dışa aktarma.
- Sunumda takılmadan çalışmalı. İnternet gerektiren hiçbir zorunlu özellik olmayacak.
- İlk açılışta örnek veri yüklenecek, böylece grafikler ve tablolar boş görünmeyecek.

**Hedef dışı:**
- Gerçek bir bankaya bağlanmak.
- Gerçek kur verisi çekmek.
- Çoklu kullanıcı ya da sunucu yapısı.
- Müşterinin kendisinin kullandığı bir ekran.

**Başarısızlık sayılacak durumlar (çalışsa bile):**
- Demoda çöken veya boş görünen bir ekran.
- Öğrencinin sunumda açıklayamayacağı kadar karmaşık kod.
- Tek seferde yüklenmiş gibi görünen bir commit geçmişi.

## 3. Kısıtlar

- Visual Studio 2026, C#, .NET 10, Windows Forms.
- DevExpress 26.1.5 bilgisayarda kurulu. Deneme süresi dolduğu için arayüzde "trial" filigranı görünecek; föy bunu kabul ediyor.
- Access dışında bir veritabanı. **SQLite + Entity Framework Core** seçildi:
  - Kurulum gerektirmiyor, başka bir bilgisayarda da direkt çalışır.
  - Föy EF Core'u öneriyor.
- Repoya parola, API anahtarı veya bağlantı dizesi girmeyecek.
  - Veritabanı dosyası `%LOCALAPPDATA%\BankaYonetim\banka.db` konumunda tutulacak.
  - Yerel ayarlar `.gitignore` ile repo dışında kalacak.
- Commit geçmişi her gün küçük, anlamlı adımlarla ilerleyecek.

## 4. Değerlendirilen yaklaşımlar

| | Yaklaşım | Artısı | Eksisi |
|---|---|---|---|
| **A (seçildi)** | Banka personeli paneli | CRUD ve birbirine bağlı tablolar doğal olarak çıkıyor; sunumda internete ihtiyaç yok | Müşteri uygulaması kadar gösterişli değil, bu açık temayla ve grafiklerle kapatılacak |
| B | Müşteri gözünden mobil bankacılık hissi | Daha gösterişli | Müşteri silme ya da personel yönetimi gibi işlemler doğal durmuyor, notun büyük kısmını kaybettirir |
| C | A'ya ek olarak sohbet asistanı (Ollama veya bulut API) | Etkileyici | Sunumda model ya da internet sorun çıkarabilir; **A bittikten sonra zaman kalırsa** eklenecek |

## 5. Ekranlar

**Ana pencere**
- Solda lacivert gezinme menüsü (DevExpress AccordionControl): üstte amblem, altta giriş yapan personel ve rolü. Açık ekran menüde seçili görünür; "Şüpheli İşlemler" satırında inceleme bekleyen işlem sayısı yazar.
- Üstte ince bir çubuk: solda şube, sağda açık/koyu tema, oturumu kapat ve çıkış düğmeleri.
- Ortada sekmeli içerik alanı (XtraTabbedMdiManager).
- Açık ve koyu temanın renkleri DevExpress WXI temasına eklenen iki palettedir (`Tema.cs`); seçim bir sonraki açılışta hatırlanır.

> İlk sürümde üstte Ribbon menüsü ve hazır tema galerisi vardı. 23 Aralık'ta daha sade bir görünüm için bu düzene geçildi.

```
┌────────────┬──────────────────────────────────────────────┐
│ ⌂ Banka    │ Merkez Şube     [Koyu tema] Oturumu kapat ⏻  │
│   Yönetim  ├──────────────────────────────────────────────┤
│ Panel      │ Panel ×  Hesaplar ×                          │
│ Müşteriler │ ┌TL mevduat─┬Müşteri─┬İşlemler─┬Şüpheli──┐   │
│ Hesaplar   │ └───────────┴────────┴─────────┴─────────┘   │
│ Havale     │ [TL para akışı grafiği]   [şube halkası]     │
│ Şüpheli 102│ Son işlemler tablosu (şüpheliler kırmızı)    │
│ YH Yönetici│                                              │
└────────────┴──────────────────────────────────────────────┘
```

| Ekran | İçerik |
|---|---|
| Giriş | Kullanıcı adı ve parola. Üç kez yanlış girilirse kısa bir bekleme süresi başlar. |
| Panel (ana sayfa) | Özet kartları: toplam mevduat, bugünkü işlem sayısı, şüpheli işlem sayısı, müşteri sayısı. Son 30 günün para giriş-çıkış grafiği, şubelere göre mevduat pastası, son işlemler tablosu. |
| Müşteriler | GridControl ile listeleme, arama ve filtreleme. Ekleme, düzenleme ve silme formu. Müşterinin satırı açılınca altında hesapları görünür (master-detail). |
| Hesaplar | Vadesiz, vadeli ve döviz hesabı açma. IBAN otomatik üretilir. Hesap kapatma: bakiye sıfır değilse kapatılamaz. Vadeli hesapta vade sonu faiz önizlemesi gösterilir. |
| İşlemler | Para yatırma, çekme ve hesaplar arası havale formları. İşlem geçmişi tablosunda tarih aralığı, tür ve tutar filtreleri var. |
| Şüpheli işlemler | Yapay zekânın işaretlediği işlemler, risk puanına göre sıralı. Puanın nedenleri gösterilir. Personel işlemi "incelendi / temiz" ya da "incelendi / şüpheli" olarak işaretler. |
| Hesap dökümü | Seçilen tarih aralığı için DevExpress raporu. PDF olarak ve Excel olarak dışa aktarılabilir. |
| Personel ve şubeler | Yalnızca Admin görür. Personel ve şube ekleme, düzenleme. Personel silinmez, pasife alınır; şube yalnızca boşsa silinebilir. |

**Roller:**
- **Admin:** her şeyi görür.
- **Gişe:** personel ve şube ekranlarını göremez. Hesabın günlük limitini aşan bir havaleyi yapamaz; bunu yalnızca Admin yapabilir.

Havale yalnızca aynı para birimindeki hesaplar arasında yapılabilir. Gerçek kur verisi olmadığı için TL ile döviz arasında çeviri yapılmaz.

## 6. Veritabanı (SQLite + EF Core, migration'larla)

| Tablo | Alanlar (özet) | İlişki |
|---|---|---|
| Sube | Id, Ad, Il, Adres | 1 şubenin çok personeli ve çok müşterisi olur |
| Personel | Id, AdSoyad, KullaniciAdi, ParolaOzeti, Tuz, Rol, Aktif, SubeId | Personel → Sube |
| Musteri (TPH) | Id, MusteriNo, Telefon, Eposta, Adres, KayitTarihi, SubeId, **Tip** | BireyselMusteri: Ad, Soyad, TCKN, DogumTarihi. KurumsalMusteri: Unvan, VergiNo |
| Hesap (TPH) | Id, Iban, Bakiye, ParaBirimi, AcilisTarihi, Durum, MusteriId, **Tip** | VadesizHesap: GunlukLimit. VadeliHesap: VadeBitis, FaizOrani. DovizHesap: (ParaBirimi USD/EUR) |
| Islem | Id, Tur, Tutar, Tarih, Aciklama, HesapId, KarsiHesapId?, PersonelId, RiskPuani, IncelemeDurumu | Islem → Hesap, Islem → Personel |

- Tutarlar `decimal` olarak tutulacak.
- Her havale tek bir veritabanı işlemi (transaction) içinde yapılacak: ya iki hesap birden güncellenir ya hiçbiri.
- Ayrı bir "giden / gelen" kaydı tutulacak, böylece iki hesabın dökümü de doğru çıkar.

## 7. Mimari ve OOP

Tek çözüm (solution) altında dört proje:

```
BankaYonetim.Entities   → varlık sınıfları, enum'lar
BankaYonetim.Data       → DbContext, migration'lar, Repository<T>, örnek veri yükleyici
BankaYonetim.Business   → servisler, doğrulama, özel istisnalar, yapay zekâ
BankaYonetim.UI         → WinForms + DevExpress formları
```

Bağımlılık yönü tek yönlü: UI → Business → Data → Entities.

| Föydeki kavram | Projede nerede |
|---|---|
| Sınıf / nesne, kapsülleme | Bakiye dışarıdan değiştirilemez. Yalnızca `ParaYatir` ve `ParaCek` metotlarıyla değişir; bu metotlar tutarı doğrular. |
| Kalıtım + soyut sınıf | `abstract class Hesap` sınıfından `VadesizHesap`, `VadeliHesap` ve `DovizHesap` türer. `abstract class Musteri` sınıfından `BireyselMusteri` ve `KurumsalMusteri` türer. |
| Çok biçimlilik | `Hesap.FaizHesapla()` ve `Hesap.CekimEngeli()` her hesap türünde farklı çalışır. Örneğin vadeli hesaptan vade dolmadan para çekilemez. |
| Arayüz | `IRepository<T>`, `IMusteriServisi`, `IIslemServisi`, `IRiskAnalizcisi` |
| Generic yapılar | `Repository<T> where T : VarlikTabani`, `HesapServisi.Ac<T> where T : Hesap` (her hesap türünün ortak açılış adımları) |
| Koleksiyonlar | `List<Islem>`, giriş kilidi için `Dictionary` (kullanıcı adı → hatalı deneme), örnek veride tekrarsız kimlik no için `HashSet<string>` |
| İstisna yönetimi | `BankaException` sınıfından `YetersizBakiyeException`, `LimitAsildiException`, `HesapKapaliException`, `VadeDolmadiException` ve `GecersizGirdiException` türer. Arayüz bu hataları yakalayıp Türkçe mesaj gösterir. |
| Doğrulama | TCKN algoritma kontrolü, IBAN mod-97 kontrolü, e-posta ve telefon biçim kontrolü |

Parolalar düz metin olarak saklanmayacak; PBKDF2 ile tuzlanıp özetlenecek.

## 8. Yapay zekâ: şüpheli işlem tespiti (ML.NET)

ML.NET uygulamanın içinde çalışıyor, internet gerektirmiyor.

**Girdi özellikleri:**
- Tutar.
- Müşterinin ortalama işlem tutarına oranı.
- İşlem saati.
- Hafta sonu mu.
- Son 1 saatteki işlem sayısı.
- Karşı hesaba ilk kez mi gönderiliyor.
- Hesabın yaşı.
- İşlem türü (çıkış mı, giden havale mi).
- Son 24 saatteki çıkış sayısı ve tutarın bakiyeye oranı (uygulama sırasında eklendi: parçalı çekim ve hesabı boşaltma kalıpları bunlarsız ayırt edilemiyordu).

**Model:** İkili sınıflandırma (FastTree). Çıktı 0–100 arası bir risk puanı. 70 ve üstü "şüpheli" sayılır.

**Eğitim verisi:**
- Gerçek banka verisi olmadığı için örnek veri yükleyici, normal davranışların yanına bilinen şüpheli kalıplar ekler. Örnekler: gece yarısı yüksek tutar, kısa sürede çok sayıda havale, yeni hesaptan büyük çıkış.
- Model bu veriyle eğitilir.
- Raporda verinin sentetik olduğu açıkça yazılacak.
- Başarı 5 parçalı çapraz doğrulamayla ölçülür: model, eğitimde hiç görmediği müşterilerin işlemleriyle sınanır.

**Çalışma şekli:**
- Her yeni işlem kaydedilirken puanlanır ve puan `Islem.RiskPuani` alanına yazılır.
- Şüpheli işlemler tabloda kırmızı satır olarak görünür.
- Şüpheli işlemler ekranında puanın en çok hangi özellikten geldiği basit bir açıklamayla gösterilir. Örnek: "Tutar müşteri ortalamasının 12 katı".
- Model dosyası repoda yoksa uygulama ilk açılışta modeli eğitip kaydeder.
- Admin "Modeli yeniden eğit" düğmesine basabilir. Personelin "temiz / şüpheli" kararları bu eğitimde doğru cevap olarak kullanılır.

## 9. Örnek veri

İlk açılışta aşağıdaki veriler sabit bir rastgele sayı tohumuyla (seed) üretilir; böylece her açılışta aynı veri çıkar:

| Veri | Miktar |
|---|---|
| Şube | 3 |
| Personel | 6 (1 Admin, 5 Gişe) |
| Müşteri | yaklaşık 40 |
| Hesap | yaklaşık 70 |
| İşlem | son 6 aya yayılmış yaklaşık 3.000; bunların bir kısmı şüpheli kalıp |

Demo kullanıcılarının parolaları README'de "yalnızca demo" diye yazılır. Bunlar gerçek bir sırra karşılık gelmiyor.

## 10. Raporlama ve dışa aktarma

- DevExpress XtraReports ile hesap dökümü. İçeriği: banka başlığı, müşteri ve IBAN bilgisi, işlem tablosu, dönem başı ve dönem sonu bakiye.
- PDF olarak dışa aktarma.
- Her tablonun sağ tık menüsünde "Excel'e aktar".

## 11. Takvim (her gün küçük ve anlamlı commit'ler)

| Gün | İş |
|---|---|
| 14 Ara | Repo, çözüm ve katmanlar, varlık sınıfları, DbContext, ilk migration |
| 15 Ara | Örnek veri yükleyici, servisler ve özel istisnalar |
| 16 Ara | Giriş ekranı, ana pencere (Ribbon, menü, tema), müşteri ekranları |
| 17 Ara | Hesap ve işlem ekranları, havale, işlem geçmişi |
| 18 Ara | Panel grafikleri, ML.NET modeli, şüpheli işlemler ekranı |
| 19 Ara | Hesap dökümü raporu, Excel aktarımı, personel ve şube ekranları, cilalama |
| 20 Ara | README ve ekran görüntüleri, yazılı rapor taslağı (Word), demo senaryosu, sözlü kontrol notları |
| Sonrası | Zaman kalırsa sohbet asistanı (C) |

## 12. Uygulayıcıya bırakılanlar

- Tema adı, renkler, ikonlar.
- Formların ayrıntılı yerleşimi.
- FastTree parametreleri.
- Örnek veri isimleri (gerçek kişi adı ya da gerçek TCKN kullanılmayacak; TCKN'ler algoritmaya uyan sahte numaralar olacak).

## 13. Uygulayıcının verdiği kararlar (kullanıcı kontrol etsin)

1. Veritabanı SQLite oldu, SQL Server değil, çünkü kurulum gerektirmiyor.
2. Yapay zekâ modeli FastTree ile ikili sınıflandırma. Eğitim verisi sentetik ve bu raporda açıkça yazılacak.
3. Demo kullanıcılarının parolaları README'de duracak.
4. Proje dört katmana bölündü (dört ayrı proje).
5. Repo adı `YMH219-BankaYonetimSistemi` olacak ve diğer ödevler gibi herkese açık olacak.

## 14. Sürüm 1.2 (24 Aralık)

Uygulamayı gerçek bir şubenin işleyişine yaklaştırmak için piyasadaki sistemlere (Oracle Banking Branch, Apache Fineract) bakıldı ve şu parçalar eklendi:

| Parça | Kural |
|---|---|
| İş günü (`IsGunu`) | İşlemler bilgisayarın tarihine değil, bankanın açık iş gününe yazılır. Eski gün kapanmadan para işlemi yapılamaz. İleri tarihe yalnızca örnek veriyle geçilebilir ve ekranda "demo tarihi" yazar. |
| Gün sonu (`GunSonuServisi`) | Adımlar (`IGunSonuAdimi`) sırayla çalışır; biri hata verirse gün açık kalır ve hiçbir hesap değişmez. |
| Vadeli hesap | Faiz, dönem anaparasından hesaplanır ve vade gününde bir kez yatar. Hesaba sonradan para eklenemez. Talimat: yenile ya da vadesize aktar. Stopaj oranları `BankaOranlari` sınıfında durur. |
| Onay (`OnayTalebi`) | Gişenin limiti aşan, şüpheli bulunan ya da puanlanamayan işlemi yönetici onayı bekler. Beklerken bakiye değişmez; onay anında kurallar yeniden denetlenir. |
| Denetim kaydı (`DenetimKaydi`) | Para hareketiyle aynı anda kaydedilir. `BankaDbContext`, değiştirme ve silmeyi reddeder. |

**Eski veritabanı:** ilk sürümde vadeli hesaba sonradan para eklenebiliyordu. Taşıma sırasında böyle hesaplar yönetici incelemesine ayrılır, diğerlerine "vadesize aktar" talimatı yazılır; böylece kimsenin parası sorulmadan yeniden vadeye bağlanmaz.

## 15. Sürüm 2.0 (24 Aralık)

| Parça | Kural |
|---|---|
| Kasa (`KasaOturumu`, `KasaBakiyesi`) | Kişi başına tek açık kasa, üç para birimi. Nakit hareket, hesap hareketiyle aynı veritabanı işleminde yazılır. Sayımda fark varsa açıklama zorunlu. Açık kasa varken gün kapanmaz. |
| İptal (`IptalServisi`) | Yönetici, aynı iş gününde, gerekçeyle. Para harcandıysa ya da kasa kapandıysa iptal edilemez. İptal edilen tutar günlük limitten düşülür. Faiz, kredi ve iptal kayıtları iptal edilemez. |
| Kredi (`Kredi`, `KrediTaksiti`) | Yalnızca bireysel müşteriye ihtiyaç kredisi. Eşit taksit; kuruş farkı son taksitte. Yalnızca tam taksit ödenir. Ödenmeyen taksit gecikmede kalır, gecikme bedeli anaparadan hesaplanır. |
| Puan kartı (`KrediPuanKarti`) | Gelir 20, mevcut taksitler 20, toplam taksit yükü 40, ödeme geçmişi 20 puan. Karar yöneticinindir. |
| Oranlar (`BankaOranlari`) | KKDF ve BSMV %15; azami vade 250.000 TL'ye kadar 36, üstünde 24 ay; gecikme faizi sözleşme faizinin 1,30 katı. |

**Gün sonu sırası:** kasa kontrolü → bekleyen onaylar → kredi taksitleri → vadeler. Taksitler kapanan günün, vadeler açılan günün kaydıdır.

**Neden kredi puanında ikinci bir yapay zekâ modeli yok?** Gerçek geri ödeme verisi olmadan eğitilen model, yalnızca bizim yazdığımız kuralları geri öğrenirdi.

**Yapılmayanlar:** döviz alış-satış, erken ödeme indirimi, kısmi taksit, kart ve ATM.
