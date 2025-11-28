using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CardManager.Data;
using CardManager.Models;
using System.Linq;

namespace CardManager.Pages.Cards
{
    public class EditModel : PageModel
    {
        private readonly CardCollectionContext _context;

        public EditModel(CardCollectionContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Card Card { get; set; }

        public IActionResult OnGet(int id)
        {
            Card = _context.Cards.FirstOrDefault(c => c.CardId == id);

            if (Card == null)
                return NotFound();

            return Page();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            var existingCard = _context.Cards.FirstOrDefault(c => c.CardId == Card.CardId);
            if (existingCard == null)
                return NotFound();

            existingCard.Name = Card.Name;
            existingCard.CardSet = Card.CardSet;
            existingCard.Rarity = Card.Rarity;
            existingCard.CardType = Card.CardType;
            existingCard.ManaCost = Card.ManaCost;
            existingCard.Value = Card.Value;
            existingCard.Quantity = Card.Quantity;

            _context.SaveChanges();

            return RedirectToPage("Index");
        }
    }
}