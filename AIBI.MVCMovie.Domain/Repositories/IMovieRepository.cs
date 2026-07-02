using AIBI.MVCMovie.Domain.Common;
using AIBI.MVCMovie.Domain.Entities;

namespace AIBI.MVCMovie.Domain.Repositories;

public interface IMovieRepository
{
    Task<PagedResult<Movie>> GetPagedAsync(MovieSearchCriteria criteria, CancellationToken cancellationToken = default);
    Task<Movie?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task AddAsync(Movie movie, CancellationToken cancellationToken = default);
    Task UpdateAsync(Movie movie, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
}
