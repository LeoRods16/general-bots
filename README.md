# Store chatbot

## Run
Needs the .NET 10 SDK.

    dotnet run --urls http://localhost:5080

Open http://localhost:5080

## Add to your site
1. Put your site's origin (e.g. https://shop.example.com) in `AllowedOrigins` in appsettings.json.
2. Add before `</body>`:  `<script src="https://YOUR-CHATBOT-HOST/chat-widget.js" defer></script>`
3. Product links are `/products/{id}`; change `url` in Data/products.json to match your site.

If your site sends a Content-Security-Policy, allow the chatbot host in script-src and connect-src, and allow the widget's inline style.

## Mock orders
ORD-1001 asha@example.com, ORD-1002 ravi@example.com, ORD-1003 meera@example.com

## Before going live
- Replace `MockStoreData` with your database or store API (`IStoreData`).
- Replace the mock policy text in Data/faqs.json with your real policies.
- Check order ownership against your signed-in user. Order number plus email is only for the demo.
- Behind a reverse proxy, configure forwarded headers so rate limiting sees real client IPs.

## Limits
Keyword matching, English only, no memory between messages. For natural conversation, implement `IChatBot` with an AI model.
