using CRUD.Application.ViewModels;
using FluentValidation;

namespace CRUD.Application.Validators
{
    public class GenreCreateUpdateViewModelValidator : AbstractValidator<GenreCreateUpdateViewModel>
    {
        public GenreCreateUpdateViewModelValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Nome do genero e obrigatorio")
                .MaximumLength(200).WithMessage("Nome do genero deve ter ate 200 caracteres");

            RuleFor(x => x.Description)
                .MaximumLength(1000).WithMessage("Descricao do genero deve ter ate 1000 caracteres")
                .When(x => !string.IsNullOrWhiteSpace(x.Description));
        }
    }
}
