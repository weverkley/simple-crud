using CRUD.Domain.Entities;
using CRUD.Domain.Interfaces.Repositories;
using CRUD.Infra.Data.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CRUD.Infra.Data.Repositories
{
    public class AuthorRepository : BaseRepository<Author>, IAuthorRepository
    {
        public AuthorRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Author?> GetByIdWithBooksAsync(Guid id)
        {
            return await Context.Authors
                .Include(a => a.Books)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<bool> ExistsByNameAsync(string name, Guid? ignoreId = null)
        {
            var query = Context.Authors.AsQueryable();
            if (ignoreId.HasValue)
            {
                query = query.Where(a => a.Id != ignoreId.Value);
            }

            var normalized = name.Trim().ToLower();
            return await query.AnyAsync(a => a.Name.ToLower() == normalized);
        }

        public async Task<bool> HasBooksAsync(Guid id)
        {
            return await Context.Books.AnyAsync(b => b.AuthorId == id);
        }
    }
}
