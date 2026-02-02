using CRUD.Domain.Entities;
using CRUD.Domain.Interfaces.Repositories;
using CRUD.Infra.Data.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CRUD.Infra.Data.Repositories
{
    public class BookRepository : BaseRepository<Book>, IBookRepository
    {
        public BookRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Book?> GetByIdWithRelationsAsync(Guid id)
        {
            return await Context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<IReadOnlyList<Book>> GetAllWithRelationsAsync()
        {
            return await Context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<bool> ExistsTitleForAuthorAsync(string title, Guid authorId, Guid? ignoreId = null)
        {
            var query = Context.Books.AsQueryable();
            if (ignoreId.HasValue)
            {
                query = query.Where(b => b.Id != ignoreId.Value);
            }

            var normalized = title.Trim().ToLower();
            return await query.AnyAsync(b => b.AuthorId == authorId && b.Title.ToLower() == normalized);
        }
    }
}
