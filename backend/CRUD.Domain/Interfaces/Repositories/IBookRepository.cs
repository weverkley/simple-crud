using CRUD.Domain.Entities;

namespace CRUD.Domain.Interfaces.Repositories
{
    public interface IBookRepository : IBaseRepository<Book>
    {
        Task<Book?> GetByIdWithRelationsAsync(Guid id);
        Task<IReadOnlyList<Book>> GetAllWithRelationsAsync();
        Task<bool> ExistsTitleForAuthorAsync(string title, Guid authorId, Guid? ignoreId = null);
    }
}
