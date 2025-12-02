namespace Catalog.API.Models
{
    public class Artist
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Bio { get; set; }
        public string? ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<Song> Songs { get; set; } = new();
        public List<Album> Albums { get; set; } = new();
    }
}