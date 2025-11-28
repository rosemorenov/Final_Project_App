using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CardManager.Data;
using CardManager.Models;

namespace CardManager.Pages.Cards
{
    public class IndexModel : PageModel
    {
        private readonly CardCollectionContext _context;

        public IList<Card> Cards { get; set; } = new List<Card>();

        public IndexModel(CardCollectionContext context)
        {
            _context = context;
        }

        public async Task OnGetAsync()
        {
            Cards = await _context.Cards.ToListAsync();
        }
    }
}
