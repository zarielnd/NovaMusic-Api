using Catalog.API.Models;

namespace Catalog.API.Data.Repositories
{
    public interface ISongRepository
    {
        Task<Song> GetSongByIdAsync(Guid id);
        Task<IEnumerable<Song>> GetAllSongsAsync();
        Task<Song> SearchSongAsync(string name);
        Task<Song> CreateSongAsync(Song Song);
        Task<Song> UpdateSongAsync(Song Song);
        Task DeleteSongAsync(Guid id);
    }
}
