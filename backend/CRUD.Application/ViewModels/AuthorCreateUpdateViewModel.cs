namespace CRUD.Application.ViewModels
{
    public class AuthorCreateUpdateViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string? Bio { get; set; }
        public DateOnly? BirthDate { get; set; }
    }
}
