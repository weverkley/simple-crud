using CRUD.Application.Common;
using CRUD.Application.DTOs;
using CRUD.Application.Interfaces;
using CRUD.Application.ViewModels;
using CRUD.Domain.Entities;
using CRUD.Domain.Interfaces.Repositories;

namespace CRUD.Application.Services
{
    public class GenreService : IGenreService
    {
        private readonly IGenreRepository _genreRepository;

        public GenreService(IGenreRepository genreRepository)
        {
            _genreRepository = genreRepository;
        }

        public async Task<IReadOnlyList<GenreDto>> GetAllAsync()
        {
            var genres = await _genreRepository.GetAllAsync();
            return genres.Select(MapToDto).ToList();
        }

        public async Task<GenreDto?> GetByIdAsync(Guid id)
        {
            var genre = await _genreRepository.GetByIdWithBooksAsync(id);
            return genre == null ? null : MapToDto(genre);
        }

        public async Task<ServiceResult<GenreDto>> CreateAsync(GenreCreateUpdateViewModel model)
        {
            var name = model.Name.Trim();
            if (await _genreRepository.ExistsByNameAsync(name))
            {
                return ServiceResult<GenreDto>.Fail(ServiceErrorType.Validation, "Genero ja cadastrado");
            }

            var entity = new Genre
            {
                Name = name,
                Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim()
            };

            await _genreRepository.AddAsync(entity);

            return ServiceResult<GenreDto>.Ok(MapToDto(entity));
        }

        public async Task<ServiceResult> UpdateAsync(Guid id, GenreCreateUpdateViewModel model)
        {
            var genre = await _genreRepository.GetByIdAsync(id);
            if (genre == null) return ServiceResult.Fail(ServiceErrorType.NotFound, "Genero nao encontrado");

            var name = model.Name.Trim();
            if (await _genreRepository.ExistsByNameAsync(name, id))
            {
                return ServiceResult.Fail(ServiceErrorType.Validation, "Genero ja cadastrado");
            }

            genre.Name = name;
            genre.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();

            await _genreRepository.UpdateAsync(genre);

            return ServiceResult.Ok();
        }

        public async Task<ServiceResult> DeleteAsync(Guid id)
        {
            var genre = await _genreRepository.GetByIdAsync(id);
            if (genre == null) return ServiceResult.Fail(ServiceErrorType.NotFound, "Genero nao encontrado");

            if (await _genreRepository.HasBooksAsync(id))
            {
                return ServiceResult.Fail(ServiceErrorType.Validation, "Genero possui livros cadastrados");
            }

            await _genreRepository.DeleteAsync(genre);
            return ServiceResult.Ok();
        }

        private static GenreDto MapToDto(Genre entity)
        {
            return new GenreDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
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
