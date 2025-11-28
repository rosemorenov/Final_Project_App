using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CardManager.Data;
using CardManager.Models;

namespace CardManager.Pages.Decks
{
    public class CreateModel : PageModel
    {
        private readonly CardCollectionContext _context;

        public CreateModel(CardCollectionContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Deck Deck { get; set; }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            Deck.CreatedOn = DateTime.Now;

            _context.Decks.Add(Deck);
            _context.SaveChanges();

            return RedirectToPage("Index");
        }
    }
}