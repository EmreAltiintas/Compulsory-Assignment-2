using Newtonsoft.Json.Linq;

namespace AI_Research_Agent
{
    public class OpenAlexTool
    {
        private readonly HttpClient _http = new();

        // Query the OpenAlex API and return a list of matching academic papers
        public async Task<List<Paper>> Search(string query, Constraints constraints = null)
        {
            var encoded = Uri.EscapeDataString(query);
            var url = $"https://api.openalex.org/works?search={encoded}&per-page=50";

            // Push year/citation constraints into the API query so only relevant papers are fetched
            var filters = new List<string>();
            if (constraints?.MinYear.HasValue == true && constraints?.MaxYear.HasValue == true)
                filters.Add($"publication_year:{constraints.MinYear.Value}-{constraints.MaxYear.Value}");
            else if (constraints?.MinYear.HasValue == true)
                filters.Add($"publication_year:>{constraints.MinYear.Value - 1}");
            else if (constraints?.MaxYear.HasValue == true)
                filters.Add($"publication_year:<{constraints.MaxYear.Value + 1}");

            if (constraints?.MinCitations.HasValue == true)
                filters.Add($"cited_by_count:>{constraints.MinCitations.Value - 1}");

            if (filters.Count > 0)
                url += "&filter=" + string.Join(",", filters);

            var json = await _http.GetStringAsync(url);
            var obj = JObject.Parse(json);

            var results = new List<Paper>();

            var items = obj["results"] as JArray;

            if (items == null || !items.Any())
                return results;

            foreach (var item in items)
            {
                var authors = item["authorships"]?
                    .Select(a => a["author"]?["display_name"]?.ToString())
                    .Where(name => !string.IsNullOrWhiteSpace(name))
                    .ToList() ?? new List<string>();

                results.Add(new Paper
                {
                    Title = item["title"]?.ToString() ?? "Unknown title",
                    Year = (int?)item["publication_year"] ?? 0,
                    Citations = (int?)item["cited_by_count"] ?? 0,
                    Url = item["open_access"]?["oa_url"]?.ToString()
                          ?? item["id"]?.ToString()
                          ?? "",
                    Authors = string.Join(", ", authors)
                });
            }

            return results;
        }
    }
}