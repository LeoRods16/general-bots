using System.Text.Json;

namespace ShopChatbot.Services;

public interface IStoreData
{
    IReadOnlyList<Product> Products { get; }
    IReadOnlyList<Faq> Faqs { get; }
    Order? FindOrder(string orderId, string email);
}

public class MockStoreData : IStoreData
{
    private readonly List<Order> _orders;
    public IReadOnlyList<Product> Products { get; }
    public IReadOnlyList<Faq> Faqs { get; }

    public MockStoreData(IWebHostEnvironment env)
    {
        T Load<T>(string file) => JsonSerializer.Deserialize<T>(
            File.ReadAllText(Path.Combine(env.ContentRootPath, "Data", file)),
            JsonSerializerOptions.Web)!;

        Products = Load<List<Product>>("products.json");
        Faqs = Load<List<Faq>>("faqs.json");
        _orders = Load<List<Order>>("orders.json");
    }

    // Order number AND email must both match, so order numbers can't be guessed.
    public Order? FindOrder(string orderId, string email) => _orders.FirstOrDefault(o =>
        o.Id.Equals(orderId, StringComparison.OrdinalIgnoreCase) &&
        o.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
}
