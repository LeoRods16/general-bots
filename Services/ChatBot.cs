using System.Globalization;
using System.Text.RegularExpressions;

namespace ShopChatbot.Services;

public interface IChatBot
{
    ChatReply Reply(string message);
}

/// <summary>Keyword-based bot. Stateless: each message is answered on its own.</summary>
public partial class RuleBasedChatBot(IStoreData store) : IChatBot
{
    private static readonly string[] Menu = ["Show deals under 2000", "Track my order", "Return policy"];

    [GeneratedRegex(@"\bORD-?(\d{4})\b", RegexOptions.IgnoreCase)]
    private static partial Regex OrderIdRegex();

    [GeneratedRegex(@"[^\s@,;]+@[^\s@,;]+\.[a-z]{2,}", RegexOptions.IgnoreCase)]
    private static partial Regex EmailRegex();

    [GeneratedRegex(@"\b(?:under|below|less than)\s*(?:rs\.?|inr|₹)?\s*(\d[\d,]*)", RegexOptions.IgnoreCase)]
    private static partial Regex BudgetRegex();

    [GeneratedRegex(@"[a-z]+")]
    private static partial Regex WordRegex();

    public ChatReply Reply(string message)
    {
        var text = message.ToLowerInvariant();
        var words = WordRegex().Matches(text).Select(m => Singular(m.Value)).ToHashSet();

        var orderId = OrderIdRegex().Match(message);
        if (orderId.Success || words.Contains("track") || text.Contains("my order"))
        {
            // Cancel/return questions that mention an order should reach the FAQ instead.
            if (!words.Contains("cancel") && !words.Contains("return") && !words.Contains("refund"))
                return TrackOrder(orderId, EmailRegex().Match(message));
        }

        var faq = store.Faqs.FirstOrDefault(f => f.Keywords.Any(words.Contains));
        if (faq is not null) return new(faq.Answer, Suggestions: Menu);

        var products = SearchProducts(text, words);
        if (products is not null) return products;

        if (words.Overlaps(["hi", "hello", "hey", "namaste"]))
            return new("Hello! I can help you find products, track orders and answer store questions.", Suggestions: Menu);

        if (words.Overlaps(["thank", "thanks", "bye"]))
            return new("You're welcome. Happy shopping!");

        return new("Sorry, I didn't understand that. Try one of these, or type \"agent\" to reach our team.", Suggestions: Menu);
    }

    private ChatReply TrackOrder(Match orderId, Match email)
    {
        if (!orderId.Success || !email.Success)
            return new("To track an order, send the order number and email in one message, e.g. ORD-1001 asha@example.com");

        var order = store.FindOrder($"ORD-{orderId.Groups[1].Value}", email.Value.TrimEnd('.'));
        return order is null
            ? new("I couldn't find an order with that number and email. Please check both and try again.")
            : new($"Order {order.Id}: {order.Status}. {order.Eta}. Total ₹{order.Total:N0}.", Suggestions: Menu);
    }

    private ChatReply? SearchProducts(string text, HashSet<string> words)
    {
        var budget = BudgetRegex().Match(text);
        decimal? max = budget.Success
            ? decimal.Parse(budget.Groups[1].Value.Replace(",", ""), CultureInfo.InvariantCulture)
            : null;

        // Match on category or a word from the product name.
        var matches = store.Products
            .Where(p => words.Contains(Singular(p.Category.ToLowerInvariant())) ||
                        WordRegex().Matches(p.Name.ToLowerInvariant()).Any(m => words.Contains(Singular(m.Value))))
            .ToList();

        var browsing = words.Overlaps(["product", "deal", "show", "buy"]);
        if (matches.Count == 0 && (max is not null || browsing)) matches = [.. store.Products];
        if (matches.Count == 0) return null;

        var results = matches.Where(p => max is null || p.Price <= max)
            .OrderBy(p => p.Stock == 0).ThenBy(p => p.Price).Take(4)
            .Select(p => new ProductCard(p.Id, p.Name, p.Price, p.Stock > 0, p.Url))
            .ToList();

        return results.Count == 0
            ? new("Nothing matches that budget. Try a higher amount.", Suggestions: Menu)
            : new("Here's what I found:", results);
    }

    private static string Singular(string w) =>
        w.Length > 3 && w.EndsWith('s') && !w.EndsWith("ss") ? w[..^1] : w;
}
