# Meridian ERP

Stok, sipariş ve tedarikçi takibi için C# ve Windows Forms ile geliştirilmiş Türkçe masaüstü ERP prototipi. HTML veya harici NuGet paketi kullanmaz.

## Modüller

- **Genel Bakış:** ciro, sipariş ve kritik stok özeti
- **Stoklar:** ürün kartları, kategori, tedarikçi, fiyat, minimum stok ve açıklama
- **Siparişler:** sipariş oluşturma, durum güncelleme ve sipariş sırasında otomatik stok düşümü
- **Stok hareketleri:** ürün giriş/çıkışları, sipariş çıkışları ve iptal iadeleri için hareket defteri

Veriler `%LOCALAPPDATA%\MeridianERP-TR\veriler.json` dosyasına yazılır. İlk çalıştırmada örnek ürün ve sipariş verileri oluşturulur.

## Proje yapısı

- `Program.cs` — uygulama başlangıcı ve ana Windows Forms arayüzü
- `Models.cs` — ürün, sipariş ve stok hareketi veri modelleri
- `DataStore.cs` — örnek veriler ve atomik yerel JSON kayıt işlemleri

## Çalıştırma

Visual Studio ile `MeridianERP.sln` dosyasını açın veya .NET 10 SDK ile çalıştırın:

```powershell
dotnet run --project MeridianERP.csproj
```

Tek dosyalı, kendi .NET çalışma zamanını içeren Windows x64 uygulaması `publish/MeridianERP.exe` konumundadır.

## Yayınlama

```powershell
dotnet publish MeridianERP.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
```
