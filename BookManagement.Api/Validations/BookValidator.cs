using BookManagement.Api.Dtos;
using FluentValidation;

namespace BookManagement.Api.Validations;

public class BookValidator : AbstractValidator<AddBookRequest>
{
    public BookValidator()
    {
        var today = DateOnly.FromDateTime(DateTime.Now);

        RuleFor(x => x.Title).NotEmpty();
        RuleFor(x => x.Author).NotEmpty();
        RuleFor(x => x.PublicationDate).Must(x => x < today).WithMessage("PublicationDate should be in the past.");
    }
}
