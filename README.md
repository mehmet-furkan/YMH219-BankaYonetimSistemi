# Banka Yönetim Sistemi

YMH219 Nesne Tabanlı Programlama dersi dönem projesi. Bir banka şubesinde çalışan personelin kullandığı masaüstü uygulaması.

> Proje geliştirme aşamasında. Tasarım: [docs/tasarim.md](docs/tasarim.md)

## Teknolojiler
- C# / .NET 10, Windows Forms
- DevExpress WinForms bileşenleri
- SQLite + Entity Framework Core
- ML.NET (şüpheli işlem tespiti)
- xUnit (birim testleri)

## Proje yapısı
```
src/BankaYonetim.Entities   → varlık sınıfları, alan kuralları, doğrulama
src/BankaYonetim.Data       → DbContext, repository, migration'lar
src/BankaYonetim.Business   → servisler ve yapay zekâ
src/BankaYonetim.UI         → WinForms + DevExpress arayüzü
tests/BankaYonetim.Tests    → birim testleri
```

## Yapay zekâ kullanımı
Bu projede yapay zekâ iki ayrı şekilde yer alıyor:

1. **Uygulamanın özelliği olarak:** ML.NET ile eğitilen bir sınıflandırma modeli her para işlemine 0–100 arası bir risk puanı verir ve olağan dışı işlemleri "şüpheli" olarak işaretler. Model uygulamanın içinde çalışır, internet gerektirmez. Eğitim verisi gerçek banka verisi değildir; örnek veri yükleyicinin ürettiği sentetik veridir. Çapraz doğrulamada (modelin hiç görmediği müşterilerle) şüpheli işlemlerin yaklaşık %68'i yakalandı, "şüpheli" uyarılarının yaklaşık %96'sı doğru çıktı; bu oranlar yalnızca sentetik veri için geçerlidir.
2. **Geliştirme aracı olarak:** Kodun yazımında, birim testlerinde ve belgelerde Anthropic'in **Claude Code** yapay zekâ asistanından yararlanıldı. Konu, kapsam, ekranlar ve tasarım kararları öğrenci tarafından belirlendi; üretilen kod derlenip testlerle denetlendi. Ayrıntılar yazılı raporda yer alıyor.

---
**Mehmet Furkan Akyar** — 240541056
