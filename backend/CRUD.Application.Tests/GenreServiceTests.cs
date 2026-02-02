using CRUD.Application.Common;
using CRUD.Application.Services;
using CRUD.Application.ViewModels;
using CRUD.Domain.Entities;
using CRUD.Domain.Interfaces.Repositories;
using Moq;

namespace CRUD.Application.Tests;

public class GenreServiceTests
{
    [Fact]
    public async Task CreateAsync_WhenNameExists_ReturnsValidationError()
    {
        var repo = new Mock<IGenreRepository>();
        repo.Setup(x => x.ExistsByNameAsync("Fantasia", null)).ReturnsAsync(true);

        var service = new GenreService(repo.Object);

        var result = await service.CreateAsync(new GenreCreateUpdateViewModel { Name = "Fantasia" });

        Assert.False(result.Success);
        Assert.Equal(ServiceErrorType.Validation, result.ErrorType);
    }

    [Fact]
    public async Task DeleteAsync_WhenHasBooks_ReturnsValidationError()
    {
        var id = Guid.NewGuid();
        var repo = new Mock<IGenreRepository>();
        repo.Setup(x => x.GetByIdAsync(id)).ReturnsAsync(new Genre { Id = id, Name = "Fantasia" });
        repo.Setup(x => x.HasBooksAsync(id)).ReturnsAsync(true);

        var service = new GenreService(repo.Object);

        var result = await service.DeleteAsync(id);

        Assert.False(result.Success);
        Assert.Equal(ServiceErrorType.Validation, result.ErrorType);
    }
}
