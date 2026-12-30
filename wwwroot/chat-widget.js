/* Add to any page: <script src="https://YOUR-CHATBOT-HOST/chat-widget.js" defer></script> */
(() => {
  const api = new URL("/api/chat", document.currentScript.src).href;
  const root = document.body.appendChild(document.createElement("div")).attachShadow({ mode: "open" });
  root.innerHTML = `
  <style>
    * { box-sizing: border-box; font: 14px/1.4 system-ui, sans-serif; }
    button { cursor: pointer; }
    .toggle, .send { background: #2453d6; color: #fff; border: 0; }
    .toggle { position: fixed; right: 20px; bottom: 20px; border-radius: 30px; padding: 14px 20px; z-index: 99999; }
    .panel { position: fixed; right: 20px; bottom: 80px; width: min(360px, calc(100vw - 40px)); height: min(500px, calc(100vh - 110px));
      display: flex; flex-direction: column; background: #fff; color: #1c1c1c; border: 1px solid #ddd; border-radius: 12px;
      box-shadow: 0 8px 30px #0003; z-index: 99999; overflow: hidden; }
    .panel[hidden] { display: none; }
    header { background: #2453d6; color: #fff; padding: 12px 16px; font-weight: 600; }
    .log { flex: 1; overflow-y: auto; padding: 12px; display: flex; flex-direction: column; gap: 8px; }
    .msg { padding: 8px 12px; border-radius: 12px; max-width: 85%; background: #f0f1f4; align-self: flex-start; white-space: pre-wrap; }
    .me { background: #2453d6; color: #fff; align-self: flex-end; }
    .card { display: block; border: 1px solid #ddd; border-radius: 8px; padding: 8px 12px; color: inherit; text-decoration: none; }
    .chips { display: flex; flex-wrap: wrap; gap: 6px; }
    .chips button { background: #fff; color: #2453d6; border: 1px solid #2453d6; border-radius: 16px; padding: 4px 10px; }
    form { display: flex; gap: 8px; padding: 10px; border-top: 1px solid #ddd; }
    input { flex: 1; min-width: 0; padding: 8px; border: 1px solid #ccc; border-radius: 8px; }
    .send { border-radius: 8px; padding: 8px 14px; }
  </style>
  <div class="panel" hidden role="dialog" aria-label="Store assistant">
    <header>Store assistant</header>
    <div class="log" aria-live="polite"></div>
    <form><input maxlength="500" placeholder="Type your question" aria-label="Message"><button class="send">Send</button></form>
  </div>
  <button class="toggle" aria-expanded="false">Chat with us</button>`;

  const $ = s => root.querySelector(s);
  const panel = $(".panel"), log = $(".log"), input = $("input"), toggle = $(".toggle");

  // textContent only, so neither user input nor server data is ever run as HTML.
  const add = (tag, cls, text, parent = log) => {
    const el = parent.appendChild(document.createElement(tag));
    el.className = cls;
    if (text) el.textContent = text;
    log.scrollTop = log.scrollHeight;
    return el;
  };

  const chips = list => {
    const box = add("div", "chips");
    list.forEach(s => add("button", "", s, box).onclick = () => send(s));
    log.scrollTop = log.scrollHeight;
  };

  async function send(message) {
    add("div", "msg me", message);
    try {
      const res = await fetch(api, { method: "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify({ message }) });
      if (res.status === 429) return add("div", "msg", "Too many messages. Please wait a minute.");
      if (!res.ok) throw new Error(res.status);
      const reply = await res.json();
      add("div", "msg", reply.text);
      reply.products?.forEach(p => {
        const card = add("a", "card", `${p.name} · ₹${p.price.toLocaleString("en-IN")}${p.inStock ? "" : " (out of stock)"}`);
        card.href = p.url;
      });
      if (reply.suggestions) chips(reply.suggestions);
    } catch {
      add("div", "msg", "Sorry, I can't connect right now. Please try again.");
    }
  }

  toggle.onclick = () => {
    panel.hidden = !panel.hidden;
    toggle.setAttribute("aria-expanded", !panel.hidden);
    if (!panel.hidden) input.focus();
  };

  $("form").onsubmit = e => {
    e.preventDefault();
    const message = input.value.trim();
    if (!message) return;
    input.value = "";
    send(message);
  };

  add("div", "msg", "Hi! How can I help you today?");
  chips(["Show deals under 2000", "Track my order", "Return policy"]);
})();
