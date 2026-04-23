using AdminLibrary.Models;
using AdminLibrary.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminLibrary.Controllers;

[Authorize]
public class BookController : Controller
{
    private readonly IBookService _bookService;

    public BookController(IBookService bookService)
    {
        _bookService = bookService;
    }

    public IActionResult Index()
    {
        var books = _bookService.GetAll();
        return View(books);
    }
    
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }
    
    [HttpPost]
    public IActionResult Create(Book book)
    {
        _bookService.Add(book);
        return RedirectToAction("Index");
    }
    
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var book = _bookService.GetById(id);
        return View(book);
    }
    
    [HttpPost]
    public IActionResult Edit(Book book)
    {
        _bookService.Update(book);
        return RedirectToAction("Index");
    }
    
  
    [HttpPost]
    public IActionResult Delete(int id)
    {
        _bookService.Delete(id);
        return RedirectToAction("Index");
    }
    
    
    
}