using AI_Research_Agent;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// Entry point of the application
// The console app collects user input, runs the research pipeline, and prints the result to the user

var agent = new ResearchAgent(new HttpClient());

while (true)
{
    Console.Write("Enter your query: ");
    var query = Console.ReadLine() ?? "";

    Console.Write("Min year: ");
    var minYearInput = Console.ReadLine();

    Console.Write("Max year: ");
    var maxYearInput = Console.ReadLine();

    Console.Write("Min citations: ");
    var minCitationsInput = Console.ReadLine();

    var constraints = new Constraints
    {
        MinYear = int.TryParse(minYearInput, out var yMin) ? yMin : null,
        MaxYear = int.TryParse(maxYearInput, out var yMax) ? yMax : null,
        MinCitations = int.TryParse(minCitationsInput, out var c) ? c : null
    };

    var raw = await agent.Run(query, constraints);

    if (raw is "No papers found" or "No relevant papers found")
    {
        Console.WriteLine(raw);
        continue;
    }

    if (raw.StartsWith("Failed to contact research service:"))
    {
        Console.WriteLine($"[Server Error] {raw}");
        continue;
    }

    string cleaned = raw;

    if (!string.IsNullOrEmpty(cleaned) &&
        cleaned.StartsWith("\"") &&
        cleaned.EndsWith("\""))
    {
        cleaned = JsonConvert.DeserializeObject<string>(cleaned);
    }

    JObject data;
    try
    {
        data = JObject.Parse(cleaned);
    }
    catch (Exception ex)
    {
        Console.WriteLine("[JSON PARSE ERROR]");
        Console.WriteLine(ex.Message);
        Console.WriteLine("\nRAW OUTPUT:");
        Console.WriteLine(raw);
        continue;
    }

    Console.WriteLine();
    Console.WriteLine("RESEARCH RESULT");

    Console.WriteLine($"Title     : {data["title"] ?? "N/A"}");
    Console.WriteLine($"Authors   : {data["authors"] ?? "N/A"}");
    Console.WriteLine($"Year      : {data["year"] ?? "0"}");
    Console.WriteLine($"Citations : {data["citations"] ?? "0"}");
    Console.WriteLine($"URL       : {data["url"] ?? "N/A"}");

    Console.WriteLine();
    Console.WriteLine("AI Generated Summary:");

    Console.WriteLine(data["summary"] ?? "No summary available");

    Console.WriteLine();
}
