# Yol Haritası: Hata Tespiti ve Düzeltme Planı

İnceleme tarihi: 1 Ocak 2027. İncelenen sürüm: `c154bfe` (ilk commit).

**Kanıt** sütunu: **Denendi** = eski sürüm, veritabanının kopyasıyla çalıştırılıp hata gözlendi. **Kod** = kod okunarak tespit edildi.

**Önem**: 🔴 kritik (özellik çalışmıyor, veri bozuluyor ya da sızıyor) · 🟠 yüksek · 🟡 orta

## Alınan kararlar

| Konu | Karar |
|---|---|
| Kütüphaneci rolü | Kitap, üye ve ödünç ekler, düzenler, iade alır. Silme ve kullanıcı yönetimi yalnızca Admin'de. |
| Üye ve ödünç listeleri | Yalnızca personel (Admin, Kütüphaneci) görür. Kitap listesi herkese açık. |
| Üye hesapları | Personel, hesabı üye kaydına bağlar; üye "Ödünçlerim" sayfasında yalnızca kendi ödünçlerini görür. |

## Faz 1: Çalıştırılabilirlik

| # | Önem | Sorun | Kanıt | Çözüm | Durum |
|---|---|---|---|---|---|
| 1.1 | 🔴 | Uygulama açılmıyor: .NET 9 hedefleniyor, bilgisayarda ASP.NET Core 9 yok. .NET 9'un desteği de Kasım 2026'da bitti. | Denendi | .NET 10 LTS'e geçiş | ✅ |
| 1.2 | 🔴 | Boş veritabanında açılışta çöküyor (`no such table: AspNetRoles`); migration hiç uygulanmıyor. | Denendi | Açılışta `Migrate` | ✅ |
| 1.3 | 🟠 | `DueDate` modelde boş olabilir, veritabanında olamaz; model ile migration uyumsuz. | Kod | `DueDate` zorunlu | ✅ |
| 1.4 | 🟠 | Adres koda gömülü (`localhost:5000`); Docker'da dışarıdan erişilemez. | Kod | `launchSettings.json` ve ortam değişkeni | ✅ |
| 1.5 | 🟠 | Dockerfile çalışmaz: `dotnet` komutuna `.csproj` veriliyor, kopyalanan klasör diğer projeleri içermiyor, preview imajları kullanılıyor. | Kod | Baştan yazım | 🟨 yazıldı, denenmedi |
| 1.6 | 🟠 | Bağımlılıklarda yüksek önemde iki bilinen açık: `SQLitePCLRaw 2.1.10`, `System.Formats.Asn1 7.0.0`. | Denendi | Paket güncelleme | ✅ |
| 1.7 | 🟡 | Bağlantı dizesi yoksa uygulama sessizce geçici, boş bir veritabanı açıyor. | Denendi | Açık hata mesajı | ✅ |

## Faz 2: Mimari

| # | Önem | Sorun | Kanıt | Çözüm | Durum |
|---|---|---|---|---|---|
| 2.1 | 🟠 | Her repository kendi `SaveChanges` çağrısını yapıyor; `UnitOfWork` işlevsiz. Ödünç kaydı ile stok ayrı ayrı yazılıyor, biri başarısız olunca veri bozuluyor. | Denendi | Repository kaydetmez, servis tek seferde `SaveAsync` çağırır | ✅ |
| 2.2 | 🟠 | Stok ve iade kuralları controller içinde. | Kod | Kurallar `BorrowingManager`'a | ✅ |
| 2.3 | 🟠 | `.Result` / `.Wait()` ile senkron bekleme; yük altında iş parçacığı tükenir. | Kod | Uçtan uca `async` | ✅ |
| 2.4 | 🟠 | Raporlarda hata olunca **uydurma örnek veri** gösteriliyor; `catch` blokları gerçek hatayı gizliyor. | Kod | Sahte veri ve boş `catch` kaldırılır | ✅ |
| 2.5 | 🟡 | Raporlar tüm tabloyu belleğe çekiyor, satır başına ek sorgu atıyor (N+1). Ana sayfa 5 kitap için tüm kitapları okuyor. | Kod | Sorgular veritabanında | ✅ |
| 2.6 | 🟡 | Ölü kod: aynı adlı ikişer ViewModel, karşılığı olmayan 3 rapor görünümü, `_LoginPartial`, kullanılmayan `UserService`/`UserRepository`, SQL'e çevrilemeyen `GetTopBorrowedBooksAsync`. | Kod | Silinir | ✅ |
| 2.7 | 🟡 | Gecikme hesabı 6 ayrı yerde, 2 farklı eşikle (3/7 gün ve 14/30 gün). | Kod | Tek yerde, ekrandaki politikaya göre (14/30) | ✅ |

## Faz 3: İş kuralları

| # | Önem | Sorun | Kanıt | Çözüm | Durum |
|---|---|---|---|---|---|
| 3.1 | 🔴 | İade alınamıyor: düzenleme formu 500 veriyor. Üstelik her denemede stok 1 artıyor. | Denendi | İade işlemi yeniden yazılır | ✅ |
| 3.2 | 🔴 | "İade edildi" düğmeleri sahte: mesaj gösterip sayfayı yeniliyor, kayıt değişmiyor. | Kod | Gerçek iade işlemi | ✅ |
| 3.3 | 🔴 | Kitap, üye ve ödünç silme ekranlarının üçü de 404 veriyor. | Denendi | Form adresleri düzeltilir | ✅ |
| 3.4 | 🔴 | Stokta olmayan kitap ödünç verilebiliyor. | Denendi | Stok kontrolü, eşzamanlı işlem koruması | ✅ |
| 3.5 | 🔴 | Yeni üye her zaman "Pasif" ve katılım tarihi 01.01.0001; düzeltecek alan yok. | Denendi | Varsayılanlar ve form alanları; eski kayıtlar etkinleştirilir | ✅ |
| 3.6 | 🟠 | Üye düzenlenince durum ve katılım tarihi sıfırlanıyor. | Kod | Yalnızca formdaki alanlar güncellenir | ✅ |
| 3.7 | 🟠 | Aktif ödüncü olan üye/kitap silinince ödünç kayıtları da siliniyor. | Denendi | Ödünç kaydı varsa silme engellenir | ✅ |
| 3.8 | 🟠 | Aktif ödünç silinince kitap stoğa dönmüyor. | Denendi | Stok iade edilir | ✅ |
| 3.9 | 🟠 | Telefon alanı 11 haneli numaranın son hanesini siliyor. | Kod | Hatalı biçimlendirme kaldırılır | ✅ |
| 3.10 | 🟠 | "Diğer" seçilince özel tür girilemiyor. | Kod | Önerili metin alanı | ✅ |
| 3.11 | 🟠 | Kütüphaneci rolü atanamıyor, atansa da işlem yapamıyor. | Denendi | Kullanıcı yönetimi sayfası, yetkiler | ✅ |
| 3.12 | 🟡 | "Ödünç Ver" bağlantısındaki kitap/üye formda seçili gelmiyor; listede yalnızca ad var, stoksuz kitap ve pasif üye de çıkıyor. | Denendi | Ön seçim ve filtre | ✅ |
| 3.13 | 🟡 | Hatırlatma e-postası sahte: "gönderildi" diyor ama göndermiyor. | Kod | Gerçek gönderim; ayar yoksa açık uyarı | ✅ |
| 3.14 | 🟡 | "Dışa Aktar" düğmeleri "yakında eklenecek" diyor; Excel servisi hazır. | Kod | Düğmeler bağlanır | ✅ |
| 3.15 | 🟡 | Aynı e-postayla birden çok üye açılabiliyor. | Denendi | Kayıtta kontrol | ✅ |
| 3.16 | 🟡 | Üye hesabı ile üye kaydı arasında bağ yok. | Kod | Hesap bağlama ve "Ödünçlerim" | ✅ |

## Faz 4: Güvenlik

| # | Önem | Sorun | Kanıt | Çözüm | Durum |
|---|---|---|---|---|---|
| 4.1 | 🔴 | Üyelerin e-posta, telefon ve ödünç kayıtları giriş yapmadan görülüyor. | Denendi | Yalnızca personel | ✅ |
| 4.2 | 🔴 | Ekleme/düzenleme/silme istekleri CSRF koruması olmadan kabul ediliyor. | Denendi | Tüm POST isteklerinde doğrulama | ✅ |
| 4.3 | 🔴 | Admin parolası kaynak kodda ve her ortamda aynı; değiştirecek ekran yok. | Kod | Ayardan okunur; parola değiştirme sayfası | ✅ |
| 4.4 | 🟠 | Depolanan XSS: üye ve kitap adı `onclick` içine yazılıyor. | Kod | Satır içi betik kaldırılır | ✅ |
| 4.5 | 🟠 | Parola denemesi sınırsız. | Kod | 5 hatada geçici kilit | ✅ |
| 4.6 | 🟠 | Formdan gönderilen her alan varlığa yazılıyor (overposting). | Kod | Yalnızca izinli alanlar | ✅ |
| 4.7 | 🟡 | SMTP bilgileri kodda sabit. | Kod | Ayardan okunur | ✅ |
| 4.8 | 🟡 | Kayıt sayfası "büyük/küçük harf ve rakam yeter" diyor, sunucu ayrıca özel karakter istiyor ve İngilizce hata veriyor. | Denendi | Tek parola kuralı, tek Türkçe mesaj | ✅ |

## Faz 5: Arayüz

| # | Önem | Sorun | Kanıt | Çözüm | Durum |
|---|---|---|---|---|---|
| 5.1 | 🔴 | Form hatalı gönderilince düğme "İşleniyor..." olarak kilitleniyor. | Kod | Yalnızca geçerli gönderimde kilitlenir | ✅ |
| 5.2 | 🟠 | Yanlış parolada hata mesajı görünmüyor; girişten sonra istenen sayfaya dönülmüyor. | Denendi | Hata özeti ve `ReturnUrl` | ✅ |
| 5.3 | 🟠 | Giriş, düzenleme ve silme sayfaları stilsiz: Tailwind sınıfları var, Tailwind yok. | Kod | Bootstrap | ✅ |
| 5.4 | 🟠 | Kayıt sayfasında jQuery 404; parola göster ve güç göstergesi çalışmıyor, şartlar kutusu denetlenmiyor. | Denendi | Ortak betikler, sunucu denetimi | ✅ |
| 5.5 | 🟠 | Hata sayfası yok (`/Home/Error` 404); görünüm `??` ifadesini metin olarak basıyor. | Denendi | Hata ve 404 sayfası | ✅ |
| 5.6 | 🟠 | Üç rapor sayfası veri göstermiyor; olmayan "Yayın Yılı" bilgisini vaat ediyor. | Kod | Gerçek tablolar | ✅ |
| 5.7 | 🟠 | Başarı/hata mesajları (`TempData`) hiç gösterilmiyor. | Kod | Ortak bildirim alanı | ✅ |
| 5.8 | 🟠 | Satırlar 50 ms arayla beliriyor: 1000 kitapta son satır 50 saniye görünmez. | Kod | Animasyon kaldırılır | ✅ |
| 5.9 | 🟡 | Arama Türkçe "İ/I" harflerinde eşleşmiyor; "Bilim" filtresi "Bilim Kurgu"yu da getiriyor. | Kod | Türkçe küçük harf, tam eşleşme | ✅ |
| 5.10 | 🟡 | Menüde raporlar yok; yetkisiz kullanıcıya açamayacağı bağlantılar gösteriliyor. | Kod | Role göre menü | ✅ |
| 5.11 | 🟡 | Sarı/açık mavi zeminde beyaz yazı okunmuyor; simge düğmelerinin erişilebilir adı yok; ücretsiz sürümde olmayan simgeler var. | Kod | Kontrast, `aria-label`, simge düzeltmesi | ✅ |
| 5.12 | 🟡 | Doğrulama mesajlarının bir kısmı İngilizce; tarih biçimi sunucuya bağlı. | Kod | `tr-TR` ve Türkçe mesajlar | ✅ |
| 5.13 | 🟠 | Form doğrulama betiğinin CDN adresi 404 veriyor; tarayıcıda doğrulama hiç çalışmamış. Düzeltme sonrası tarayıcı denetiminde bulundu. | Denendi | Doğru adres ve Türkçe mesaj dosyası | ✅ |

## Faz 6: Test ve belge

| # | Önem | Sorun | Kanıt | Çözüm | Durum |
|---|---|---|---|---|---|
| 6.1 | 🟠 | Testlerin proje dosyası yok, olmayan sınıflara başvuruyor; hiç çalışmamış. | Kod | Test projesi: servis ve web testleri | ✅ |
| 6.2 | 🟡 | README tek satır. | Kod | Kurulum, roller, ayarlar, Docker | ✅ |

## Doğrulama (1 Ocak 2027)

**Durum**: ✅ düzeltildi · 🟨 düzeltildi ama denenmedi

- Otomatik testler: 59/59 geçti (servis, migration, Excel ve web istekleri).
- Mevcut veritabanının kopyasıyla tarayıcıda denendi: giriş, listeler, arama, form doğrulama, ödünç verme, iade, raporlar, Excel, kayıt, hesap bağlama, "Ödünçlerim" ve mobil genişlik.
- Hatırlatma e-postası yerel bir deneme SMTP sunucusuna gönderildi; gerçek bir e-posta sağlayıcısıyla denenmedi.
- Yayın çıktısı, boş veritabanıyla `Production` ortamında açıldı.
- NuGet paketlerinde bilinen güvenlik açığı bulunmadı.
- **Denenmedi**: Docker imajı (inceleme sırasında Docker çalışmıyordu).

## Bilinen sınırlar

- Listelerde sayfalama yok; binlerce kayıtta sayfalar ağırlaşır.
- Bootstrap, Font Awesome ve jQuery CDN'den yüklenir; internet yoksa görünüm ve form denetimi eksik kalır.
- Kayıtta e-posta doğrulaması yapılmaz. Bu yüzden hesabı üyeye bağlamadan önce kişinin kimliği doğrulanmalıdır.
- EPPlus ticari olmayan kullanım lisansıyla çalışır; ticari kullanımda lisans almak ya da kitaplığı değiştirmek gerekir.
- Eski sürümdeki iade hatası (3.1) stoğu her denemede artırdığı için eski stok sayıları yanlış olabilir; raftaki kopyalarla karşılaştırın.
