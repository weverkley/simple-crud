using CRUD.Domain.Entities;
using CRUD.Domain.Interfaces.Repositories;
using CRUD.Infra.Data.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CRUD.Infra.Data.Repositories
{
    public class GenreRepository : BaseRepository<Genre>, IGenreRepository
    {
        public GenreRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Genre?> GetByIdWithBooksAsync(Guid id)
        {
            return await Context.Genres
                .Include(g => g.Books)
                .AsNoTracking()
                .FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task<bool> ExistsByNameAsync(string name, Guid? ignoreId = null)
        {
            var query = Context.Genres.AsQueryable();
            if (ignoreId.HasValue)
            {
                query = query.Where(g => g.Id != ignoreId.Value);
            }

            var normalized = name.Trim().ToLower();
            return await query.AnyAsync(g => g.Name.ToLower() == normalized);
        }

        public async Task<bool> HasBooksAsync(Guid id)
        {
            return await Context.Books.AnyAsync(b => b.GenreId == id);
        }
    }
}
