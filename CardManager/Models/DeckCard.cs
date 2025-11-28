using System.Collections.Generic;

namespace CardManager.Models
{
    public class DeckCard
    {
        public int DeckCardId { get; set; }

        public int DeckId { get; set; }
        public Deck Deck { get; set; } = default!;

        public int CardId { get; set; }
        public Card Card { get; set; } = default!;

        public int Quantity { get; set; } = 1;
    }
}