namespace CRUD.Domain.Entities
{
    public class Book : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? Summary { get; set; }
        public DateOnly? PublicationDate { get; set; }

        public Guid GenreId { get; set; }
        public Genre Genre { get; set; } = null!;

        public Guid AuthorId { get; set; }
        public Author Author { get; set; } = null!;
    }
}
