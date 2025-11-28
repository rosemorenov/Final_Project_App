using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CardManager.Data;
using CardManager.Models;

namespace CardManager.Pages.Decks
{
    public class AddCardModel : PageModel
    {
        private readonly CardCollectionContext _context;

        public AddCardModel(CardCollectionContext context)
        {
            _context = context;
        }

        public Deck Deck { get; set; }
        public List<Card> AllCards { get; set; }

        [BindProperty]
        public int SelectedCardId { get; set; }

        [BindProperty]
        public int Quantity { get; set; }

        public IActionResult OnGet(int id)
        {
            Deck = _context.Decks.Find(id);
            if (Deck == null)
                return NotFound();

            AllCards = _context.Cards.OrderBy(c => c.Name).ToList();

            return Page();
        }

        public IActionResult OnPost(int id)
        {
            var deck = _context.Decks.Find(id);
            if (deck == null)
                return NotFound();

            var existing = _context.DeckCards
                .FirstOrDefault(dc => dc.DeckId == id && dc.CardId == SelectedCardId);

            if (existing == null)
            {
                _context.DeckCards.Add(new DeckCard
                {
                    DeckId = id,
                    CardId = SelectedCardId,
                    Quantity = Quantity
                });
            }
            else
            {
                existing.Quantity += Quantity;
            }

            _context.SaveChanges();

            return RedirectToPage("Details", new { id });
        }
    }
}