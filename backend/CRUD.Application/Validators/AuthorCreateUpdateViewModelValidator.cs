using CRUD.Application.ViewModels;
using FluentValidation;

namespace CRUD.Application.Validators
{
    public class AuthorCreateUpdateViewModelValidator : AbstractValidator<AuthorCreateUpdateViewModel>
    {
        public AuthorCreateUpdateViewModelValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Nome do autor e obrigatorio")
                .MaximumLength(200).WithMessage("Nome do autor deve ter ate 200 caracteres");

            RuleFor(x => x.Bio)
                .MaximumLength(2000).WithMessage("Biografia do autor deve ter ate 2000 caracteres")
                .When(x => !string.IsNullOrWhiteSpace(x.Bio));

            RuleFor(x => x.BirthDate)
                .Must(date => date == null || date <= DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage("Data de nascimento nao pode ser futura");
        }
    }
}
