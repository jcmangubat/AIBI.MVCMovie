namespace AIBI.MVCMovie.Domain.Repositories;

public class MovieSearchCriteria
{
    public string? SearchTerm { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}
