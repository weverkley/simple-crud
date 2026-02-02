using CRUD.Application.DTOs;
using CRUD.Application.ViewModels;

namespace CRUD.Application.Interfaces
{
    public interface IAuthorService
    {
        Task<IReadOnlyList<AuthorDto>> GetAllAsync();
        Task<AuthorDto?> GetByIdAsync(Guid id);
        Task<Common.ServiceResult<AuthorDto>> CreateAsync(AuthorCreateUpdateViewModel model);
        Task<Common.ServiceResult> UpdateAsync(Guid id, AuthorCreateUpdateViewModel model);
        Task<Common.ServiceResult> DeleteAsync(Guid id);
    }
}
