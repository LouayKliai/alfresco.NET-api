namespace alfresco_consume.Models
{
    public class UpdateNodeRequest
    {
        public string Name { get; set; }
        public Dictionary<string, object> Properties { get; set; }
        public List<string> AspectNames { get; set; }
    }
}
