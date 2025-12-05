using Catalog.API.Models;

namespace Catalog.API.Data.Repositories
{
    public interface IGenreRepository
    {
        Task<Genre> GetGenreByIdAsync(Guid id);
        Task<IEnumerable<Genre>> GetAllGenresAsync();
        Task<Genre> SearchGenreAsync(string name);
        Task<Genre> CreateGenreAsync(Genre Genre);
        Task<Genre> UpdateGenreAsync(Genre Genre);
        Task DeleteGenreAsync(Guid id);
    }
}
