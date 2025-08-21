public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public bool IsArchived { get; set; } = false;

    public int AuthorId { get; set; }
    public Author Author { get; set; }
}
