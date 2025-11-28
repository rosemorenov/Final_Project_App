using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CardManager.Data;
using CardManager.Models;

namespace CardManager.Pages.Decks
{
    public class RemoveCardModel : PageModel
    {
        private readonly CardCollectionContext _context;

        public RemoveCardModel(CardCollectionContext context)
        {
            _context = context;
        }

        [BindProperty]
        public DeckCard DeckCard { get; set; }

        public IActionResult OnGet(int id)
        {
            DeckCard = _context.DeckCards
                .Include(dc => dc.Card)
                .Include(dc => dc.Deck)
                .FirstOrDefault(dc => dc.DeckCardId == id);

            if (DeckCard == null)
                return NotFound();

            return Page();
        }

        public IActionResult OnPost()
        {
            var deckCard = _context.DeckCards
                .FirstOrDefault(dc => dc.DeckCardId == DeckCard.DeckCardId);

            if (deckCard == null)
                return NotFound();

            int deckId = deckCard.DeckId;

            _context.DeckCards.Remove(deckCard);
            _context.SaveChanges();

            return RedirectToPage("Details", new { id = deckId });
        }
    }
}