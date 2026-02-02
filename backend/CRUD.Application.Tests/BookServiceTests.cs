using CRUD.Application.Common;
using CRUD.Application.Services;
using CRUD.Application.ViewModels;
using CRUD.Domain.Entities;
using CRUD.Domain.Interfaces.Repositories;
using Moq;

namespace CRUD.Application.Tests;

public class BookServiceTests
{
    [Fact]
    public async Task CreateAsync_WhenDuplicateTitleForAuthor_ReturnsValidationError()
    {
        var genreId = Guid.NewGuid();
        var authorId = Guid.NewGuid();
        var repo = new Mock<IBookRepository>();
        var genreRepo = new Mock<IGenreRepository>();
        var authorRepo = new Mock<IAuthorRepository>();

        genreRepo.Setup(x => x.GetByIdAsync(genreId)).ReturnsAsync(new Genre { Id = genreId, Name = "Fantasia" });
        authorRepo.Setup(x => x.GetByIdAsync(authorId)).ReturnsAsync(new Author { Id = authorId, Name = "Autor" });
        repo.Setup(x => x.ExistsTitleForAuthorAsync("Livro A", authorId, null)).ReturnsAsync(true);

        var service = new BookService(repo.Object, genreRepo.Object, authorRepo.Object);

        var result = await service.CreateAsync(new BookCreateUpdateViewModel
        {
            Title = "Livro A",
            GenreId = genreId,
            AuthorId = authorId,
            Summary = "Resumo"
        });

        Assert.False(result.Success);
        Assert.Equal(ServiceErrorType.Validation, result.ErrorType);
    }

    [Fact]
    public async Task UpdateAsync_WhenBookNotFound_ReturnsNotFound()
    {
        var repo = new Mock<IBookRepository>();
        var genreRepo = new Mock<IGenreRepository>();
        var authorRepo = new Mock<IAuthorRepository>();

        repo.Setup(x => x.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Book?)null);

        var service = new BookService(repo.Object, genreRepo.Object, authorRepo.Object);

        var result = await service.UpdateAsync(Guid.NewGuid(), new BookCreateUpdateViewModel
        {
            Title = "Livro",
            GenreId = Guid.NewGuid(),
            AuthorId = Guid.NewGuid(),
            Summary = "Resumo"
        });

        Assert.False(result.Success);
        Assert.Equal(ServiceErrorType.NotFound, result.ErrorType);
    }
}
