using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CardManager.Data;
using CardManager.Models;

namespace CardManager.Pages.Decks
{
    public class DeleteModel : PageModel
    {
        private readonly CardCollectionContext _context;

        public DeleteModel(CardCollectionContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Deck Deck { get; set; }

        public IActionResult OnGet(int id)
        {
            Deck = _context.Decks
                .Include(d => d.DeckCards)
                .FirstOrDefault(d => d.DeckId == id);

            if (Deck == null)
                return NotFound();

            return Page();
        }

        public IActionResult OnPost()
        {
            var deckToDelete = _context.Decks
                .Include(d => d.DeckCards)
                .FirstOrDefault(d => d.DeckId == Deck.DeckId);

            if (deckToDelete == null)
                return NotFound();

            // Remove dependent DeckCards first (EF Core cascade may handle this, but we ensure it)
            _context.DeckCards.RemoveRange(deckToDelete.DeckCards);

            // Remove the deck
            _context.Decks.Remove(deckToDelete);

            _context.SaveChanges();

            return RedirectToPage("Index");
        }
    }
}