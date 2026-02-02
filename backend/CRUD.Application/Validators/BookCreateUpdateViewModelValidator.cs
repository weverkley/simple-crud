using CRUD.Application.ViewModels;
using FluentValidation;

namespace CRUD.Application.Validators
{
    public class BookCreateUpdateViewModelValidator : AbstractValidator<BookCreateUpdateViewModel>
    {
        public BookCreateUpdateViewModelValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Titulo do livro e obrigatorio")
                .MaximumLength(300).WithMessage("Titulo do livro deve ter ate 300 caracteres");

            RuleFor(x => x.Summary)
                .MaximumLength(4000).WithMessage("Resumo do livro deve ter ate 4000 caracteres")
                .When(x => !string.IsNullOrWhiteSpace(x.Summary));

            RuleFor(x => x.GenreId)
                .NotEmpty().WithMessage("Genero do livro e obrigatorio");

            RuleFor(x => x.AuthorId)
                .NotEmpty().WithMessage("Autor do livro e obrigatorio");

            RuleFor(x => x.PublicationDate)
                .Must(date => date == null || date <= DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage("Data de publicacao nao pode ser futura");

            RuleFor(x => x)
                .Must(model => !string.IsNullOrWhiteSpace(model.Summary) || model.PublicationDate.HasValue)
                .WithMessage("Informe o resumo ou a data de publicacao");
        }
    }
}
