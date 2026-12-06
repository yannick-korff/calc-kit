using Bunit;
using Microsoft.Extensions.DependencyInjection;

namespace CalcKit.Testing;

public abstract class NavigationShellContract<TCalculator> : BunitContext
    where TCalculator : ICalculatorUnderTest
{
    protected NavigationShellContract()
    {
        // The bar only registers its keys in the browser, which needs no answer in a test.
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddCalcKit(TCalculator.Options);
    }

    [Fact]
    public async Task ThePathShowsTheSelectedCard()
    {
        IRenderedComponent<NavigationShell> bar = Render<NavigationShell>();
        CardNavigator navigator = Services.GetRequiredService<CardNavigator>();

        Assert.Equal("~/" + TCalculator.Options.Id, PathText(bar));

        await bar.InvokeAsync(() => navigator.SelectAsync(TCalculator.FirstCard));

        CardEntry card = TCalculator.Options.Catalog.Find(TCalculator.FirstCard)!;
        Assert.Equal($"~/{TCalculator.Options.Id}/{card.Group}/{card.Id}", PathText(bar));
    }

    private static string PathText(IRenderedComponent<NavigationShell> bar)
    {
        return string.Concat(bar.Find(".nav-path").TextContent.Where(character => !char.IsWhiteSpace(character)));
    }
}
