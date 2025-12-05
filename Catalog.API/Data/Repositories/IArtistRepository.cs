using Catalog.API.Models;

namespace Catalog.API.Data.Repositories
{
    public interface IArtistRepository
    {
        Task<Artist> GetArtistByIdAsync(Guid id);
        Task<IEnumerable<Artist>> GetAllArtistsAsync();
        Task<Artist> SearchArtistAsync(string name);
        Task<Artist> CreateArtistAsync(Artist artist);
        Task<Artist> UpdateArtistAsync(Artist artist);
        Task DeleteArtistAsync(Guid id);
    }
}
