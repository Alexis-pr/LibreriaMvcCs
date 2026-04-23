using AdminLibrary.Data;
using AdminLibrary.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdminLibrary.Controllers;

[Authorize]
public class LoanController : Controller
{
    private readonly AppDbContext _context;

    public LoanController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var isAdmin = User.IsInRole("Admin");
        List<Loan> loans;

        if (isAdmin)
        {
            // Admin ve TODOS los préstamos
            loans = _context.Loans
                .Include(l => l.Book)
                .Include(l => l.User)
                .OrderByDescending(l => l.LoanDate)
                .ToList();
        }
        else
        {
            var userId = int.Parse(User.FindFirst("UserId")!.Value);
            loans = _context.Loans
                .Include(l => l.Book)
                .Include(l => l.User)
                .Where(l => l.UserId == userId)
                .OrderByDescending(l => l.LoanDate)
                .ToList();
        }

        ViewBag.IsAdmin = isAdmin;
        return View(loans);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var isAdmin = User.IsInRole("Admin");

        // Admin puede seleccionar usuario y libro
        if (isAdmin)
        {
            ViewBag.Users = _context.Users.OrderBy(u => u.Username).ToList();
            ViewBag.Books = _context.Books.Where(b => b.Stock > 0).ToList();
        }
        else
        {
            var userId = int.Parse(User.FindFirst("UserId")!.Value);
            var prestadosIds = _context.Loans
                .Where(l => l.UserId == userId)
                .Select(l => l.BookId).ToList();
            ViewBag.Books = _context.Books
                .Where(b => b.Stock > 0 && !prestadosIds.Contains(b.Id))
                .ToList();
        }

        ViewBag.IsAdmin = isAdmin;
        return View();
    }

    [HttpPost]
    public IActionResult Create(int bookId, int? selectedUserId)
    {
        var isAdmin = User.IsInRole("Admin");
        int userId;

        if (isAdmin && selectedUserId.HasValue)
            userId = selectedUserId.Value;
        else
            userId = int.Parse(User.FindFirst("UserId")!.Value);

        var existing = _context.Loans
            .FirstOrDefault(l => l.UserId == userId && l.BookId == bookId);

        if (existing != null)
        {
            TempData["Error"] = "Este usuario ya tiene este libro prestado.";
            return RedirectToAction("Create");
        }

        var book = _context.Books.FirstOrDefault(b => b.Id == bookId);
        if (book == null) return NotFound();

        if (book.Stock <= 0)
        {
            TempData["Error"] = "No hay stock disponible.";
            return RedirectToAction("Create");
        }

        _context.Loans.Add(new Loan
        {
            UserId = userId,
            BookId = bookId,
            LoanDate = DateTime.Now
        });
        book.Stock -= 1;
        _context.SaveChanges();

        TempData["Success"] = $"Préstamo de \"{book.Title}\" registrado.";
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Return(int id)
    {
        var isAdmin = User.IsInRole("Admin");
        var userId = int.Parse(User.FindFirst("UserId")!.Value);

        Loan? loan;
        if (isAdmin)
            loan = _context.Loans.Include(l => l.Book).FirstOrDefault(l => l.Id == id);
        else
            loan = _context.Loans.Include(l => l.Book).FirstOrDefault(l => l.Id == id && l.UserId == userId);

        if (loan == null) return NotFound();

        loan.Book.Stock += 1;
        _context.Loans.Remove(loan);
        _context.SaveChanges();

        TempData["Success"] = $"Libro \"{loan.Book.Title}\" devuelto.";
        return RedirectToAction("Index");
    }
}
