using alfresco_consume.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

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

            var byteArray = Encoding.ASCII.GetBytes($"{username}:{password}");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
        }

        public async Task<string> ListSitesAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/alfresco/api/-default-/public/alfresco/versions/1/sites");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> CreateSiteAsync(SiteCreateRequest request)
        {
            var url = $"{_baseUrl}/alfresco/api/-default-/public/alfresco/versions/1/sites";
            var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> ListChildrenAsync(string nodeId)
        {
            var url = $"{_baseUrl}/alfresco/api/-default-/public/alfresco/versions/1/nodes/{nodeId}/children";
            var response = await _httpClient.GetAsync(url);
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

    
        public async Task<Stream> DownloadFileAsync(string nodeId)
        {
            var url = $"{_baseUrl}/alfresco/api/-default-/public/alfresco/versions/1/nodes/{nodeId}/content";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStreamAsync();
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


        public async Task<List<AlfrescoTag>> GetNodeTagsAsync(string nodeId)
        {
            string url = $"http://localhost:8080/alfresco/api/-default-/public/alfresco/versions/1/nodes/{nodeId}/tags?skipCount=0&maxItems=100";

            var authToken = Encoding.ASCII.GetBytes("admin:admin");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", Convert.ToBase64String(authToken));
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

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


    }
}
