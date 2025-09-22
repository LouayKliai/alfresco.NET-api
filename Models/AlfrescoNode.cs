namespace alfresco_consume.Models
{
    public class AlfrescoNode
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string NodeType { get; set; } // cm:content ou cm:folder
    }
}
