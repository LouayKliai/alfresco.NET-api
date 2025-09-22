namespace alfresco_consume.Models
{
    public class FolderCreateRequest
    {
        public string Name { get; set; } = string.Empty;
        public string NodeType { get; set; } = "cm:folder";
    }
}
