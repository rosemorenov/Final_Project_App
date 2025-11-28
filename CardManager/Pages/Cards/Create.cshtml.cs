using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CardManager.Data;
using CardManager.Models;

namespace CardManager.Pages.Cards
{
    public class CreateModel : PageModel
    {
        private readonly CardCollectionContext _context;

        public CreateModel(CardCollectionContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Card Card { get; set; }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            _context.Cards.Add(Card);
            _context.SaveChanges();

            return RedirectToPage("Index");
        }
    }
}