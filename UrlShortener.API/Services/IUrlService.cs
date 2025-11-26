using UrlShortener.API.Models;

namespace UrlShortener.API.Services
{
    public interface IUrlService
    {
        // Create a shortened URL
        Task<Url> ShortenUrlAsync(string originalUrl);

        // Get original URL by short code
        Task<Url?> GetUrlByShortCodeAsync(string shortCode);

        // Increment click count when URL is accessed
        Task IncrementClickCountAsync(string shortCode);

        // NEW: Get all URLs
        Task<List<Url>> GetAllUrlsAsync();

        // NEW: Delete a URL by short code
        Task<bool> DeleteUrlAsync(string shortCode);

        // NEW: Get URL by ID
        Task<Url?> GetUrlByIdAsync(int id);
    }
}