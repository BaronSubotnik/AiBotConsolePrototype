using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BotGeneralLib.Shared.Storage.Ef;

public sealed class TelegramBotDbContextFactory : IDesignTimeDbContextFactory<TelegramBotDbContext>
{
    public TelegramBotDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<TelegramBotDbContext>();
        optionsBuilder.UseSqlite(@"Data Source=E:\RiderProj\AiBotConsolePrototype\test.db");

        return new TelegramBotDbContext(optionsBuilder.Options);
    }
}
