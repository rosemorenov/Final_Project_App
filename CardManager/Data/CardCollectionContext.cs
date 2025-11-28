using Microsoft.EntityFrameworkCore;
using CardManager.Models;

namespace CardManager.Data
{
    public class CardCollectionContext : DbContext
    {
        public CardCollectionContext(DbContextOptions<CardCollectionContext> options)
            : base(options)
        {
        }

        public DbSet<Card> Cards { get; set; } = default!;
        public DbSet<Deck> Decks { get; set; } = default!;
        public DbSet<DeckCard> DeckCards { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<DeckCard>()
                .HasOne(dc => dc.Deck)
                .WithMany(d => d.DeckCards)
                .HasForeignKey(dc => dc.DeckId);

            modelBuilder.Entity<DeckCard>()
                .HasOne(dc => dc.Card)
                .WithMany(c => c.DeckCards)
                .HasForeignKey(dc => dc.CardId);
        }
    }
}