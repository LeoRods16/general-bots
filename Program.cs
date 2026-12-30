using System.Threading.RateLimiting;
using ShopChatbot.Services;

var builder = WebApplication.CreateBuilder(args);

// Swap these two registrations to use your real database or an AI model.
builder.Services.AddSingleton<IStoreData, MockStoreData>();
builder.Services.AddSingleton<IChatBot, RuleBasedChatBot>();

var origins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.WithOrigins(origins).WithMethods("POST").WithHeaders("Content-Type")));

builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy("chat", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 30, Window = TimeSpan.FromMinutes(1) }));
});

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseCors();
app.UseRateLimiter();

app.MapPost("/api/chat", (ChatRequest req, IChatBot bot) =>
{
    var message = req.Message?.Trim();
    if (string.IsNullOrEmpty(message) || message.Length > 500)
        return Results.BadRequest(new { error = "Message must be 1-500 characters." });
    return Results.Ok(bot.Reply(message));
}).RequireRateLimiting("chat");

app.Run();
