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

---
**Mehmet Furkan Akyar** — 240541056
