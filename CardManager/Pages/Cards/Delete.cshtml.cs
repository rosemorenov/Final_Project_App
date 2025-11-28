using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CardManager.Data;
using CardManager.Models;
using System.Linq;

namespace CardManager.Pages.Cards
{
    public class DeleteModel : PageModel
    {
        private readonly CardCollectionContext _context;

        public DeleteModel(CardCollectionContext context)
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
            var cardToDelete = _context.Cards.FirstOrDefault(c => c.CardId == Card.CardId);

            if (cardToDelete == null)
                return NotFound();

            _context.Cards.Remove(cardToDelete);
            _context.SaveChanges();

            return RedirectToPage("Index");
        }
    }
}