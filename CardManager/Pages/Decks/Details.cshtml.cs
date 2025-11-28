using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CardManager.Data;
using CardManager.Models;

namespace CardManager.Pages.Decks
{
    public class DetailsModel : PageModel
    {
        private readonly CardCollectionContext _context;

        public DetailsModel(CardCollectionContext context)
        {
            _context = context;
        }

        public Deck Deck { get; set; }

        public IActionResult OnGet(int id)
        {
            Deck = _context.Decks
                .Include(d => d.DeckCards)
                .ThenInclude(dc => dc.Card)
                .FirstOrDefault(d => d.DeckId == id);

            if (Deck == null)
                return NotFound();

            return Page();
        }
    }
}