using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

#nullable disable

namespace CardManager.Migrations
{
    [DbContext(typeof(CardCollectionContext))]
    public class CardCollectionContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
            modelBuilder
                .HasAnnotation("ProductVersion", "8.0.0");

            modelBuilder.Entity("CardManager.Models.Card", entity =>
            {
                entity.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");

                entity.Property<string>("Name").IsRequired().HasColumnType("TEXT");
                entity.Property<string>("CardSet").IsRequired().HasColumnType("TEXT");
                entity.Property<string>("Rarity").IsRequired().HasColumnType("TEXT");
                entity.Property<string>("ManaCost").IsRequired().HasColumnType("TEXT");
                entity.Property<string>("CardType").IsRequired().HasColumnType("TEXT");
                entity.Property<string>("ImageFileName").IsRequired().HasColumnType("TEXT");

                entity.Property<string>("SubType").HasColumnType("TEXT");
                entity.Property<string>("Power").HasColumnType("TEXT");
                entity.Property<decimal?>("Value").HasColumnType("REAL");
                entity.Property<int?>("Quantity").HasColumnType("INTEGER");

                entity.HasKey("Id");
                entity.ToTable("Cards");
            });

            modelBuilder.Entity("CardManager.Models.Deck", entity =>
            {
                entity.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");

                entity.Property<string>("DeckName")
                    .IsRequired()
                    .HasColumnType("TEXT");

                entity.HasKey("Id");
                entity.ToTable("Decks");
            });

            modelBuilder.Entity("CardManager.Models.DeckCard", entity =>
            {
                entity.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");

                entity.Property<int>("DeckId").HasColumnType("INTEGER");
                entity.Property<int>("CardId").HasColumnType("INTEGER");

                entity.HasKey("Id");
                entity.HasIndex("DeckId");
                entity.HasIndex("CardId");

                entity.ToTable("DeckCards");
            });
        }
    }
}