using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CardManager.Data;
using CardManager.Models;

namespace CardManager.Pages.Decks
{
    public class IndexModel : PageModel
    {
        private readonly CardCollectionContext _context;

        public IndexModel(CardCollectionContext context)
        {
            _context = context;
        }

        public IList<Deck> Decks { get; set; }

        public void OnGet()
        {
            Decks = _context.Decks
                .Include(d => d.DeckCards)
                .ThenInclude(dc => dc.Card)
                .OrderBy(d => d.DeckName)
                .ToList();
        }
    }
}