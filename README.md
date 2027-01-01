# Kanvas Kütüphane

Kitap, üye ve ödünç işlemlerini yöneten web uygulaması. ASP.NET Core MVC (.NET 10), Entity Framework Core ve SQLite ile yazılmıştır.

## Özellikler

- Kitap ve üye kayıtları, Türkçe harflere duyarlı arama ve süzme
- Ödünç verme ve iade: stok kendiliğinden güncellenir, stokta olmayan kitap verilemez
- Geciken iadelerin takibi ve hatırlatma e-postası
- Raporlar: geciken iadeler, ödünçteki kitaplar, envanter, üye listesi, popüler kitaplar, üye geçmişi (çoğu Excel'e aktarılabilir)
- Üyeler için "Ödünçlerim" sayfası

## Roller

| İşlem | Ziyaretçi | Üye | Kütüphaneci | Admin |
|---|:-:|:-:|:-:|:-:|
| Kitapları görme | ✅ | ✅ | ✅ | ✅ |
| Kendi ödünçlerini görme | | ✅ | ✅ | ✅ |
| Kitap, üye ve ödünç ekleme, düzenleme, iade alma | | | ✅ | ✅ |
| Raporlar ve hatırlatma | | | ✅ | ✅ |
| Silme | | | | ✅ |
| Kullanıcı rollerini yönetme | | | | ✅ |

Kayıt olan herkes "Üye" rolüyle başlar. Ödünçlerini görebilmesi için personelin **Üyeler > Düzenle > Bağlı Kullanıcı Hesabı** alanından hesabı üye kaydına bağlaması gerekir.

## Çalıştırma

[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) gerekir.

```
dotnet run --project KanvasKutuphane.Web
```

Uygulama http://localhost:5000 adresinde açılır. Veritabanı (`KanvasKutuphane.Web/library.db`) yoksa oluşturulur, varsa yeni sürüme yükseltilir.

Geliştirme ortamında, veritabanında hiç Admin yoksa `admin@kutuphane.com` hesabı `KanvasKutuphane.Web/appsettings.Development.json` dosyasındaki parolayla açılır. Girişten sonra sağ üst menüdeki **Şifre Değiştir** ile parolayı değiştirin.

### Eski sürümden geçiş

1. Uygulamayı kapatıp `library.db` dosyasını yedekleyin. Yükseltme ilk açılışta kendiliğinden yapılır.
2. Admin hâlâ eski varsayılan parolayı kullanıyorsa değiştirin.
3. Stok sayılarını kontrol edin; eski sürümdeki bir hata bazı stokları artırmış olabilir.

## Ayarlar

`appsettings.json` ya da ortam değişkeniyle verilir. Parolaları dosyaya değil, ortam değişkenine yazın.

| Ortam değişkeni | Açıklama |
|---|---|
| `ConnectionStrings__DefaultConnection` | Veritabanı; varsayılan `Data Source=library.db` |
| `AdminUser__Email`, `AdminUser__Password` | İlk Admin hesabı. Yalnızca veritabanında hiç Admin yoksa kullanılır. |
| `EmailSettings__SmtpServer`, `__SmtpPort`, `__EnableSsl` | E-posta sunucusu; varsayılan port 587, SSL açık |
| `EmailSettings__SmtpUser`, `__SmtpPass`, `__FromAddress` | E-posta hesabı ve gönderen adresi |

E-posta ayarları boşsa hatırlatma gönderilmez ve ekranda uyarı çıkar; diğer her şey çalışır.

## Docker

```
docker build -t kanvas-kutuphane .
docker run -p 8080:8080 -v kutuphane-veri:/data -e AdminUser__Password=<güçlü-parola> kanvas-kutuphane
```

Uygulama http://localhost:8080 adresinde açılır; veritabanı `kutuphane-veri` biriminde kalır. Bu imaj henüz derlenip denenmedi. İnternete açarken önüne HTTPS sağlayan bir ters vekil sunucu koyun.

## Testler

```
dotnet test
```

Testler her push'ta ve pull request'te GitHub Actions ile Linux ve Windows üzerinde de çalışır.

## Proje yapısı

| Proje | İçerik |
|---|---|
| `KanvasKutuphane.Entities` | Varlıklar, roller, iş kuralı hatası |
| `KanvasKutuphane.DataAccess` | EF Core context, migration'lar, repository'ler |
| `KanvasKutuphane.Business` | İş kuralları, e-posta, Excel |
| `KanvasKutuphane.Web` | Controller'lar, görünümler, başlangıç ayarları |
| `KanvasKutuphane.Tests` | Servis, migration ve web testleri |

Tespit edilen hatalar, çözümleri ve bilinen sınırlar: [YOL_HARITASI.md](YOL_HARITASI.md)

## Lisans

Bu projenin kodu [MIT lisansıyla](LICENSE) sunulur.

Excel çıktısını üreten EPPlus bu lisansın kapsamında değildir: ticari olmayan kullanım lisansıyla çalışır, ticari kullanım için ayrıca lisans gerekir.
