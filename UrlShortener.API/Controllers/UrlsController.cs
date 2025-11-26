using Microsoft.AspNetCore.Mvc;
using UrlShortener.API.DTOs;
using UrlShortener.API.Services;

namespace UrlShortener.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UrlsController : ControllerBase
    {
        private readonly IUrlService _urlService;
        private readonly IConfiguration _configuration;

        // Constructor - dependency injection
        public UrlsController(IUrlService urlService, IConfiguration configuration)
        {
            _urlService = urlService;
            _configuration = configuration;
        }

        // POST: api/urls/shorten
        // Creates a shortened URL
        [HttpPost("shorten")]
        public async Task<ActionResult<ShortenUrlResponse>> ShortenUrl([FromBody] ShortenUrlRequest request)
        {
            // Validate the request
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // Call the service to create shortened URL
                var url = await _urlService.ShortenUrlAsync(request.Url);

                // Build the short URL (e.g., https://localhost:7001/abc123)
                var baseUrl = $"{Request.Scheme}://{Request.Host}";
                var shortUrl = $"{baseUrl}/{url.ShortCode}";

                // Create response
                var response = new ShortenUrlResponse
                {
                    Id = url.Id,
                    OriginalUrl = url.OriginalUrl,
                    ShortCode = url.ShortCode,
                    ShortUrl = shortUrl,
                    CreatedAt = url.CreatedAt,
                    ClickCount = url.ClickCount
                };

                // Return 201 Created status with the response
                return CreatedAtAction(nameof(GetUrlStats), new { shortCode = url.ShortCode }, response);
            }
            catch (Exception ex)
            {
                // Log the error (in production, use proper logging)
                return StatusCode(500, new { error = "An error occurred while shortening the URL", details = ex.Message });
            }
        }

        // GET: api/urls/{shortCode}/stats
        // Get statistics for a shortened URL
        [HttpGet("{shortCode}/stats")]
        public async Task<ActionResult<ShortenUrlResponse>> GetUrlStats(string shortCode)
        {
            var url = await _urlService.GetUrlByShortCodeAsync(shortCode);

            if (url == null)
            {
                return NotFound(new { error = "Short URL not found" });
            }

            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var shortUrl = $"{baseUrl}/{url.ShortCode}";

            var response = new ShortenUrlResponse
            {
                Id = url.Id,
                OriginalUrl = url.OriginalUrl,
                ShortCode = url.ShortCode,
                ShortUrl = shortUrl,
                CreatedAt = url.CreatedAt,
                ClickCount = url.ClickCount
            };

            return Ok(response);
        }

        // GET: api/urls
        // Get all shortened URLs
        [HttpGet]
        public async Task<ActionResult<List<ShortenUrlResponse>>> GetAllUrls()
        {
            try
            {
                var urls = await _urlService.GetAllUrlsAsync();
                var baseUrl = $"{Request.Scheme}://{Request.Host}";

                var response = urls.Select(url => new ShortenUrlResponse
                {
                    Id = url.Id,
                    OriginalUrl = url.OriginalUrl,
                    ShortCode = url.ShortCode,
                    ShortUrl = $"{baseUrl}/{url.ShortCode}",
                    CreatedAt = url.CreatedAt,
                    ClickCount = url.ClickCount
                }).ToList();

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An error occurred while retrieving URLs", details = ex.Message });
            }
        }

        // DELETE: api/urls/{shortCode}
        // Delete a shortened URL
        [HttpDelete("{shortCode}")]
        public async Task<ActionResult> DeleteUrl(string shortCode)
        {
            try
            {
                var deleted = await _urlService.DeleteUrlAsync(shortCode);

                if (!deleted)
                {
                    return NotFound(new { error = "Short URL not found" });
                }

                return Ok(new { message = "URL deleted successfully", shortCode = shortCode });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An error occurred while deleting the URL", details = ex.Message });
            }
        }

        // GET: api/urls/{id}
        // Get URL by ID
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ShortenUrlResponse>> GetUrlById(int id)
        {
            var url = await _urlService.GetUrlByIdAsync(id);

            if (url == null)
            {
                return NotFound(new { error = "URL not found" });
            }

            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var shortUrl = $"{baseUrl}/{url.ShortCode}";

            var response = new ShortenUrlResponse
            {
                Id = url.Id,
                OriginalUrl = url.OriginalUrl,
                ShortCode = url.ShortCode,
                ShortUrl = shortUrl,
                CreatedAt = url.CreatedAt,
                ClickCount = url.ClickCount
            };

            return Ok(response);
        }
    }
}