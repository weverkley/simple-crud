using CRUD.Application.DTOs;
using CRUD.Application.ViewModels;

namespace CRUD.Application.Interfaces
{
    public interface IBookService
    {
        Task<IReadOnlyList<BookDto>> GetAllAsync();
        Task<BookDto?> GetByIdAsync(Guid id);
        Task<Common.ServiceResult<BookDto>> CreateAsync(BookCreateUpdateViewModel model);
        Task<Common.ServiceResult> UpdateAsync(Guid id, BookCreateUpdateViewModel model);
        Task<Common.ServiceResult> DeleteAsync(Guid id);
    }
}
