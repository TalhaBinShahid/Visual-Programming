using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Controllers
{
    public class IssueRecordsController : Controller
    {
        private readonly LibraryDbContext _context;

        public IssueRecordsController(LibraryDbContext context)
        {
            _context = context;
        }

        // GET: IssueRecords
        public async Task<IActionResult> Index(string status)
        {
            ViewData["StatusFilter"] = status;

            var issueRecords = _context.IssueRecords
                .Include(i => i.Book)
                .Include(i => i.Member)
                .AsQueryable();

            if (!String.IsNullOrEmpty(status))
            {
                issueRecords = issueRecords.Where(i => i.Status == status);
            }

            return View(await issueRecords.OrderByDescending(i => i.IssueDate).ToListAsync());
        }

        // GET: IssueRecords/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var issueRecord = await _context.IssueRecords
                .Include(i => i.Book)
                .Include(i => i.Member)
                .FirstOrDefaultAsync(m => m.IssueRecordId == id);

            if (issueRecord == null)
            {
                return NotFound();
            }

            return View(issueRecord);
        }

        // GET: IssueRecords/Create (Issue Book)
        public IActionResult Create()
        {
            ViewData["BookId"] = new SelectList(_context.Books.Where(b => b.AvailableCopies > 0), "BookId", "Title");
            ViewData["MemberId"] = new SelectList(_context.Members.Where(m => m.IsActive), "MemberId", "FullName");
            return View();
        }

        // POST: IssueRecords/Create (Issue Book)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IssueRecordId,BookId,MemberId,IssueDate,DueDate,Notes")] IssueRecord issueRecord)
        {
            if (ModelState.IsValid)
            {
                var book = await _context.Books.FindAsync(issueRecord.BookId);
                
                if (book == null || book.AvailableCopies <= 0)
                {
                    TempData["ErrorMessage"] = "Book is not available for issue.";
                    ViewData["BookId"] = new SelectList(_context.Books.Where(b => b.AvailableCopies > 0), "BookId", "Title", issueRecord.BookId);
                    ViewData["MemberId"] = new SelectList(_context.Members.Where(m => m.IsActive), "MemberId", "FullName", issueRecord.MemberId);
                    return View(issueRecord);
                }

                issueRecord.Status = "Issued";
                issueRecord.IssueDate = DateTime.Now;
                issueRecord.DueDate = DateTime.Now.AddDays(14); // 14 days loan period

                book.AvailableCopies--;
                
                _context.Add(issueRecord);
                _context.Update(book);
                await _context.SaveChangesAsync();
                
                TempData["SuccessMessage"] = "Book issued successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewData["BookId"] = new SelectList(_context.Books.Where(b => b.AvailableCopies > 0), "BookId", "Title", issueRecord.BookId);
            ViewData["MemberId"] = new SelectList(_context.Members.Where(m => m.IsActive), "MemberId", "FullName", issueRecord.MemberId);
            return View(issueRecord);
        }

        // GET: IssueRecords/Return/5
        public async Task<IActionResult> Return(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var issueRecord = await _context.IssueRecords
                .Include(i => i.Book)
                .Include(i => i.Member)
                .FirstOrDefaultAsync(m => m.IssueRecordId == id);

            if (issueRecord == null)
            {
                return NotFound();
            }

            if (issueRecord.Status == "Returned")
            {
                TempData["ErrorMessage"] = "This book has already been returned.";
                return RedirectToAction(nameof(Index));
            }

            // Calculate fine if overdue
            if (DateTime.Now > issueRecord.DueDate)
            {
                var daysOverdue = (DateTime.Now - issueRecord.DueDate).Days;
                issueRecord.FineAmount = daysOverdue * 5; // $5 per day fine
            }

            return View(issueRecord);
        }

        // POST: IssueRecords/Return/5
        [HttpPost, ActionName("Return")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReturnConfirmed(int id, string notes)
        {
            var issueRecord = await _context.IssueRecords
                .Include(i => i.Book)
                .FirstOrDefaultAsync(m => m.IssueRecordId == id);

            if (issueRecord == null)
            {
                return NotFound();
            }

            issueRecord.ReturnDate = DateTime.Now;
            issueRecord.Status = "Returned";
            issueRecord.Notes = notes;

            // Calculate fine if overdue
            if (DateTime.Now > issueRecord.DueDate)
            {
                var daysOverdue = (DateTime.Now - issueRecord.DueDate).Days;
                issueRecord.FineAmount = daysOverdue * 5; // $5 per day fine
            }

            // Increase available copies
            if (issueRecord.Book != null)
            {
                issueRecord.Book.AvailableCopies++;
                _context.Update(issueRecord.Book);
            }

            _context.Update(issueRecord);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Book returned successfully!";
            
            if (issueRecord.FineAmount > 0)
            {
                TempData["InfoMessage"] = $"Fine amount: ${issueRecord.FineAmount}";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: IssueRecords/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var issueRecord = await _context.IssueRecords.FindAsync(id);
            if (issueRecord == null)
            {
                return NotFound();
            }

            ViewData["BookId"] = new SelectList(_context.Books, "BookId", "Title", issueRecord.BookId);
            ViewData["MemberId"] = new SelectList(_context.Members, "MemberId", "FullName", issueRecord.MemberId);
            return View(issueRecord);
        }

        // POST: IssueRecords/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IssueRecordId,BookId,MemberId,IssueDate,DueDate,ReturnDate,Status,FineAmount,Notes")] IssueRecord issueRecord)
        {
            if (id != issueRecord.IssueRecordId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(issueRecord);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Issue record updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!IssueRecordExists(issueRecord.IssueRecordId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["BookId"] = new SelectList(_context.Books, "BookId", "Title", issueRecord.BookId);
            ViewData["MemberId"] = new SelectList(_context.Members, "MemberId", "FullName", issueRecord.MemberId);
            return View(issueRecord);
        }

        // GET: IssueRecords/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var issueRecord = await _context.IssueRecords
                .Include(i => i.Book)
                .Include(i => i.Member)
                .FirstOrDefaultAsync(m => m.IssueRecordId == id);

            if (issueRecord == null)
            {
                return NotFound();
            }

            return View(issueRecord);
        }

        // POST: IssueRecords/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var issueRecord = await _context.IssueRecords.FindAsync(id);
            if (issueRecord != null)
            {
                _context.IssueRecords.Remove(issueRecord);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Issue record deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool IssueRecordExists(int id)
        {
            return _context.IssueRecords.Any(e => e.IssueRecordId == id);
        }
    }
}
