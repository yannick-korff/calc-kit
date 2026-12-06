using Microsoft.Extensions.DependencyInjection;
using CalcKit.Web.Navigation;

namespace CalcKit.Web;

public static class CalcKitServices
{
    /// <summary>
    /// The app only calculates in the browser and loads no data. Its services are the options, the card catalog
    /// and the navigation between the cards, which the page and the bar at the top share.
    /// </summary>
    public static IServiceCollection AddCalcKit(this IServiceCollection services, CalcKitOptions options)
    {
        services.AddSingleton(options);
        services.AddSingleton(options.Catalog);
        services.AddSingleton<CardNavigator>();
        return services;
    }
}
