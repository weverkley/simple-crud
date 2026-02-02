using CRUD.Application.Common;
using CRUD.Application.DTOs;
using CRUD.Application.Interfaces;
using CRUD.Application.ViewModels;
using CRUD.Domain.Entities;
using CRUD.Domain.Interfaces.Repositories;

namespace CRUD.Application.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly IAuthorRepository _authorRepository;

        public AuthorService(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }

        public async Task<IReadOnlyList<AuthorDto>> GetAllAsync()
        {
            var authors = await _authorRepository.GetAllAsync();
            return authors.Select(MapToDto).ToList();
        }

        public async Task<AuthorDto?> GetByIdAsync(Guid id)
        {
            var author = await _authorRepository.GetByIdWithBooksAsync(id);
            return author == null ? null : MapToDto(author);
        }

        public async Task<ServiceResult<AuthorDto>> CreateAsync(AuthorCreateUpdateViewModel model)
        {
            var name = model.Name.Trim();
            if (await _authorRepository.ExistsByNameAsync(name))
            {
                return ServiceResult<AuthorDto>.Fail(ServiceErrorType.Validation, "Autor ja cadastrado");
            }

            var entity = new Author
            {
                Name = name,
                Bio = string.IsNullOrWhiteSpace(model.Bio) ? null : model.Bio.Trim(),
                BirthDate = model.BirthDate
            };

            await _authorRepository.AddAsync(entity);

            return ServiceResult<AuthorDto>.Ok(MapToDto(entity));
        }

        public async Task<ServiceResult> UpdateAsync(Guid id, AuthorCreateUpdateViewModel model)
        {
            var author = await _authorRepository.GetByIdAsync(id);
            if (author == null) return ServiceResult.Fail(ServiceErrorType.NotFound, "Autor nao encontrado");

            var name = model.Name.Trim();
            if (await _authorRepository.ExistsByNameAsync(name, id))
            {
                return ServiceResult.Fail(ServiceErrorType.Validation, "Autor ja cadastrado");
            }

            author.Name = name;
            author.Bio = string.IsNullOrWhiteSpace(model.Bio) ? null : model.Bio.Trim();
            author.BirthDate = model.BirthDate;

            await _authorRepository.UpdateAsync(author);

            return ServiceResult.Ok();
        }

        public async Task<ServiceResult> DeleteAsync(Guid id)
        {
            var author = await _authorRepository.GetByIdAsync(id);
            if (author == null) return ServiceResult.Fail(ServiceErrorType.NotFound, "Autor nao encontrado");

            if (await _authorRepository.HasBooksAsync(id))
            {
                return ServiceResult.Fail(ServiceErrorType.Validation, "Autor possui livros cadastrados");
            }

            await _authorRepository.DeleteAsync(author);
            return ServiceResult.Ok();
        }

        private static AuthorDto MapToDto(Author entity)
        {
            return new AuthorDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Bio = entity.Bio,
                BirthDate = entity.BirthDate,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt,
                Books = entity.Books.Select(book => new BookSummaryDto
                {
                    Id = book.Id,
                    Title = book.Title
                }).ToList()
            };
        }
    }
}
