using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Szabo_Brigitta_Lab2.Data;
using Szabo_Brigitta_Lab2.Models;

namespace Szabo_Brigitta_Lab2.Pages.Members
{
    [Authorize(Roles = "Admin")]

    public class IndexModel : PageModel
    {
        private readonly Szabo_Brigitta_Lab2.Data.Szabo_Brigitta_Lab2Context _context;

        public IndexModel(Szabo_Brigitta_Lab2.Data.Szabo_Brigitta_Lab2Context context)
        {
            _context = context;
        }

        public IList<Member> Member { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Member = await _context.Member.ToListAsync();
        }
    }
}
