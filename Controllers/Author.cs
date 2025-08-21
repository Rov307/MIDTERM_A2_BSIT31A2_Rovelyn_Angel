public class Author
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Biography { get; set; }
    public DateTime BirthDate { get; set; }
    public string ProfileImageUrl { get; set; }
    public bool IsArchived { get; set; } = false;

}
