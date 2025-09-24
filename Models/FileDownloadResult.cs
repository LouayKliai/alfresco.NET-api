namespace alfresco_consume.Models
{
    public class FileDownloadResult
    {
        public Stream ContentStream { get; set; }
        public string FileName { get; set; }
        public string MimeType { get; set; }
        public long ContentLength { get; set; }
    }
}
