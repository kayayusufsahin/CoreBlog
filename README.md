# CoreBlog

ASP.NET Core 9 ile geliştirilmiş, çok katmanlı blog platformu: yazar paneli, yönetim paneli, SignalR ile gerçek zamanlı sohbet ve ayrı bir REST API projesi.

![.NET 9](https://img.shields.io/badge/.NET-9.0-512BD4) ![EF Core 9](https://img.shields.io/badge/EF%20Core-9.0-512BD4) ![SQL Server](https://img.shields.io/badge/SQL%20Server-2019-CC2927)

> **In English:** A layered blog platform built with ASP.NET Core 9 MVC, EF Core, FluentValidation and SignalR, plus a separate REST API project.

## Özellikler

- **Blog:** arama, kategori filtresi, sayfalama, yorum, bülten aboneliği, iletişim formu
- **Yazar paneli:** blog ekleme ve düzenleme, profil yönetimi
- **Yönetim paneli:** blog, kategori, yazar, yorum, mesaj ve abone yönetimi
- **Sohbet (SignalR):** özel mesaj ve genel oda, çevrimiçi durumu, "yazıyor" göstergesi, okundu bilgisi
- **REST API:** `BlogApidemo` projesi, Swagger arayüzü ile

## Mimari

```
entity            Varlık sınıfları
dataacseslayer    EF Core context, migration'lar, generic repository
bussineslayer     İş kuralları, FluentValidation doğrulamaları
WebApplication1   MVC arayüzü, SignalR hub, view component'ler
BlogApidemo       Bağımsız REST API
```

Güvenlik tarafında: sayfalar varsayılan olarak giriş ister, formlarda anti-forgery doğrulaması vardır, şifreler hash'lenerek saklanır.

## Çalıştırma

Gereken: .NET 9 SDK ve SQL Server.

1. `WebApplication1/appsettings.json` içindeki `DefaultConnection` değerini kendi sunucuna göre düzenle.
2. Projeyi başlat:

   ```
   dotnet run --project WebApplication1 --launch-profile WebApplication1
   ```

Veritabanı ilk açılışta migration'larla oluşur. Development ortamında örnek kullanıcılar eklenir; yönetici bilgileri `appsettings.Development.json` içindeki `SeedAdmin` bölümündedir. Canlıya almadan önce değiştir.

"REST API (Çalışanlar)" sayfası için `BlogApidemo` projesini de çalıştır.

## Üçüncü taraf bileşenler

- Blog arayüzü ve hata sayfası şablonu: [W3Layouts](http://w3layouts.com), CC BY 3.0
- Yazar paneli şablonu: Purple Admin, BootstrapDash, MIT (`wwwroot/writer/LICENSE`)

## Geliştirici

Yusuf Şahin Kaya · [github.com/kayayusufsahin](https://github.com/kayayusufsahin)
