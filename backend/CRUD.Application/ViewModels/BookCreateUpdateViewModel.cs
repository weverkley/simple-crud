namespace CRUD.Application.ViewModels
{
    public class BookCreateUpdateViewModel
    {
        public string Title { get; set; } = string.Empty;
        public string? Summary { get; set; }
        public DateOnly? PublicationDate { get; set; }
        public Guid GenreId { get; set; }
        public Guid AuthorId { get; set; }
    }
}
