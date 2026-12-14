using Microsoft.Extensions.DependencyInjection;
namespace BotGeneralLib.Shared;

public static class Di
{
    public static IServiceProvider Provider { get; private set; } = null!;

    public static void Init(Action<IServiceCollection> configure)
    {
        var services = new ServiceCollection();
        configure(services);
        Provider = services.BuildServiceProvider();
    }
    
    public static T Get<T>() where T : notnull
    {
        if(Provider is null)
            throw new NullReferenceException("Не инициализирован");
        
        return Provider.GetService<T>()!;
    }

    public static T GetRequired<T>() where T : notnull
    {
        if(Provider is null)
            throw new NullReferenceException("Не инициализирован");
        
        return Provider.GetRequiredService<T>();
    }
}
