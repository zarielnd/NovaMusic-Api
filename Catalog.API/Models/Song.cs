namespace Catalog.API.Models
{
    public class Song
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int DurationSeconds { get; set; }
        public string? CoverImageUrl { get; set; }
        public string? AudioFileUrl { get; set; }
        public DateTime ReleasedAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Guid? AlbumId { get; set; }
        public Album? Album { get; set; }

        public Guid? ArtistId { get; set; }
        public Artist? Artist { get; set; }

        public Guid? GenreId { get; set; }
        public Genre? Genre { get; set; }
    }
}
