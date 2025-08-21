public class BookCopy
{
    public int Id { get; set; }
    public string SerialNumber { get; set; }
    public int BookId { get; set; }
    public Book Book { get; set; }

    public DateTime? PulloutDate { get; set; }
    public string PulloutReason { get; set; }
}
