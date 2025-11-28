using System;
using System.Collections.Generic;

namespace CardManager.Models
{
    public class Deck
    {
        public int DeckId { get; set; }
        public string DeckName { get; set; } = default!;
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        public ICollection<DeckCard> DeckCards { get; set; } = new List<DeckCard>();
    }
}