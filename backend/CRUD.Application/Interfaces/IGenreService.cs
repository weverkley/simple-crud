using CRUD.Application.DTOs;
using CRUD.Application.ViewModels;

namespace CRUD.Application.Interfaces
{
    public interface IGenreService
    {
        Task<IReadOnlyList<GenreDto>> GetAllAsync();
        Task<GenreDto?> GetByIdAsync(Guid id);
        Task<Common.ServiceResult<GenreDto>> CreateAsync(GenreCreateUpdateViewModel model);
        Task<Common.ServiceResult> UpdateAsync(Guid id, GenreCreateUpdateViewModel model);
        Task<Common.ServiceResult> DeleteAsync(Guid id);
    }
}
