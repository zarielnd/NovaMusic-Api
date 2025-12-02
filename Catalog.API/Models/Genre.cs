namespace Catalog.API.Models
{
    public class Genre
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public List<Song> Songs { get; set; } = new();
    }
}