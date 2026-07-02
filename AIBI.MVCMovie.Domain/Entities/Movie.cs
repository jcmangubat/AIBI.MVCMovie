using AIBI.MVCMovie.Domain.Exceptions;
using System.ComponentModel.DataAnnotations;

namespace AIBI.MVCMovie.Domain.Entities;

public class Movie
{
    public int Id { get;  set; }
    public string Title { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime ReleaseDate { get; set; }
    public string? Genre { get; set; }
    public decimal Price { get; set; }

    public static Movie Create(string title, DateTime releaseDate, string? genre, decimal price)
    {
        var movie = new Movie();
        movie.ApplyValues(title, releaseDate, genre, price);
        return movie;
    }

    public void Update(string title, DateTime releaseDate, string? genre, decimal price)
    {
        ApplyValues(title, releaseDate, genre, price);
    }

    public void SetId(int id)
    {
        Id = id;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="title"></param>
    /// <param name="releaseDate"></param>
    /// <param name="genre"></param>
    /// <param name="price"></param>
    /// <exception cref="DomainException"></exception>
    private void ApplyValues(string title, DateTime releaseDate, string? genre, decimal price)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Title is required.");

        if (title.Length > 60)
            throw new DomainException("Title cannot exceed 60 characters.");

        if (releaseDate > DateTime.Today)
            throw new DomainException("Release date cannot be in the future.");

        if (genre is not null && genre.Length > 30)
            throw new DomainException("Genre cannot exceed 30 characters.");

        if (price is < 0.01m or > 100.00m)
            throw new DomainException("Price must be between 0.01 and 100.00.");

        Title = title.Trim();
        ReleaseDate = releaseDate.Date;
        Genre = string.IsNullOrWhiteSpace(genre) ? null : genre.Trim();
        Price = price;
    }
}
