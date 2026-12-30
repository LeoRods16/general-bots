namespace ShopChatbot.Services;

public record ChatRequest(string? Message);
public record ProductCard(int Id, string Name, decimal Price, bool InStock, string Url);
public record ChatReply(string Text, IReadOnlyList<ProductCard>? Products = null, IReadOnlyList<string>? Suggestions = null);

public record Product(int Id, string Name, string Category, decimal Price, int Stock, string Url);
public record Order(string Id, string Email, string Status, string Eta, decimal Total);
public record Faq(string Topic, string[] Keywords, string Answer);
