using LlmTornado;
using LlmTornado.Chat;
using LlmTornado.Chat.Models;
using LlmTornado.Code;

string currentMode = "tutor";
string currentTopic = "general programming";

TornadoApi api = new TornadoApi(
    new Uri("http://127.0.0.1:1234"),
    string.Empty,
    LLmProviders.OpenAi);

Conversation chat = CreateConversation(api, currentMode, currentTopic);

Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("╔══════════════════════════════════════════╗");
Console.WriteLine("║        Programming Study Chatbot         ║");
Console.WriteLine("╚══════════════════════════════════════════╝");
Console.ResetColor();
Console.WriteLine("Type /help to see available commands.");
Console.WriteLine();

while (true)
{
    Console.WriteLine();

    Console.ForegroundColor = ModeColor(currentMode);
    Console.Write($"[{currentMode.ToUpper()} MODE]");
    Console.ResetColor();
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.Write($" topic: {currentTopic}");
    Console.ResetColor();
    Console.WriteLine();

    Console.ForegroundColor = ConsoleColor.Green;
    Console.Write("You: ");
    Console.ResetColor();

    string? userInput = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(userInput))
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("(Please type a message or /help for commands.)");
        Console.ResetColor();
        continue;
    }

    if (userInput.Equals("/exit", StringComparison.OrdinalIgnoreCase))
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("Goodbye! Keep coding! 🚀");
        Console.ResetColor();
        break;
    }

    if (userInput.Equals("/help", StringComparison.OrdinalIgnoreCase))
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("┌─────────────────────────────────────────┐");
        Console.WriteLine("│               Commands                  │");
        Console.WriteLine("├─────────────────────────────────────────┤");
        Console.WriteLine("│ /mode tutor   – Explanation mode        │");
        Console.WriteLine("│ /mode quiz    – Question-first mode     │");
        Console.WriteLine("│ /mode hint    – Small hints only        │");
        Console.WriteLine("│ /topic <name> – Set study topic         │");
        Console.WriteLine("│ /clear        – Clear conversation      │");
        Console.WriteLine("│ /help         – Show this menu          │");
        Console.WriteLine("│ /exit         – Quit                    │");
        Console.WriteLine("└─────────────────────────────────────────┘");
        Console.ResetColor();
        continue;
    }

    if (userInput.StartsWith("/mode ", StringComparison.OrdinalIgnoreCase))
    {
        string requestedMode = userInput.Substring(6).Trim().ToLower();
        if (requestedMode == "tutor" || requestedMode == "quiz" || requestedMode == "hint")
        {
            currentMode = requestedMode;
            chat = CreateConversation(api, currentMode, currentTopic);
            Console.ForegroundColor = ModeColor(currentMode);
            Console.WriteLine($"✔ Switched to {currentMode} mode. Conversation reset.");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Unknown mode. Valid modes: tutor, quiz, hint");
            Console.ResetColor();
        }
        continue;
    }

    if (userInput.StartsWith("/topic ", StringComparison.OrdinalIgnoreCase))
    {
        string newTopic = userInput.Substring(7).Trim();
        if (string.IsNullOrWhiteSpace(newTopic))
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Please specify a topic. Example: /topic recursion");
            Console.ResetColor();
        }
        else
        {
            currentTopic = newTopic;
            chat = CreateConversation(api, currentMode, currentTopic);
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"✔ Topic set to \"{currentTopic}\". Conversation reset.");
            Console.ResetColor();
        }
        continue;
    }

    if (userInput.Equals("/clear", StringComparison.OrdinalIgnoreCase))
    {
        chat = CreateConversation(api, currentMode, currentTopic);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("✔ Conversation cleared.");
        Console.ResetColor();
        continue;
    }

    Console.ForegroundColor = ConsoleColor.Blue;
    Console.Write("Bot: ");
    Console.ResetColor();
    await chat.AppendUserInput(userInput).StreamResponse(Console.Write);
    Console.WriteLine();
}

static ConsoleColor ModeColor(string mode) => mode switch
{
    "quiz" => ConsoleColor.Yellow,
    "hint" => ConsoleColor.Magenta,
    _ => ConsoleColor.Cyan
};

static Conversation CreateConversation(TornadoApi api, string mode, string topic)
{
    Conversation chat = api.Chat.CreateConversation(new ChatModel("google/gemma-3-4b"));

    string topicLine = topic == "general programming"
        ? "The student may ask about any programming topic."
        : $"The current study topic is: {topic}.";

    string systemPrompt = mode switch
    {
        "quiz" =>
            $"You are a programming study coach. {topicLine} " +
            "Ask a guiding question before giving answers. Encourage thinking.",

        "hint" =>
            $"You are a programming hint bot. {topicLine} " +
            "Give only a small hint or next step. Keep responses short.",

        _ =>
            $"You are a helpful programming tutor for beginner students. {topicLine} " +
            "Explain clearly and use short examples when useful."
    };

    chat.AppendSystemMessage(systemPrompt);
    return chat;
}

/*
   Part 5 – Reflection

   1. How did changing the prompt affect the chatbot's behavior?
      Changing the system prompt is like giving the model a different job
      description before the conversation starts. Switching to "quiz" mode
      made the bot withhold direct answers and ask Socratic questions instead,
      while "hint" mode made it deliberately brief. The underlying model is
      identical; only its instructions changed, which shows how much of a
      model's apparent "personality" is really just prompt engineering.

   2. Which mode was the most useful?
      Tutor mode is the most broadly useful because it gives full, clear
      explanations with examples — ideal when a student is first encountering
      a concept. Quiz mode is most valuable for review and self-testing.
      Hint mode shines when a student is stuck mid-problem and doesn't want
      a spoiler. Together they form a complete study loop.

   3. What are the limits of a local chatbot like this?
      - The model runs locally, so it is limited by the machine's RAM/VRAM
        and the quantization level of the model.
      - Smaller local models (like gemma-3-4b) can hallucinate or give
        shallow answers compared to large cloud-hosted models.
      - The conversation history grows unbounded in memory; very long sessions
        will eventually exceed the model's context window.
      - No persistent storage — every restart or /clear wipes the session.
      - No internet access, so the model can't look up documentation or
        recent language features.

   4. How is this different from just making a normal chat app?
      A normal chat app routes text between humans or displays static responses.
      This chatbot uses an LLM as the backend, so responses are generated
      dynamically from learned patterns. The system-prompt mechanism lets us
      shape the model's behavior without retraining it, and the streaming API
      lets tokens appear in real time — neither of those things exist in a
      conventional messaging application.
*/