using alfresco_consume.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AlfrescoApi.Services
{
    public class AlfrescoService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public AlfrescoService(string baseUrl, string username, string password)
        {
            _baseUrl = baseUrl.TrimEnd('/');
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromMinutes(30);

            var byteArray = Encoding.ASCII.GetBytes($"{username}:{password}");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
        }

       

        public async Task<List<SiteInfo>> ListSitesAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/alfresco/api/-default-/public/alfresco/versions/1/sites");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            using var document = JsonDocument.Parse(json);

            var sites = new List<SiteInfo>();

            if (document.RootElement.TryGetProperty("list", out var list) &&
                list.TryGetProperty("entries", out var entries))
            {
                foreach (var entry in entries.EnumerateArray())
                {
                    var siteEntry = entry.GetProperty("entry");
                    sites.Add(new SiteInfo
                    {
                        Id = siteEntry.GetProperty("id").GetString(),
                        Title = siteEntry.GetProperty("title").GetString(),
                        Guid = siteEntry.GetProperty("guid").GetString()
                    });
                }
            }

            return sites;
        }

        public async Task<string> CreateSiteAsync(SiteCreateRequest request)
        {
            var url = $"{_baseUrl}/alfresco/api/-default-/public/alfresco/versions/1/sites";
            var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

       

        public async Task<string> CreateFolderAsync(string parentNodeId, FolderCreateRequest request)
        {
            var url = $"{_baseUrl}/alfresco/api/-default-/public/alfresco/versions/1/nodes/{parentNodeId}/children";
            var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> UploadFileAsync(string parentNodeId, IFormFile file)
        {
            var url = $"{_baseUrl}/alfresco/api/-default-/public/alfresco/versions/1/nodes/{parentNodeId}/children";

            using var form = new MultipartFormDataContent();
            using var stream = file.OpenReadStream();
            form.Add(new StreamContent(stream), "filedata", file.FileName);
            form.Add(new StringContent("cm:content"), "nodeType");
            form.Add(new StringContent(file.FileName), "name");

            var response = await _httpClient.PostAsync(url, form);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }





        public async Task<bool> DeleteNodeTagAsync(string nodeId, string tagId)
        {
            // URL de l'API Alfresco pour supprimer le tag
            string url = $"http://localhost:8080/alfresco/api/-default-/public/alfresco/versions/1/nodes/{nodeId}/tags/{tagId}";

            // Auth Basic (admin:admin)
            var authToken = Encoding.ASCII.GetBytes("admin:admin");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", Convert.ToBase64String(authToken));

            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            // Appel HTTP DELETE
            var response = await _httpClient.DeleteAsync(url);

            if (response.IsSuccessStatusCode)
                return true;

            throw new Exception($"Erreur Alfresco API DELETE tag: {response.StatusCode}");
        }


        public async Task<List<AlfrescoTag>> GetNodeTagsAsync(string nodeId, int skipCount = 0, int maxItems = 100)
        {
              string url = $"{_baseUrl}/alfresco/api/-default-/public/alfresco/versions/1/nodes/{nodeId}/tags?skipCount={skipCount}&maxItems={maxItems}";

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                throw new Exception($"Erreur Alfresco API GET node tags: {response.StatusCode}");

            var content = await response.Content.ReadAsStringAsync();
            using var jsonDoc = JsonDocument.Parse(content);
            var root = jsonDoc.RootElement;

            var tags = root.GetProperty("list")
                           .GetProperty("entries")
                           .EnumerateArray()
                           .Select(e => new AlfrescoTag
                           {
                               Id = e.GetProperty("entry").GetProperty("id").GetString(),
                               Name = e.GetProperty("entry").GetProperty("tag").GetString()
                           })
                           .ToList();

            return tags;
        }


        public async Task<string> CreateGlobalTagAsync(string tagName)
        {
            // URL de l'API Alfresco pour créer un tag global
            string url = "http://localhost:8080/alfresco/api/-default-/public/alfresco/versions/1/tags";

            // Auth Basic (admin:admin)
            var authToken = Encoding.ASCII.GetBytes("admin:admin");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", Convert.ToBase64String(authToken));

            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            // Préparer le contenu JSON
            var json = JsonSerializer.Serialize(new { tag = tagName });
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Appel HTTP POST
            var response = await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Erreur Alfresco API POST global tag: {response.StatusCode}");

            var responseContent = await response.Content.ReadAsStringAsync();
            return responseContent; // Retourne la réponse JSON d'Alfresco
        }

        public async Task<List<AlfrescoTag>> GetAllTagsAsync(int skipCount = 0, int maxItems = 100)
        {
            string url = $"http://localhost:8080/alfresco/api/-default-/public/alfresco/versions/1/tags?skipCount={skipCount}&maxItems={maxItems}";

            var authToken = Encoding.ASCII.GetBytes("admin:admin");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", Convert.ToBase64String(authToken));
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                throw new Exception($"Erreur Alfresco API GET tags: {response.StatusCode}");

            var content = await response.Content.ReadAsStringAsync();
            using var jsonDoc = JsonDocument.Parse(content);
            var root = jsonDoc.RootElement;

            var tags = root.GetProperty("list")
                           .GetProperty("entries")
                           .EnumerateArray()
                           .Select(e => new AlfrescoTag
                           {
                               Id = e.GetProperty("entry").GetProperty("id").GetString(),
                               Name = e.GetProperty("entry").GetProperty("tag").GetString()
                           })
                           .ToList();

            return tags;
        }

        public async Task<string> AddNodeTagAsync(string nodeId, string tagName)
        {
            // URL de l'API Alfresco pour ajouter un tag
            string url = $"http://localhost:8080/alfresco/api/-default-/public/alfresco/versions/1/nodes/{nodeId}/tags";

            // Auth Basic (admin:admin)
            var authToken = Encoding.ASCII.GetBytes("admin:admin");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", Convert.ToBase64String(authToken));

            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            // Préparer le contenu JSON
            var json = JsonSerializer.Serialize(new { tag = tagName });
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Appel HTTP POST
            var response = await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Erreur Alfresco API POST tag: {response.StatusCode}");

            var responseContent = await response.Content.ReadAsStringAsync();
            return responseContent; // Retourne la réponse JSON d'Alfresco
        }

        public async Task<bool> DeleteGlobalTagAsync(string tagId)
        {
            // URL de l'API Alfresco pour supprimer un tag global
            string url = $"http://localhost:8080/alfresco/api/-default-/public/alfresco/versions/1/tags/{tagId}";

            // Auth Basic (admin:admin)
            var authToken = Encoding.ASCII.GetBytes("admin:admin");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", Convert.ToBase64String(authToken));

            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            // Appel HTTP DELETE
            var response = await _httpClient.DeleteAsync(url);

            if (response.IsSuccessStatusCode)
                return true;

            throw new Exception($"Erreur Alfresco API DELETE global tag: {response.StatusCode}");
        }
        
        public async Task<List<AlfrescoNode>> SearchNodesByTermAsync(string term, int skipCount = 0, int maxItems = 100)
        {
            string url = $"http://localhost:8080/alfresco/api/-default-/public/alfresco/versions/1/queries/nodes?term={Uri.EscapeDataString(term)}&skipCount={skipCount}&maxItems={maxItems}";

            var authToken = Encoding.ASCII.GetBytes("admin:admin");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", Convert.ToBase64String(authToken));
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Erreur Alfresco API /queries/nodes: {response.StatusCode}");

            var content = await response.Content.ReadAsStringAsync();
            using var jsonDoc = JsonDocument.Parse(content);
            var root = jsonDoc.RootElement;

            var nodes = root.GetProperty("list")
                            .GetProperty("entries")
                            .EnumerateArray()
                            .Select(e => new AlfrescoNode
                            {
                                Id = e.GetProperty("entry").GetProperty("id").GetString(),
                                Name = e.GetProperty("entry").GetProperty("name").GetString(),
                                NodeType = e.GetProperty("entry").GetProperty("nodeType").GetString()
                            })
                            .ToList();

            return nodes;
        }

        // Méthode pour récupérer les métadonnées du fichier
        //public async Task<FileMetadata> GetFileMetadataAsync(string nodeId)
        //{
        //    var url = $"{_baseUrl}/alfresco/api/-default-/public/alfresco/versions/1/nodes/{nodeId}";
        //    var response = await _httpClient.GetAsync(url);

        //    if (!response.IsSuccessStatusCode)
        //    {
        //        throw new HttpRequestException($"Erreur lors de la récupération des métadonnées: {response.StatusCode}");
        //    }

        //    var json = await response.Content.ReadAsStringAsync();
        //    using var doc = JsonDocument.Parse(json);
        //    var entry = doc.RootElement.GetProperty("entry");

        //    var metadata = new FileMetadata
        //    {
        //        Id = entry.GetProperty("id").GetString(),
        //        Name = entry.GetProperty("name").GetString(),
        //        NodeType = entry.GetProperty("nodeType").GetString(),
        //        Size = entry.TryGetProperty("content", out var content) ?
        //               content.GetProperty("sizeInBytes").GetInt64() : 0,
        //        CreatedAt = entry.GetProperty("createdAt").GetDateTime(),
        //        ModifiedAt = entry.GetProperty("modifiedAt").GetDateTime(),
        //        MimeType = "application/octet-stream" // Valeur par défaut
        //    };

        //    // Récupérer le MIME type si disponible
        //    if (entry.TryGetProperty("content", out var contentElement) &&
        //        contentElement.TryGetProperty("mimeType", out var mimeType))
        //    {
        //        metadata.MimeType = mimeType.GetString();
        //    }

        //    return metadata;
        //}

        // Nouvelle méthode de téléchargement avec métadonnées (remplace l'ancienne)
        // Méthode 1: Télécharger le fichier avec métadonnées
        public async Task<FileDownloadResult> DownloadFileWithMetadataAsync(string nodeId)
        {
            // Récupérer les métadonnées d'abord
            var metadataUrl = $"{_baseUrl}/alfresco/api/-default-/public/alfresco/versions/1/nodes/{nodeId}";
            var metadataResponse = await _httpClient.GetAsync(metadataUrl);

            if (!metadataResponse.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Erreur métadonnées: {metadataResponse.StatusCode}");
            }

            var metadataJson = await metadataResponse.Content.ReadAsStringAsync();
            using var jsonDoc = JsonDocument.Parse(metadataJson);
            var entry = jsonDoc.RootElement.GetProperty("entry");

            var fileName = entry.GetProperty("name").GetString();
            var mimeType = "application/octet-stream";

            if (entry.TryGetProperty("content", out var content) &&
                content.TryGetProperty("mimeType", out var mimeTypeElement))
            {
                mimeType = mimeTypeElement.GetString();
            }

            // Télécharger le contenu
            var contentUrl = $"{_baseUrl}/alfresco/api/-default-/public/alfresco/versions/1/nodes/{nodeId}/content";
            var contentResponse = await _httpClient.GetAsync(contentUrl);

            if (!contentResponse.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Erreur contenu: {contentResponse.StatusCode}");
            }

            return new FileDownloadResult
            {
                ContentStream = await contentResponse.Content.ReadAsStreamAsync(),
                FileName = fileName,
                MimeType = mimeType,
                ContentLength = contentResponse.Content.Headers.ContentLength ?? 0
            };
        }

        public async Task<FileMetadata> GetFileMetadataAsync(string nodeId)
        {
            var url = $"{_baseUrl}/alfresco/api/-default-/public/alfresco/versions/1/nodes/{nodeId}";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Erreur: {response.StatusCode}");
            }

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var entry = doc.RootElement.GetProperty("entry");

            var metadata = new FileMetadata
            {
                Id = entry.GetProperty("id").GetString(),
                Name = entry.GetProperty("name").GetString(),
                NodeType = entry.GetProperty("nodeType").GetString(),
                MimeType = "application/octet-stream",
                Size = 0,
                CreatedAt = entry.GetProperty("createdAt").GetDateTime(),
                ModifiedAt = entry.GetProperty("modifiedAt").GetDateTime()
            };

            if (entry.TryGetProperty("content", out var content))
            {
                if (content.TryGetProperty("mimeType", out var mimeType))
                {
                    metadata.MimeType = mimeType.GetString();
                }
                if (content.TryGetProperty("sizeInBytes", out var size))
                {
                    metadata.Size = size.GetInt64();
                }
            }

            return metadata;
        }


        public async Task<JsonElement> GetNodeDetailsAsync(string nodeId)
        {
            var url = $"{_baseUrl}/alfresco/api/-default-/public/alfresco/versions/1/nodes/{nodeId}";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<JsonElement>(json);
        }

        public async Task<JsonElement> UpdateNodeAsync(string nodeId, object updateData)
        {
            var url = $"{_baseUrl}/alfresco/api/-default-/public/alfresco/versions/1/nodes/{nodeId}";

            var jsonContent = JsonSerializer.Serialize(updateData, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            });

            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync(url, content);
            response.EnsureSuccessStatusCode();

            var resultJson = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<JsonElement>(resultJson);
        }

    }
}