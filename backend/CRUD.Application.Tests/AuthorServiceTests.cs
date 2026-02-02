using CRUD.Application.Common;
using CRUD.Application.Services;
using CRUD.Application.ViewModels;
using CRUD.Domain.Entities;
using CRUD.Domain.Interfaces.Repositories;
using Moq;

namespace CRUD.Application.Tests;

public class AuthorServiceTests
{
    [Fact]
    public async Task CreateAsync_WhenNameExists_ReturnsValidationError()
    {
        var repo = new Mock<IAuthorRepository>();
        repo.Setup(x => x.ExistsByNameAsync("Machado de Assis", null)).ReturnsAsync(true);

        var service = new AuthorService(repo.Object);

        var result = await service.CreateAsync(new AuthorCreateUpdateViewModel { Name = "Machado de Assis" });

        Assert.False(result.Success);
        Assert.Equal(ServiceErrorType.Validation, result.ErrorType);
    }

    [Fact]
    public async Task DeleteAsync_WhenHasBooks_ReturnsValidationError()
    {
        var id = Guid.NewGuid();
        var repo = new Mock<IAuthorRepository>();
        repo.Setup(x => x.GetByIdAsync(id)).ReturnsAsync(new Author { Id = id, Name = "Machado" });
        repo.Setup(x => x.HasBooksAsync(id)).ReturnsAsync(true);

        var service = new AuthorService(repo.Object);

        var result = await service.DeleteAsync(id);

        Assert.False(result.Success);
        Assert.Equal(ServiceErrorType.Validation, result.ErrorType);
    }
}
