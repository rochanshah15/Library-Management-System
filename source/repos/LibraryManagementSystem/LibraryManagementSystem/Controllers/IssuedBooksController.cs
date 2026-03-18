using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using System.Security.Claims;

namespace LibraryManagementSystem.Controllers
{
    [Authorize]
    public class IssuedBooksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public IssuedBooksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: IssuedBooks
        public async Task<IActionResult> Index()
        {
            var issuedBooks = _context.IssuedBooks.Include(i => i.Book).AsQueryable();

            // If user is Student, show only their issued books
            if (User.IsInRole("Student"))
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                issuedBooks = issuedBooks.Where(i => i.UserId == userId);
            }

            return View(await issuedBooks.ToListAsync());
        }

        // GET: IssuedBooks/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var issuedBook = await _context.IssuedBooks
                .Include(i => i.Book)
                .FirstOrDefaultAsync(m => m.IssueId == id);

            if (issuedBook == null)
            {
                return NotFound();
            }

            // Students can only view their own issued books
            if (User.IsInRole("Student"))
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (issuedBook.UserId != userId)
                {
                    return Forbid();
                }
            }

            return View(issuedBook);
        }

        // GET: IssuedBooks/Create
        [Authorize(Roles = "Admin,Librarian")]
        public IActionResult Create()
        {
            // Only show books with available copies
            ViewData["BookId"] = new SelectList(_context.Books.Where(b => b.AvailableCopies > 0), "BookId", "Title");
            return View();
        }

        // POST: IssuedBooks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<IActionResult> Create([Bind("IssueId,BookId,UserId,UserName,IssueDate,DueDate")] IssuedBook issuedBook)
        {
            if (ModelState.IsValid)
            {
                // Check if book is available
                var book = await _context.Books.FindAsync(issuedBook.BookId);
                if (book == null || book.AvailableCopies <= 0)
                {
                    TempData["Error"] = "Book is not available for issue.";
                    ViewData["BookId"] = new SelectList(_context.Books.Where(b => b.AvailableCopies > 0), "BookId", "Title", issuedBook.BookId);
                    return View(issuedBook);
                }

                // Set default values
                issuedBook.Status = "Issued";
                issuedBook.Fine = 0;

                // Reduce available copies
                book.AvailableCopies--;

                _context.Add(issuedBook);
                _context.Update(book);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Book issued successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewData["BookId"] = new SelectList(_context.Books.Where(b => b.AvailableCopies > 0), "BookId", "Title", issuedBook.BookId);
            return View(issuedBook);
        }

        // GET: IssuedBooks/Return/5
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<IActionResult> Return(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var issuedBook = await _context.IssuedBooks
                .Include(i => i.Book)
                .FirstOrDefaultAsync(m => m.IssueId == id);

            if (issuedBook == null)
            {
                return NotFound();
            }

            if (issuedBook.Status == "Returned")
            {
                TempData["Error"] = "Book has already been returned.";
                return RedirectToAction(nameof(Index));
            }

            return View(issuedBook);
        }

        // POST: IssuedBooks/Return/5
        [HttpPost, ActionName("Return")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<IActionResult> ReturnConfirmed(int id, DateTime returnDate)
        {
            var issuedBook = await _context.IssuedBooks
                .Include(i => i.Book)
                .FirstOrDefaultAsync(m => m.IssueId == id);

            if (issuedBook == null)
            {
                return NotFound();
            }

            if (issuedBook.Status == "Returned")
            {
                TempData["Error"] = "Book has already been returned.";
                return RedirectToAction(nameof(Index));
            }

            // Set return date and status
            issuedBook.ReturnDate = returnDate;
            issuedBook.Status = "Returned";

            // Calculate fine
            issuedBook.CalculateFine();

            // Increase available copies
            if (issuedBook.Book != null)
            {
                issuedBook.Book.AvailableCopies++;
                _context.Update(issuedBook.Book);
            }

            _context.Update(issuedBook);
            await _context.SaveChangesAsync();

            if (issuedBook.Fine > 0)
            {
                TempData["Warning"] = $"Book returned successfully! Fine amount: ?{issuedBook.Fine}";
            }
            else
            {
                TempData["Success"] = "Book returned successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: IssuedBooks/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var issuedBook = await _context.IssuedBooks
                .Include(i => i.Book)
                .FirstOrDefaultAsync(m => m.IssueId == id);

            if (issuedBook == null)
            {
                return NotFound();
            }

            return View(issuedBook);
        }

        // POST: IssuedBooks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var issuedBook = await _context.IssuedBooks.FindAsync(id);
            if (issuedBook != null)
            {
                _context.IssuedBooks.Remove(issuedBook);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Issued book record deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool IssuedBookExists(int id)
        {
            return _context.IssuedBooks.Any(e => e.IssueId == id);
        }
    }
}
