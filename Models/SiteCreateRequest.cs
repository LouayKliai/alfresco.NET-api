namespace alfresco_consume.Models
{
    public class SiteCreateRequest
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Visibility { get; set; } = "PRIVATE"; // PUBLIC, PRIVATE, MODERATED
    }
}
