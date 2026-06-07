using bt.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace bt.Controllers
{
    public class BookController : Controller
    {
        private static List<Book> _books = new List<Book>
        {
            new Book { Id = 1, Name = "Clean Code", Price = 20 },
            new Book { Id = 2, Name = "ASP.NET MVC", Price = 15 },
            new Book { Id = 3, Name = "Design Pattern", Price = 25 }
        };

        public IActionResult Index()
        {
            return View(_books);
        }

        public IActionResult Detail(int id)
        {
            var book = _books.Find(b => b.Id == id);
            if (book == null) return NotFound();
            return View(book);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Book book)
        {
            if (!ModelState.IsValid)
            {
                return View(book);
            }

            book.Id = _books.Count + 1;
            _books.Add(book);
            ViewBag.Message = "Thêm thành công";
            return View(book);
        }
    }
}
