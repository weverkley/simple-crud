using CRUD.Domain.Entities;

namespace CRUD.Domain.Interfaces.Repositories
{
    public interface IAuthorRepository : IBaseRepository<Author>
    {
        Task<Author?> GetByIdWithBooksAsync(Guid id);
        Task<bool> ExistsByNameAsync(string name, Guid? ignoreId = null);
        Task<bool> HasBooksAsync(Guid id);
    }
}
