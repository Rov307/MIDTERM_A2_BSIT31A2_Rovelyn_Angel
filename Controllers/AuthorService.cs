public class AuthorService
{
    private readonly pplicationDbContext _context;

    public AuthorService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Author>> GetAllAsync(bool includeArchived = false)
    {
        return await _context.Authors
            .Where(a => includeArchived || !a.IsArchived)
            .Include(a => a.Books)
            .ToListAsync();
    }

    public async Task<Author?> GetByIdAsync(int id)
    {
        return await _context.Authors
            .Include(a => a.Books)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task AddAsync(Author author)
    {
        _context.Add(author);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Author author)
    {
        _context.Update(author);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var author = await _context.Authors.FindAsync(id);
        if (author == null) return;

        _context.Remove(author);
        await _context.SaveChangesAsync();
    }

    public async Task ArchiveAsync(int id)
    {
        var author = await _context.Authors.FindAsync(id);
        if (author == null) return;

        author.IsArchived = true;
        await _context.SaveChangesAsync();
    }

    public async Task RestoreAsync(int id)
    {
        var author = await _context.Authors.FindAsync(id);
        if (author == null) return;

        author.IsArchived = false;
        await _context.SaveChangesAsync();
    }
}
