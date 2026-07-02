using AIBI.MVCMovie.Domain.Entities;
using FluentValidation;

namespace AIBI.MVCMovie.Web.Validators;

public class MovieValidator : AbstractValidator<Movie>
{
    public MovieValidator()
    {
        RuleFor(m => m.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters.");

        RuleFor(m => m.ReleaseDate)
            .NotEmpty().WithMessage("Release date is required.")
            .LessThanOrEqualTo(DateTime.Today).WithMessage("Release date cannot be in the future.");

        RuleFor(m => m.Genre)
            .NotEmpty().WithMessage("Genre is required.")
            .MaximumLength(100).WithMessage("Genre must not exceed 100 characters.");

        RuleFor(m => m.Price)
            .GreaterThanOrEqualTo(0).WithMessage("Price must be zero or greater.")
            .LessThanOrEqualTo(999999.99m).WithMessage("Price must not exceed 999,999.99.");
    }
}
