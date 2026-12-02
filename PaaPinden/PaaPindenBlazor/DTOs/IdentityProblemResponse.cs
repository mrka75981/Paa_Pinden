namespace PaaPindenBlazor.DTOs
{
    public class IdentityProblemResponse
    {
        public string? Title { get; set; }
        public Dictionary<string, string[]>? Errors { get; set; }
    }
}
