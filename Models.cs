namespace MeridianERP;

public record Product(string Sku, string Name, string Category, int Stock, int ReorderAt, decimal Price, string Supplier = "", string Description = "");
// Bu prototipte her sipariş tek bir ürün ve adet üzerinden ilerliyor.
public record Order(string Id, string Customer, string Date, string Status, decimal Total, string Sku = "", int Quantity = 0);
public record StockMovement(string Date, string Sku, string ProductName, string Action, int Quantity, string Note);

public sealed class StoreData
{
    public List<Product> Products { get; set; } = [];
    public List<Order> Orders { get; set; } = [];
    public List<StockMovement> Movements { get; set; } = [];
}
