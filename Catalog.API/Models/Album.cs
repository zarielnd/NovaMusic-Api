namespace Catalog.API.Models
{
    public class Album
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime ReleaseDate { get; set; }
        public string? CoverImageUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Guid ArtistId { get; set; }
        public Artist Artist { get; set; } = null!;

        public List<Song> Songs { get; set; } = new();
    }
}