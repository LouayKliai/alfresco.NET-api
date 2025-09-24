using alfresco_consume.Models;
using AlfrescoApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace alfresco_consume.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlfrescoController : ControllerBase
    {
        private readonly AlfrescoService _alfrescoService;

        public AlfrescoController(AlfrescoService alfrescoService)
        {
            _alfrescoService = alfrescoService;
        }

        [HttpGet("sites")]
        public async Task<IActionResult> GetSites()
        {
            var result = await _alfrescoService.ListSitesAsync();
            return Ok(result);
        }

        [HttpPost("sites")]
        public async Task<IActionResult> CreateSite([FromBody] SiteCreateRequest request)
        {
            var result = await _alfrescoService.CreateSiteAsync(request);
            return Ok(result);
        }



        [HttpPost("nodes/{parentNodeId}/folder")]
        public async Task<IActionResult> CreateFolder(string parentNodeId, [FromBody] FolderCreateRequest request)
        {
            var result = await _alfrescoService.CreateFolderAsync(parentNodeId, request);
            return Ok(result);
        }

        [HttpPost("nodes/{parentNodeId}/upload")]
        public async Task<IActionResult> UploadFile(string parentNodeId, IFormFile file)
        {
            var result = await _alfrescoService.UploadFileAsync(parentNodeId, file);
            return Ok(result);
        }

        [HttpGet("tags")]
        public async Task<IActionResult> GetAllTags()
        {
            try
            {
                var tags = await _alfrescoService.GetAllTagsAsync();
                return Ok(tags);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("nodes/{nodeId}/tags")]
        public async Task<IActionResult> GetNodeTags(string nodeId)
        {
            try
            {
                var tags = await _alfrescoService.GetNodeTagsAsync(nodeId);
                return Ok(tags);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        [HttpDelete("nodes/{nodeId}/tags/{tagId}")]
        public async Task<IActionResult> DeleteNodeTag(string nodeId, string tagId)
        {
            try
            {
                var result = await _alfrescoService.DeleteNodeTagAsync(nodeId, tagId);
                return Ok(new { success = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        [HttpPost("nodes/{nodeId}/tags")]
        public async Task<IActionResult> AddNodeTag(string nodeId, [FromBody] TagRequest request)
        {
            try
            {
                var result = await _alfrescoService.AddNodeTagAsync(nodeId, request.Tag);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }




        [HttpPost("tags")]
        public async Task<IActionResult> CreateGlobalTag([FromBody] TagRequest request)
        {
            try
            {
                var result = await _alfrescoService.CreateGlobalTagAsync(request.Tag);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }



        [HttpDelete("tags/{tagId}")]
        public async Task<IActionResult> DeleteGlobalTag(string tagId)
        {
            try
            {
                var result = await _alfrescoService.DeleteGlobalTagAsync(tagId);
                return Ok(new { success = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }





        [HttpGet("search/nodes")]
        public async Task<IActionResult> SearchNodes([FromQuery] string term, [FromQuery] int skipCount = 0, [FromQuery] int maxItems = 100)
        {
            try
            {
                var nodes = await _alfrescoService.SearchNodesByTermAsync(term, skipCount, maxItems);
                return Ok(nodes);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        [HttpGet("nodes/{nodeId}/download")]
        public async Task<IActionResult> DownloadFile(string nodeId)
        {
            try
            {
                var fileResult = await _alfrescoService.DownloadFileWithMetadataAsync(nodeId);
                return File(fileResult.ContentStream, fileResult.MimeType, fileResult.FileName);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Erreur téléchargement: {ex.Message}" });
            }
        }



        [HttpGet("nodes/{nodeId}")]
        public async Task<IActionResult> GetNodeDetails(string nodeId)
        {
            try
            {
                var result = await _alfrescoService.GetNodeDetailsAsync(nodeId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Erreur: {ex.Message}" });
            }
        }


        [HttpPut("nodes/{nodeId}")]
        public async Task<IActionResult> UpdateNodeMetadata(string nodeId, [FromBody] UpdateNodeRequest request)
        {
            try
            {
                var updateData = new
                {
                    name = request.Name,
                    properties = request.Properties,
                    aspectNames = request.AspectNames
                };

                var result = await _alfrescoService.UpdateNodeAsync(nodeId, updateData);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Erreur: {ex.Message}" });
            }
        }

        // GET /api/alfresco/nodes/{nodeId}/properties - Voir seulement les propriétés
        [HttpGet("nodes/{nodeId}/properties")]
        public async Task<IActionResult> GetNodeProperties(string nodeId)
        {
            try
            {
                var result = await _alfrescoService.GetNodeDetailsAsync(nodeId);
                var properties = result.GetProperty("entry").GetProperty("properties");
                return Ok(properties);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Erreur: {ex.Message}" });
            }
        }

        // PATCH /api/alfresco/nodes/{nodeId}/properties - Modifier seulement les propriétés
        [HttpPatch("nodes/{nodeId}/properties")]
        public async Task<IActionResult> UpdateNodeProperties(string nodeId, [FromBody] Dictionary<string, object> properties)
        {
            try
            {
                var updateData = new { properties };
                var result = await _alfrescoService.UpdateNodeAsync(nodeId, updateData);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Erreur: {ex.Message}" });
            }
        }
    }





}
