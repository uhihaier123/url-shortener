using Microsoft.EntityFrameworkCore;
using UrlShortener.API.Data;
using UrlShortener.API.Models;

namespace UrlShortener.API.Services
{
    public class UrlService : IUrlService
    {
        private readonly ApplicationDbContext _context;
        private const string Characters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        private const int ShortCodeLength = 6;

        public UrlService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Shorten a URL
        public async Task<Url> ShortenUrlAsync(string originalUrl)
        {
            // Generate a unique short code
            string shortCode;
            bool isUnique;

            do
            {
                shortCode = GenerateShortCode();
                // Check if this code already exists
                isUnique = !await _context.Urls.AnyAsync(u => u.ShortCode == shortCode);
            }
            while (!isUnique); // Keep generating until we get a unique code

            // Create new URL entry
            var url = new Url
            {
                OriginalUrl = originalUrl,
                ShortCode = shortCode,
                CreatedAt = DateTime.UtcNow,
                ClickCount = 0
            };

            // Save to database
            _context.Urls.Add(url);
            await _context.SaveChangesAsync();

            return url;
        }

        // Get URL by short code
        public async Task<Url?> GetUrlByShortCodeAsync(string shortCode)
        {
            return await _context.Urls
                .FirstOrDefaultAsync(u => u.ShortCode == shortCode);
        }

        // Increment click count
        public async Task IncrementClickCountAsync(string shortCode)
        {
            var url = await _context.Urls
                .FirstOrDefaultAsync(u => u.ShortCode == shortCode);

            if (url != null)
            {
                url.ClickCount++;
                await _context.SaveChangesAsync();
            }
        }

        // Get all URLs
        public async Task<List<Url>> GetAllUrlsAsync()
        {
            return await _context.Urls
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();
        }

        // Delete a URL by short code
        public async Task<bool> DeleteUrlAsync(string shortCode)
        {
            var url = await _context.Urls
                .FirstOrDefaultAsync(u => u.ShortCode == shortCode);

            if (url == null)
            {
                return false;
            }

            _context.Urls.Remove(url);
            await _context.SaveChangesAsync();
            return true;
        }

        // Get URL by ID
        public async Task<Url?> GetUrlByIdAsync(int id)
        {
            return await _context.Urls
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        // Generate a random short code
        private string GenerateShortCode()
        {
            var random = new Random();
            var code = new char[ShortCodeLength];

            for (int i = 0; i < ShortCodeLength; i++)
            {
                code[i] = Characters[random.Next(Characters.Length)];
            }

            return new string(code);
        }
    }
}