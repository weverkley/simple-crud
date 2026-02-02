using CRUD.Application.Validators;
using CRUD.Application.ViewModels;

namespace CRUD.Application.Tests;

public class BookValidatorTests
{
    [Fact]
    public void Should_require_summary_or_publication_date()
    {
        var validator = new BookCreateUpdateViewModelValidator();
        var model = new BookCreateUpdateViewModel
        {
            Title = "Livro",
            GenreId = Guid.NewGuid(),
            AuthorId = Guid.NewGuid(),
            Summary = "",
            PublicationDate = null
        };

        var result = validator.Validate(model);

        Assert.False(result.IsValid);
    }
}
