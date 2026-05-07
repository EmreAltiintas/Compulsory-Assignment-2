using System.Text;
using System.Text.Json;

namespace AI_Research_Agent
{
    // The purpose of this class is to fetch research papers from OpenAlex, then forward them to our Python backend for ranking and summarisation
    public class ResearchAgent
    {
        private readonly HttpClient _httpClient;
        private readonly OpenAlexTool _tool = new();

        public ResearchAgent(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> Run(string userQuery, Constraints constraints = null)
        {
            var papers = await _tool.Search(userQuery, constraints);

            if (papers == null || !papers.Any())
                return "No papers found";

            // Apply constraint filters then send the top 15 by citation count for the agent to rank
            var filtered = papers.AsEnumerable();

            if (constraints != null)
            {
                if (constraints.MinYear.HasValue)
                    filtered = filtered.Where(p => p.Year >= constraints.MinYear.Value);
                if (constraints.MaxYear.HasValue)
                    filtered = filtered.Where(p => p.Year <= constraints.MaxYear.Value);
                if (constraints.MinCitations.HasValue)
                    filtered = filtered.Where(p => p.Citations >= constraints.MinCitations.Value);
            }

            var topPapers = filtered
                .OrderByDescending(p => p.Citations)
                .Take(15)
                .ToList();

            if (!topPapers.Any())
                return "No papers found matching the given constraints";

            var payload = new
            {
                query = userQuery,
                constraints = constraints,
                papers = topPapers.Select(p => new
                {
                    title = p.Title,
                    year = p.Year,
                    citations = p.Citations,
                    authors = p.Authors,
                    url = p.Url
                }).ToList()
            };

            var json = JsonSerializer.Serialize(payload);

            try
            {
                var response = await _httpClient.PostAsync(
                    "http://localhost:8000/research",
                    new StringContent(json, Encoding.UTF8, "application/json")
                );

                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync();
            }
            catch (HttpRequestException ex)
            {
                return $"Failed to contact research service: {ex.Message}";
            }
        }
    }
}