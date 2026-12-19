using BotGeneralLib.Shared.Storage.Ef.Tables;
using Microsoft.EntityFrameworkCore;
namespace BotGeneralLib.Shared.Storage.Ef;

public sealed class TelegramBotDbContext : DbContext
{
    public DbSet<Person> Persons { get; set; }
    public DbSet<Message> Messages { get; set; }

    public TelegramBotDbContext(DbContextOptions<TelegramBotDbContext> options) : base(options) {}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Person>(options => {
            options.HasKey(p => p.PersonId);
            
            
            options.Property(p => p.FirstName).IsRequired();
            
            options.HasMany(h => h.Messages).WithOne(w => w.Person).HasForeignKey(h => h.ChatId).HasPrincipalKey(p => p.ChatId).OnDelete(DeleteBehavior.Cascade);
            options.Property(p => p.IsMuted).HasDefaultValue(false);
            options.Property(p => p.TelegramUserId).IsRequired();
        });

        modelBuilder.Entity<Message>(options => {
            options.HasKey(m => m.MessageId);
            options.Property(p => p.Role).HasConversion<String>().IsRequired();
        });
    }
}
