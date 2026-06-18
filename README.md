# VehicleCompare

VehicleCompare, araçların marka, model, versiyon ve teknik özelliklerine göre karşılaştırılmasını sağlayan ASP.NET Core MVC tabanlı bir demo/CV projesidir.

Bu projede kullanıcılar araçları teknik özelliklerine göre karşılaştırabilir. Admin panel üzerinden araç türleri, markalar, modeller, versiyonlar ve teknik özellik verileri yönetilebilir.

## Proje Amacı

Bu projenin amacı, katmanlı mimari kullanılarak geliştirilen, yönetilebilir ve karşılaştırma mantığına sahip bir araç karşılaştırma sistemi oluşturmaktır.

Proje başlangıçta otomobil karşılaştırma üzerine kurulmuştur. Mimari yapı ileride motosiklet, farklı araç türleri, Excel veri aktarımı, gerçek veri entegrasyonu ve kullanıcı bazlı özellikler eklenebilecek şekilde genişletilebilir tasarlanmıştır.

## Kullanılan Teknolojiler

* ASP.NET Core MVC
* .NET 9
* Entity Framework Core
* SQL Server
* Cookie Authentication
* C#
* LINQ
* HTML
* CSS
* Bootstrap
* Katmanlı Mimari

## Proje Katmanları

Proje katmanlı mimari mantığıyla geliştirilmiştir.

```text
VehicleCompare
├── VehicleCompare.ENTITIES
├── VehicleCompare.CONF
├── VehicleCompare.DAL
├── VehicleCompare.BLL
├── VehicleCompare.COMMON
└── VehicleCompare.MVCUI
```

### VehicleCompare.ENTITIES

Entity sınıflarının bulunduğu katmandır.

Bu katmanda temel model sınıfları, enum yapıları ve ortak entity arayüzleri yer alır.

Örnek entity yapıları:

* VehicleType
* Brand
* VehicleModel
* VehicleVersion
* SpecificationCategory
* SpecificationDefinition
* VehicleSpecificationValue

### VehicleCompare.CONF

Entity Framework Core configuration dosyalarının bulunduğu katmandır.

Tablo isimleri, kolon isimleri, ilişkiler, index yapıları ve kısıtlamalar bu katmanda tanımlanmıştır.

### VehicleCompare.DAL

Veri erişim katmanıdır.

Repository yapısı bu katmanda yer alır. Veritabanı işlemleri doğrudan controller içinde yapılmaz. Bunun yerine repository sınıfları üzerinden yönetilir.

### VehicleCompare.BLL

İş mantığı katmanıdır.

Manager sınıfları bu katmanda bulunur. Veri ekleme, güncelleme, silme ve doğrulama kontrolleri burada yapılır.

### VehicleCompare.MVCUI

Kullanıcı arayüzü katmanıdır.

MVC Controller, ViewModel, View, Admin Area, Login ekranı ve kullanıcıya görünen sayfalar bu katmanda yer alır.

## Temel Özellikler

* Araç türü yönetimi
* Marka yönetimi
* Model yönetimi
* Versiyon yönetimi
* Teknik özellik kategorisi yönetimi
* Teknik özellik tanımı yönetimi
* Araç teknik değer yönetimi
* Araç karşılaştırma ekranı
* Admin panel
* Admin login sistemi
* Cookie tabanlı yetkilendirme
* Modern koyu tema tasarımı
* Soft delete yapısı
* Repository ve Manager mimarisi

## Admin Panel Özellikleri

Admin panel üzerinden sistemdeki temel veriler yönetilebilir.

Admin panelde yer alan temel ekranlar:

* Araç Türleri
* Markalar
* Modeller
* Versiyonlar
* Özellik Kategorileri
* Özellik Tanımları
* Araç Teknik Detay Yönetimi
* Ham Teknik Değer Listesi

Araç teknik detay yönetimi ekranı sayesinde bir araç versiyonu seçilerek o araca ait teknik özellikler tek ekrandan düzenlenebilir.

## Admin Login

Admin panel giriş sistemi Cookie Authentication ile oluşturulmuştur.

Demo giriş bilgileri:

```text
Kullanıcı adı: admin
Şifre: Admin123*
```

Admin olmayan kullanıcılar `/Admin` alanındaki sayfalara erişemez. Çıkış yapıldıktan sonra admin sayfalarına tekrar girilmek istendiğinde sistem yeniden giriş yapılmasını ister.

> Not: Bu bilgiler demo amaçlıdır. Gerçek projelerde kullanıcı bilgileri veritabanında tutulmalı ve şifreler hashlenmiş şekilde saklanmalıdır.

## Karşılaştırma Sistemi

Araç karşılaştırma ekranında iki farklı araç versiyonu seçilerek teknik özellikler karşılaştırılır.

Karşılaştırma mantığı özellik tanımlarında belirlenen davranışa göre çalışır.

Desteklenen karşılaştırma davranışları:

```text
Neutral         → Avantaj hesaplanmaz
HigherIsBetter  → Yüksek değer avantajlıdır
LowerIsBetter   → Düşük değer avantajlıdır
TrueIsBetter    → True / Evet değeri avantajlıdır
```

Örnek:

```text
Beygir Gücü       → HigherIsBetter
Yakıt Tüketimi    → LowerIsBetter
ABS               → TrueIsBetter
Yakıt Türü        → Neutral
```

Bu yapı sayesinde her özellik için ayrı karşılaştırma mantığı tanımlanabilir.

## Veritabanı Yapısı

Proje SQL Server kullanmaktadır.

Varsayılan connection string:

```json
"ConnectionStrings": {
  "MyConnection": "Server=localhost\\SQLEXPRESS;Database=VehicleCompare;Integrated Security=True;TrustServerCertificate=True;"
}
```

Veritabanı Entity Framework Core migration ile oluşturulmuştur.

Migration çalıştırmak için:

```text
Package Manager Console
Default Project: VehicleCompare.DAL
Startup Project: VehicleCompare.MVCUI
Update-Database
```

## Demo Veri Yapısı

Projede örnek olarak otomobil verileri kullanılmıştır.

Örnek markalar:

* Renault
* Toyota
* Honda

Örnek modeller:

* Clio
* Fluence
* Corolla
* Civic

Örnek teknik özellikler:

* Beygir Gücü
* Tork
* Motor Hacmi
* Ortalama Tüketim
* Yakıt Türü
* ABS
* ESP
* Bagaj Hacmi

## Proje Ekranları

Projede bulunan temel ekranlar:

* Ana Sayfa
* Araç Karşılaştırma Sayfası
* Admin Login
* Admin Dashboard
* Marka Yönetimi
* Model Yönetimi
* Versiyon Yönetimi
* Teknik Özellik Yönetimi
* Araç Teknik Detay Yönetimi

## Güvenlik Notları

Bu proje demo/CV amacıyla geliştirilmiştir.

Mevcut durumda admin kullanıcı bilgileri `appsettings.json` içinde tutulmaktadır. Gerçek projelerde aşağıdaki geliştirmeler yapılmalıdır:

* Kullanıcı bilgileri veritabanında tutulmalıdır.
* Şifreler hashlenmiş şekilde saklanmalıdır.
* Rol ve yetki yönetimi genişletilmelidir.
* Admin panel production ortamında daha detaylı güvenlik kontrolleriyle korunmalıdır.
* Hassas bilgiler GitHub üzerinde paylaşılmamalıdır.

## Gelecek Geliştirmeler

Projeye ileride eklenebilecek özellikler:

* Kullanıcı kayıt ve giriş sistemi
* Favori araçlar
* Popüler karşılaştırmalar
* Araç görselleri
* Excel / CSV veri aktarımı
* Gerçek veri kaynağı entegrasyonu
* Motosiklet karşılaştırma desteği
* AI destekli karşılaştırma yorumu
* Kullanım amacına göre öneri sistemi
* Gelişmiş filtreleme ve arama
* API desteği

## Proje Durumu

Proje şu anda çalışan demo/CV projesi seviyesindedir.

Tamamlanan ana başlıklar:

* Katmanlı mimari kurulumu
* Veritabanı yapısı
* Admin CRUD ekranları
* Admin login sistemi
* Araç karşılaştırma sistemi
* Modern arayüz tasarımı
* Demo veri girişi

## Geliştirici Notu

Bu proje, ASP.NET Core MVC, Entity Framework Core, SQL Server, katmanlı mimari, repository pattern, manager yapısı ve temel authentication kullanımını göstermek amacıyla geliştirilmiştir.

Amaç, gerçek hayatta geliştirilebilecek bir araç karşılaştırma platformunun temel altyapısını oluşturmaktır.
