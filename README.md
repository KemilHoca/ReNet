<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/logo/renet-stacked-dark.svg">
    <img src="docs/logo/renet-stacked-light.svg" alt="ReNet logosu" width="180">
  </picture>
</p>

# ReNet

İnternet kafedeki salonları, bilgisayarları, müşterileri, kiralamaları ve ödemeleri tek ekrandan yöneten web uygulaması. Bilgisayarlar gerçek değildir: her biri, bağlı olduğu salonun localhost portunda açılan Windows 11 benzeri bir simülasyon ekranıdır.

## İçindekiler

1. [Kullanılan teknolojiler](#1-kullanılan-teknolojiler)
2. [Özellikler](#2-özellikler)
3. [Mimari](#3-mimari)
4. [Klasör yapısı](#4-klasör-yapısı)
5. [Gereksinimler](#5-gereksinimler)
6. [Supabase kurulumu](#6-supabase-kurulumu)
7. [SQL dosyalarını çalıştırma](#7-sql-dosyalarını-çalıştırma)
8. [Uygulamayı çalıştırma](#8-uygulamayı-çalıştırma)
9. [İlk giriş ve şifre değiştirme](#9-ilk-giriş-ve-şifre-değiştirme)
10. [Salon portları nasıl yönetilir?](#10-salon-portları-nasıl-yönetilir)
11. [Testler](#11-testler)
12. [Örnek kullanım senaryosu](#12-örnek-kullanım-senaryosu)
13. [Bilinen sınırlamalar](#13-bilinen-sınırlamalar)

## 1. Kullanılan teknolojiler

| Katman | Teknoloji |
| --- | --- |
| Frontend | React, TypeScript, Vite, React Router, CSS, fetch |
| Backend | ASP.NET Core Web API (.NET 10), Npgsql, Swagger (Swashbuckle) |
| Veritabanı | PostgreSQL (Supabase) |
| Test | xUnit ve gerçek HTTP istekleri gönderen bir Node.js betiği |

## 2. Özellikler

- Yönetici girişi, ilk girişte zorunlu şifre değişikliği
- Salon ekleme, düzenleme, silme; her salon için gerçekten açılan ayrı bir port
- Bilgisayar yönetimi, tekli ve toplu fiyat değişikliği, salonlar arası taşıma, sürükle-bırak sıralama
- Müşteri kaydı, arama, mükerrer kayıt uyarısı, kiralama ve borç geçmişi
- Kiralama: başlatma, duraklatma, devam ettirme, kilitleme, yeniden başlatma, sonlandırma, ücretsiz iptal
- Saniye hassasiyetinde ücret; ekranda her tamamlanan dakikada güncellenen anlık tutar
- Nakit, kart veya borç kaydı; borçları tek tek ya da topluca kapatma
- Günlük, haftalık, aylık ve tarih aralığına göre raporlar
- Açık ve koyu tema

## 3. Mimari

```text
Yönetim paneli  http://localhost:5173 ─┐
Oyun Salonu     http://localhost:5201 ─┤
Çalışma Salonu  http://localhost:5202 ─┼─► Backend API http://localhost:5050 ─► PostgreSQL (Supabase)
VIP Salonu      http://localhost:5203 ─┘
```

- React veritabanına bağlanmaz; yalnızca API'yi çağırır.
- Süre ve ücret yalnızca Backend'de hesaplanır. Tarayıcıdaki sayaç, sunucudan gelen süreyi ekranda ilerletir.
- Backend akışı: `Controller` isteği alır → `Service` iş kuralını uygular → `Repository` SQL çalıştırır.
- Bilgisayarın durumu ayrıca saklanmaz, açık kiralamasından anlaşılır. Böylece iki bilgi birbiriyle çelişemez.
- Bir bilgisayarda veya müşteride ikinci açık kiralamayı PostgreSQL'deki kısmi benzersiz indeksler de engeller.

**Ücret formülü:** `saatlik ücret × kullanılan saniye ÷ 3600`. Örnek: 60 TL/saat × 630 saniye ÷ 3600 = 10,50 TL. Saatlik ücret kiralama başlarken kayda kopyalanır; sonraki fiyat değişikliği süren kiralamayı etkilemez.

**API adresleri:** Her adres, istek türü ile yaptığı işin adıyla biter. Böylece adres tek başına okunduğunda da ne yaptığı anlaşılır.

| İstek | Yaptığı iş |
| --- | --- |
| `GET /api/rentals/getRentals` | Kiralama geçmişini listeler |
| `GET /api/rentals/{id}/getLive` | Kiralamanın anlık süresini ve ücretini verir |
| `POST /api/rentals/{id}/postLock` | Bilgisayarı kilitler |
| `PUT /api/computers/{id}/putMove` | Bilgisayarı başka salona taşır |
| `DELETE /api/customers/{id}/deleteCustomer` | Müşteriyi siler |

Bütün adresler ve açıklamaları http://localhost:5050/swagger sayfasındadır.

## 4. Klasör yapısı

```text
backend/
  ReNet.Api/
    Controllers/    API uç noktaları
    Services/       İş kuralları, ücret hesabı, salon portları
    Repositories/   SQL sorguları
    Models/ DTOs/   Veri sınıfları
    Middleware/     Hata yönetimi ve istek kaynağı denetimi
    Database/       01_schema.sql, 02_seed.sql
  ReNet.Tests/   xUnit testleri
frontend/src/
  api/          Backend istekleri
  components/   Ortak arayüz parçaları
  hooks/        Oturum, tema, sayaç ve kiralama akışı
  layouts/      Menülü sayfa düzeni
  pages/        Sayfalar
  simulation/   Sanal bilgisayar ekranı
  styles/       Tasarım değişkenleri ve CSS
  types/ utils/ Tipler ve yardımcı fonksiyonlar
docs/logo/      Logo dosyaları (açık ve koyu zemin için)
docs/sunum/     Proje sunumu (PowerPoint)
scripts/
  api-test.mjs  Çalışan API'yi sınayan betik
```

## 5. Gereksinimler

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org) 22 veya üzeri
- Bir [Supabase](https://supabase.com) projesi

## 6. Supabase kurulumu

1. Supabase panelinde bir proje oluşturun ve veritabanı şifresini saklayın. Şifrede yalnızca harf ve rakam kullanın; `;` ve tırnak gibi işaretler aşağıdaki komutu bozabilir.
2. Projede **Connect** düğmesine basın, **Direct (Connection string)** bölümünde **Session pooler** yöntemini seçin. Bu yöntem IPv4 ağlarda da çalışır. Port `5432`, veritabanı adı `postgres` olmalıdır; ekranda farklıysa komutta da değiştirin.
3. Proje klasöründe aşağıdaki komutu çalıştırın. Sırayla host, kullanıcı adı ve şifre sorar. Host ile kullanıcı adını **ekrandan kopyalayın**, tahmin etmeyin; her projede farklıdır.

```powershell
$h = Read-Host "Host"; $u = Read-Host "Kullanici adi"; $p = Read-Host "Veritabani sifresi"; dotnet user-secrets set "ConnectionStrings:Default" "Host=$h;Port=5432;Database=postgres;Username=$u;Password=$p;SSL Mode=Require" --project backend/ReNet.Api
```

Bilgi .NET User Secrets içinde, proje klasörünün dışında saklanır ve GitHub'a gitmez. Bağlantı bilgisini `appsettings.json` veya frontend dosyalarına yazmayın.

## 7. SQL dosyalarını çalıştırma

```powershell
dotnet run --project backend/ReNet.Api -- --init-db
```

Bu komut sırasıyla `01_schema.sql` (tablolar) ve `02_seed.sql` (3 salon, 10 bilgisayar, örnek müşteriler) dosyalarını çalıştırır. Yeniden çalıştırmak kayıtları çoğaltmaz.

İsterseniz iki dosyayı aynı sırayla Supabase **SQL Editor** ekranında da çalıştırabilirsiniz.

## 8. Uygulamayı çalıştırma

Önce frontend'i derleyin. Salon portları bu derlenmiş dosyaları yayınlar:

```powershell
npm --prefix frontend install
```

```powershell
npm --prefix frontend run build
```

Backend'i bir terminalde başlatın:

```powershell
dotnet run --project backend/ReNet.Api
```

Yönetim panelini ikinci bir terminalde başlatın:

```powershell
npm --prefix frontend run dev
```

Uygulama açıkken iki terminal de açık kalmalıdır. Durdurmak için her birinde `Ctrl+C` tuşlarına basın.

| Adres | İçerik |
| --- | --- |
| http://localhost:5173 | Yönetim paneli |
| http://localhost:5050/swagger | Swagger |
| http://localhost:5201, 5202, 5203 | Salonlar |

> Frontend kodunu değiştirdiğinizde yönetim paneli hemen güncellenir, salon ekranları ise yeni bir `npm run build` ister. Geliştirme sırasında `npm --prefix frontend run watch` bunu kendiliğinden yapar.

## 9. İlk giriş ve şifre değiştirme

- Kullanıcı adı: `admin`
- İlk şifre: `Admin123!`

Bu şifre yalnızca kurulum içindir. İlk girişte en az 8 karakterli yeni bir şifre belirlemeden hiçbir sayfa açılmaz. Şifre veritabanında açık metin olarak değil, özeti (hash) alınarak saklanır. Daha sonra **Ayarlar** sayfasından değiştirilebilir.

## 10. Salon portları nasıl yönetilir?

- Backend açılırken kayıtlı her salon için bir port dinlemeye başlar (`SalonPortHostManager`).
- Yeni salon eklendiğinde port hemen açılır; adres değişirse eski port kapanır, salon silinirse portu da kapanır. Backend'i yeniden başlatmak gerekmez.
- Port başka bir programda veya salonda kullanılıyorsa kayıt yapılmaz, nedeni ekranda gösterilir.
- Backend açılırken bir port doluysa **Salonlar** sayfasında uyarı ve **Portu aç** düğmesi görünür; diğer salonlar çalışmaya devam eder.
- Bilgisayar adresi salondan üretilir: `http://localhost:{salon portu}/computer/{id}`. Bilgisayar başka salona taşınınca adresi de değişir.

## 11. Testler

Süre ve ücret hesabı dahil birim testleri:

```powershell
dotnet test backend/ReNet.sln
```

Frontend tip denetimi ve derleme:

```powershell
npm --prefix frontend run build
```

Çalışan API'nin uçtan uca testi (giriş, portlar, eş zamanlı istekler, ödeme, borç, rapor):

```powershell
node scripts/api-test.mjs YONETICI_SIFRESI
```

> Bu betik veritabanına test kayıtları ekler. Gerçek verilerin olduğu veritabanında çalıştırmayın.

## 12. Örnek kullanım senaryosu

1. Yönetim paneline girin. Genel Bakış'ta 3 salon ve 10 bilgisayar görünür.
2. Oyun Salonu'ndaki **Atlas-01** kartında ekran simgesine basın. Bilgisayar 5201 portunda, yeni sekmede ve kapalı olarak açılır.
3. Panele dönüp **Kiralama başlat** düğmesine basın, **Yeni müşteri ekle** ile bir müşteri oluşturun ve kiralamayı başlatın.
4. Simülasyon sekmesi kendiliğinden masaüstüne geçer. Kilitleme, yeniden başlatma ve duraklatmayı deneyin.
5. **Kapat ve hesabı al** düğmesine basın. Kesin tutar saniyesine kadar hesaplanır.
6. Nakit, kart veya borç seçip kaydedin. Bilgisayar kapanır.
7. Kaydı **Müşteriler → Geçmiş**, **Ödemeler** ve **Raporlar** sayfalarında görün.

## 13. Bilinen sınırlamalar

- Uygulama tek bilgisayarda çalışmak üzere tasarlandı. Portlar yalnızca `localhost` üzerinden açılır, ağdaki başka cihazlardan erişilemez.
- Veritabanı bulutta olduğu için internet bağlantısı gerekir. Supabase'in ücretsiz planı uzun süre kullanılmayan projeleri duraklatabilir; bu durumda projeyi Supabase panelinden yeniden başlatın.
- Tek yönetici hesabı vardır; "şifremi unuttum" akışı yoktur.
- Kısmi ödeme, iade ve tahsilat silme yoktur.
- Kiralama, Backend kapalıyken de sürüyor sayılır; süre başlangıç zamanından hesaplanır.
- Tema tercihi tarayıcıda, her adres (port) için ayrı saklanır.
- Raporlardaki günler Türkiye saatine göre ayrılır.
- Simülasyondaki uygulama simgeleri temsilidir, program açmaz.
