using CRUD.Domain.Entities;

namespace CRUD.Domain.Interfaces.Repositories
{
    public interface IGenreRepository : IBaseRepository<Genre>
    {
        Task<Genre?> GetByIdWithBooksAsync(Guid id);
        Task<bool> ExistsByNameAsync(string name, Guid? ignoreId = null);
        Task<bool> HasBooksAsync(Guid id);
    }
}
