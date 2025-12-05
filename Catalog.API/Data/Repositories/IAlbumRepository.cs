using Catalog.API.Models;

namespace Catalog.API.Data.Repositories
{
    public interface ICatalogRepository
    {
        Task<Album> GetAlbumByIdAsync(Guid id);
        Task<IEnumerable<Album>> GetAllAlbumsAsync();
        Task<Album> SearchAlbumAsync(string name);
        Task<Album> CreateAlbumAsync(Album album);
        Task<Album> UpdateAlbumAsync(Album album);
        Task DeleteAlbumAsync(Guid id);
    }
}
