using System.Text.Json;

namespace MeridianERP;

/// <summary>Local JSON persistence and first-run sample data for Meridian ERP.</summary>
public sealed class DataStore
{
    private readonly string path = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "MeridianERP-TR", "veriler.json");

    public StoreData Load()
    {
        try
        {
            if (File.Exists(path))
            {
                var existing = JsonSerializer.Deserialize<StoreData>(File.ReadAllText(path));
                if (existing is not null)
                {
                    // Eski kayıt dosyalarında tedarikçi ve açıklama alanları henüz yoktu.
                    existing.Products = existing.Products.Select(p => p with { Supplier = p.Supplier ?? "", Description = p.Description ?? "" }).ToList();
                    existing.Movements ??= [];
                    return existing;
                }
            }
        }
        catch (JsonException) { }
        catch (IOException) { }
        return CreateSampleData();
    }

    public void Save(StoreData data)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var tempPath = path + ".tmp";
        // Yazma yarıda kesilirse asıl dosya bozulmasın; tamamlanınca tek seferde değiştir.
        File.WriteAllText(tempPath, JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true }));
        File.Move(tempPath, path, true);
    }

    private static StoreData CreateSampleData()
    {
        // İlk açılışta boş ekran yerine küçük bir mağaza örneğiyle başlıyoruz.
        var products = new List<Product>
        {
            new("MR-1042", "Kablosuz Fare", "Aksesuarlar", 34, 12, 799m, "Tekno Tedarik"),
            new("MR-1043", "Mekanik Klavye", "Aksesuarlar", 8, 10, 2899m, "Tekno Tedarik"),
            new("MR-1044", "7’si 1 Arada USB-C Çoklayıcı", "Adaptörler", 21, 8, 1599m, "Bağlantı A.Ş."),
            new("MR-1045", "27” QHD Monitör", "Ekranlar", 5, 6, 10499m, "Görüntü Teknoloji"),
            new("MR-1046", "Dizüstü Bilgisayar Standı", "Aksesuarlar", 42, 12, 1249m, "Tekno Tedarik"),
            new("MR-1047", "1080p Pro Web Kamerası", "Kameralar", 11, 8, 2399m, "Görüntü Teknoloji"),
            new("MR-1048", "Masa Mikrofonu", "Ses Sistemleri", 3, 6, 3899m, "Ses Deposu")
        };
        var now = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
        return new StoreData
        {
            Products = products,
            Orders =
            [
                new("#SIP-2408", "Kuzey Stüdyo", "Bugün, 10:42", "Hazırlanıyor", 6890m),
                new("#SIP-2407", "Parlak Tasarım", "Bugün, 09:18", "Kargolandı", 4285m),
                new("#SIP-2406", "Form Stüdyo", "Dün", "Teslim Edildi", 1290m),
                new("#SIP-2405", "Mavi Laboratuvar", "Dün", "Hazırlanıyor", 9570m),
                new("#SIP-2404", "Kâğıt ve Çam", "30 Kas 2026", "Kargolandı", 2480m),
                new("#SIP-2403", "Saha Tasarım", "29 Kas 2026", "Teslim Edildi", 1785m)
            ],
            Movements = products.Select(p => new StockMovement(now, p.Sku, p.Name, "Açılış stoğu", p.Stock, "İlk kurulum verisi")).ToList()
        };
    }
}
