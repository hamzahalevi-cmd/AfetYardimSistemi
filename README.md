# Afet Yardım Sistemi

Afet dönemlerinde yardım taleplerini ve kullanılabilir kaynakları tek bir uygulamada kaydetmeye, manuel olarak eşleştirmeye ve şehir bazında kaynak açığını izlemeye yönelik bir ASP.NET Core uygulaması.

## Özellikler

- Şehir, ihtiyaç türü, miktar, aciliyet, açıklama ve durum bilgileriyle yardım talebi oluşturma ve listeleme
- Kaynakları ad, tür, şehir ve miktar bilgileriyle kaydetme ve listeleme
- Talep ve kaynak türü eşleşmesini doğrulayarak manuel dağıtım kaydı oluşturma
- Eşleştirme sırasında talep ve kaynak miktarlarını azaltma, talep durumunu kısmen veya tamamen karşılandı olarak güncelleme
- Toplam ve şehir bazında talep-kaynak karşılaştırması, risk göstergeleri ve olası kaynak aktarım önerileri
- Talepler, kaynaklar veya eşleşmeler değiştiğinde SignalR bildirimiyle risk ekranını yenileme
- Geliştirme ortamında Swagger arayüzü

Eşleştirme akışı yöneticinin yaptığı manuel işlemdir. Otomatik eşleştirme etkin değildir. Risk ekranı kural tabanlı karşılaştırmalar yapar. Toplam açık 500 birimden büyükse `High Risk`, sıfırdan büyükse `Medium Risk`, diğer durumlarda `Safe` gösterilir. Şehir seviyesinde talebin kaynak miktarını aşması riskli durum sayılır. Fazlası bulunan şehirlerden açık görülen şehirlere yaklaşık aktarım miktarları önerilir.

## Teknolojiler

- C# ve ASP.NET Core MVC, hedef framework `.NET 10`
- Entity Framework Core 9 ve Pomelo MySQL provider 9
- MySQL 8
- SignalR
- Bootstrap, jQuery ve jQuery Validation
- Chart.js ile gösterge paneli ve risk grafikleri
- Leaflet ve OpenStreetMap ile şehir risk haritası
- Swashbuckle ile Swagger/OpenAPI

## Mimari ve veri modeli

Uygulama, MVC controller ve Razor view yapısını Entity Framework Core üzerinden MySQL veritabanına bağlar. `AppDbContext` üç ana veri kümesini yönetir.

- `Talep` yardım talebi ve durum bilgilerini tutar.
- `Kaynak` yardım kaynağı, şehir ve kalan miktar bilgilerini tutar.
- `Eslesme` bir talep ile kaynağı, verilen miktar ve tarih bilgisiyle ilişkilendirir.

Şema değişiklikleri `Migrations/` altındadır. `AfetYardimSistemi_Database.sql` MySQL şema dökümü ve örnek kayıtlar içerir.

## Gereksinimler

- .NET 10 SDK
- MySQL 8 sunucusu
- MySQL Workbench veya SQL dosyasını çalıştırabilecek bir MySQL istemcisi

## Yerel kurulum

1. `AfetYardimSistemi/AfetYardimSistemi_Database.sql` dosyasını yeni veya boş bir geliştirme veritabanında MySQL Workbench ile çalıştırın. Dosya mevcut tabloları düşürüp yeniden oluşturabilen `DROP TABLE` ifadeleri içerir. Gerçek veya mevcut veritabanınızda çalıştırmadan önce yedek alın.
2. Depo kökünden bağımlılıkları geri yükleyin ve derleyin.

   ```sh
   dotnet restore AfetYardimSistemi.slnx
   dotnet build AfetYardimSistemi.slnx
   ```

3. Yerel MySQL bağlantısını ve yönetici hesabını .NET User Secrets içinde tanımlayın. Değerleri kendi yerel ortamınıza göre girin.

   ```sh
   cd AfetYardimSistemi
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<LOCAL_CONNECTION_STRING>"
   dotnet user-secrets set "Admin:Username" "YOUR_ADMIN_USERNAME"
   dotnet user-secrets set "Admin:Password" "USE_A_LONG_RANDOM_PASSWORD"
   ```

4. Uygulamayı `http://localhost:5000` adresinde başlatın.

   ```sh
   dotnet run --launch-profile http
   ```

Swagger arayüzü geliştirme ortamında `/swagger` adresinde açılır. Uygulama veritabanı bağlantısı veya yönetici kimlik bilgileri yapılandırılmadığında varsayılan bir parola kullanmaz.

Üretim ortamında aynı ayarlar sırasıyla `ConnectionStrings__DefaultConnection`, `Admin__Username` ve `Admin__Password` ortam değişkenleri üzerinden sağlanmalıdır. Sırları kaynak koda veya `appsettings.json` dosyasına eklemeyin.

## Proje yapısı

```text
.
├── AfetYardimSistemi.slnx
├── AfetYardimSistemi/
│   ├── Controllers/
│   ├── Data/
│   ├── DTOs/
│   ├── Hubs/
│   ├── Migrations/
│   ├── Models/
│   ├── Views/
│   ├── wwwroot/
│   ├── AfetYardimSistemi_Database.sql
│   ├── AfetYardimSistemi.csproj
│   └── appsettings.json
├── .gitignore
└── README.md
```

## Güvenlik notları

- Yönetici kullanıcı adı ve parolası uygulama ayarlarından okunur. Yerel geliştirmede User Secrets, dağıtımda güvenli ortam değişkenleri kullanın.
- Yönetici işlemlerini ve form tabanlı POST isteklerini korumak için oturum kontrolü ve antiforgery doğrulaması kullanılır.
- SQL dökümü yalnızca örnek/geliştirme veritabanında kullanılmalıdır. İçinde yeniden oluşturma amaçlı tablo silme komutları vardır.
- Üretim dağıtımında HTTPS, güçlü yönetici parolası, veritabanı yedekleri ve en az yetkili MySQL hesabı kullanın.

## Test durumu

Depoda ayrı bir otomatik test projesi bulunmuyor.
