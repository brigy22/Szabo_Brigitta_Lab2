using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Szabo_Brigitta_Lab2.Data;
using Szabo_Brigitta_Lab2.Models;

namespace Szabo_Brigitta_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Szabo_Brigitta_Lab2.Data.Szabo_Brigitta_Lab2Context _context;

        public IndexModel(Szabo_Brigitta_Lab2.Data.Szabo_Brigitta_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get; set; }
        public BookData BookD { get; set; }
        public int BookID { get; set; }
        public int CategoryID { get; set; }

        public string TitleSort { get; set; }
        public string AuthorSort { get; set; }

        public string CurrentFilter { get; set; }

        public async Task OnGetAsync(int? id, int? categoryID, string sortOrder, string searchString)
        {
            BookD = new BookData();

            // Opțiuni de sortare
            TitleSort = String.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
            AuthorSort = sortOrder == "author" ? "author_desc" : "author";

            CurrentFilter = searchString;

            // Interogare inițială
            BookD.Books = await _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .Include(b => b.BookCategories)
                    .ThenInclude(b => b.Category)
                .AsNoTracking()
                .ToListAsync();

            // 🔍 Filtrare (căutare după titlu sau autor - fără FullName)
            if (!String.IsNullOrEmpty(searchString))
            {
                string search = searchString.ToLower();
                BookD.Books = BookD.Books.Where(s =>
                    s.Title.ToLower().Contains(search) ||
                    s.Author.FirstName.ToLower().Contains(search) ||
                    s.Author.LastName.ToLower().Contains(search) ||
                    (s.Author.FirstName + " " + s.Author.LastName).ToLower().Contains(search)
                ).ToList();
            }

            // Selectare carte pentru afișarea categoriilor
            if (id != null)
            {
                BookID = id.Value;
                Book book = BookD.Books
                    .Where(i => i.ID == id.Value)
                    .Single();
                BookD.Categories = book.BookCategories.Select(s => s.Category);
            }

            // 🔽 Sortare
            switch (sortOrder)
            {
                case "title_desc":
                    BookD.Books = BookD.Books.OrderByDescending(s => s.Title).ToList();
                    break;

                case "author_desc":
                    BookD.Books = BookD.Books.OrderByDescending(s => s.Author.LastName)
                                             .ThenByDescending(s => s.Author.FirstName)
                                             .ToList();
                    break;

                case "author":
                    BookD.Books = BookD.Books.OrderBy(s => s.Author.LastName)
                                             .ThenBy(s => s.Author.FirstName)
                                             .ToList();
                    break;

                default:
                    BookD.Books = BookD.Books.OrderBy(s => s.Title).ToList();
                    break;
            }
        }
    }
}
