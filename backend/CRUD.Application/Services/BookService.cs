using CRUD.Application.Common;
using CRUD.Application.DTOs;
using CRUD.Application.Interfaces;
using CRUD.Application.ViewModels;
using CRUD.Domain.Entities;
using CRUD.Domain.Interfaces.Repositories;

namespace CRUD.Application.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IGenreRepository _genreRepository;
        private readonly IAuthorRepository _authorRepository;

        public BookService(
            IBookRepository bookRepository,
            IGenreRepository genreRepository,
            IAuthorRepository authorRepository)
        {
            _bookRepository = bookRepository;
            _genreRepository = genreRepository;
            _authorRepository = authorRepository;
        }

        public async Task<IReadOnlyList<BookDto>> GetAllAsync()
        {
            var books = await _bookRepository.GetAllWithRelationsAsync();
            return books.Select(MapToDto).ToList();
        }

        public async Task<BookDto?> GetByIdAsync(Guid id)
        {
            var book = await _bookRepository.GetByIdWithRelationsAsync(id);
            return book == null ? null : MapToDto(book);
        }

        public async Task<ServiceResult<BookDto>> CreateAsync(BookCreateUpdateViewModel model)
        {
            var genre = await _genreRepository.GetByIdAsync(model.GenreId);
            if (genre == null) return ServiceResult<BookDto>.Fail(ServiceErrorType.Validation, "Genero invalido");

            var author = await _authorRepository.GetByIdAsync(model.AuthorId);
            if (author == null) return ServiceResult<BookDto>.Fail(ServiceErrorType.Validation, "Autor invalido");

            var title = model.Title.Trim();
            if (await _bookRepository.ExistsTitleForAuthorAsync(title, author.Id))
            {
                return ServiceResult<BookDto>.Fail(ServiceErrorType.Validation, "Livro ja cadastrado para este autor");
            }

            var entity = new Book
            {
                Title = title,
                Summary = string.IsNullOrWhiteSpace(model.Summary) ? null : model.Summary.Trim(),
                PublicationDate = model.PublicationDate,
                GenreId = genre.Id,
                AuthorId = author.Id
            };

            await _bookRepository.AddAsync(entity);

            entity.Genre = genre;
            entity.Author = author;

            return ServiceResult<BookDto>.Ok(MapToDto(entity));
        }

        public async Task<ServiceResult> UpdateAsync(Guid id, BookCreateUpdateViewModel model)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null) return ServiceResult.Fail(ServiceErrorType.NotFound, "Livro nao encontrado");

            var genre = await _genreRepository.GetByIdAsync(model.GenreId);
            if (genre == null) return ServiceResult.Fail(ServiceErrorType.Validation, "Genero invalido");

            var author = await _authorRepository.GetByIdAsync(model.AuthorId);
            if (author == null) return ServiceResult.Fail(ServiceErrorType.Validation, "Autor invalido");

            var title = model.Title.Trim();
            if (await _bookRepository.ExistsTitleForAuthorAsync(title, author.Id, id))
            {
                return ServiceResult.Fail(ServiceErrorType.Validation, "Livro ja cadastrado para este autor");
            }

            book.Title = title;
            book.Summary = string.IsNullOrWhiteSpace(model.Summary) ? null : model.Summary.Trim();
            book.PublicationDate = model.PublicationDate;
            book.GenreId = genre.Id;
            book.AuthorId = author.Id;

            await _bookRepository.UpdateAsync(book);
            return ServiceResult.Ok();
        }

        public async Task<ServiceResult> DeleteAsync(Guid id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null) return ServiceResult.Fail(ServiceErrorType.NotFound, "Livro nao encontrado");

            await _bookRepository.DeleteAsync(book);
            return ServiceResult.Ok();
        }

        private static BookDto MapToDto(Book entity)
        {
            return new BookDto
            {
                Id = entity.Id,
                Title = entity.Title,
                Summary = entity.Summary,
                PublicationDate = entity.PublicationDate,
                GenreId = entity.GenreId,
                GenreName = entity.Genre?.Name ?? string.Empty,
                AuthorId = entity.AuthorId,
                AuthorName = entity.Author?.Name ?? string.Empty,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };
        }
    }
}
