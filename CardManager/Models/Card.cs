using System.Collections.Generic;

namespace CardManager.Models
{
    public class Card
    {
        public int CardId { get; set; }
        public string Name { get; set; } = default!;
        public string CardSet { get; set; } = default!;
        public string Rarity { get; set; } = default!;
        public string CardType { get; set; } = default!;
        public string ManaCost { get; set; } = default!;
        public string? SubType { get; set; }
        public string? Power { get; set; }
        public double Value { get; set; }
        public int Quantity { get; set; }
        public string ImageFileName { get; set; } = default!;
        public ICollection<DeckCard> DeckCards { get; set; } = new List<DeckCard>();
    }
}