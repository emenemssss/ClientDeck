const drawer = document.querySelector("#concierge-drawer");
const form = document.querySelector("#concierge-form");
const thread = document.querySelector("#concierge-thread");
const question = document.querySelector("#concierge-question");
const status = document.querySelector("#concierge-status");
const send = form.querySelector("button[type=submit]");

document.querySelector("#concierge-open").addEventListener("click", () => drawer.showModal());

function addMessage(author, text) {
    const message = document.createElement("div");
    message.className = "concierge-message";

    const label = document.createElement("strong");
    label.textContent = author;
    const body = document.createElement("p");
    body.textContent = text;
    message.append(label, body);
    thread.append(message);
    thread.scrollTop = thread.scrollHeight;
}

form.addEventListener("submit", async event => {
    event.preventDefault();
    const text = question.value.trim();
    if (!text || send.disabled) {
        return;
    }

    const data = new FormData(form);
    data.set("question", text);
    addMessage("You", text);
    question.value = "";
    send.disabled = true;
    status.textContent = "Waiting for a reply…";

    try {
        const response = await fetch(form.action, {
            method: "POST",
            body: data,
            headers: { Accept: "application/json" }
        });
        if (response.redirected || !response.headers.get("content-type")?.includes("application/json")) {
            throw new Error("Concierge response unavailable");
        }

        const result = await response.json();
        addMessage("Concierge", result.message);
    } catch {
        addMessage("Concierge", "A reply couldn’t be loaded. Try again or contact support using the email below.");
        if (!question.value) {
            question.value = text;
        }
    } finally {
        send.disabled = false;
        status.textContent = "";
    }
});
