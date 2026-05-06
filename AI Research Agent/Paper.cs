namespace AI_Research_Agent
{
    // Data model representing a single academic paper returned from OpenAlex
    public class Paper
    {
        public string Title { get; set; } = "";
        public int Year { get; set; }
        public int Citations { get; set; }
        public string Url { get; set; } = "";
        public string Authors { get; set; } = "";
    }
}
