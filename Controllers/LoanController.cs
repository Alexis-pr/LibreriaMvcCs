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

    public LoanController( AppDbContext context)
    {
        _context = context;
    }
    
    public IActionResult Index()
    {
        var userId = int.Parse(User.FindFirst("UserId")?.Value);

        var loans = _context.Loans
            .Include(l => l.Book)
            .Include(l => l.User)
            .Where(l => l.UserId == userId) // 🔥 FILTRO CRÍTICO
            .ToList();

        return View(loans);
    }
    
    [HttpGet]
    public IActionResult Create()
    {
        var books = _context.Books.ToList();
        return View(books);
    }

    [HttpPost]
    public IActionResult Create(int bookId)
    {
        var userIdClaim = User.FindFirst("UserId")?.Value;

        if (userIdClaim == null)
            return Unauthorized();

        int userId = int.Parse(userIdClaim);

        // 🔴 1. VALIDAR DUPLICADO
        var existingLoan = _context.Loans
            .FirstOrDefault(l => l.UserId == userId && l.BookId == bookId);

        if (existingLoan != null)
            return Content("Ya tienes este libro prestado");

        // 🔴 2. VALIDAR STOCK
        var book = _context.Books.FirstOrDefault(b => b.Id == bookId);

        if (book == null)
            return NotFound();

        if (book.Stock <= 0)
            return Content("No hay stock disponible");

        // 🔥 CREAR PRÉSTAMO
        var loan = new Loan
        {
            UserId = userId,
            BookId = bookId,
            LoanDate = DateTime.Now
        };

        // 🔥 DESCONTAR STOCK
        book.Stock -= 1;

        _context.Loans.Add(loan);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }
}
    
    
    
