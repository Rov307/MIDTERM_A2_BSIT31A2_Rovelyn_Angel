using Microsoft.AspNetCore.Mvc;

[HttpPost]
public async Task<IActionResult> PullOutCopy(int copyId, string reason)
{
    var copy = await _context.BookCopies.FindAsync(copyId);
    if (copy != null)
    {
        copy.PulloutDate = DateTime.Now;
        copy.PulloutReason = reason;
        await _context.SaveChangesAsync();
    }
    return RedirectToAction("Details", new { id = copy.BookId });
}
