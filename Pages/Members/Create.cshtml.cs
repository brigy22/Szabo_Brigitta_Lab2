using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Szabo_Brigitta_Lab2.Data;
using Szabo_Brigitta_Lab2.Models;
using System.Threading.Tasks;

namespace Szabo_Brigitta_Lab2.Pages.Members
{
    public class CreateModel : PageModel
    {
        private readonly Szabo_Brigitta_Lab2Context _context;

        public CreateModel(Szabo_Brigitta_Lab2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Member Member { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Member.Add(Member);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
