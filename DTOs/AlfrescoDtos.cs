namespace AlfrescoConsumer.Dtos
{
    public class AlfrescoNodeList
    {
        public ListWrapper list { get; set; }
    }

    public class ListWrapper
    {
        public Pagination pagination { get; set; }
        public List<EntryWrapper> entries { get; set; }
    }

    public class Pagination
    {
        public int count { get; set; }
        public bool hasMoreItems { get; set; }
        public int totalItems { get; set; }
        public int skipCount { get; set; }
        public int maxItems { get; set; }
    }

    public class EntryWrapper
    {
        public NodeEntry entry { get; set; }
    }

    public class NodeEntry
    {
        public string id { get; set; }
        public string name { get; set; }
        public string nodeType { get; set; }
        public bool isFolder { get; set; }
        public bool isFile { get; set; }
        public string parentId { get; set; }
    }
}
