using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace CalcKit.Testing;

/// <summary>
/// The whole app as the browser starts it: CalcKitApp with its router. A router without the assembly of calc-kit
/// or without the page for unknown addresses only fails here, not when building.
/// </summary>
public abstract class AppContract<TCalculator> : BunitContext
    where TCalculator : ICalculatorUnderTest
{
    protected AppContract()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddCalcKit(TCalculator.Options);
    }

    [Fact]
    public void TheStartPageShowsTheNameAndEveryCard()
    {
        IRenderedComponent<CalcKitApp> app = Render<CalcKitApp>();

        Assert.Equal(TCalculator.Options.Name, app.Find("h1").TextContent.Trim());
        Assert.Equal(TCalculator.Options.Catalog.All.Count, app.FindAll(".card-slot").Count);
    }

    [Fact]
    public void AnUnknownAddressShowsTheNotFoundPage()
    {
        Services.GetRequiredService<NavigationManager>().NavigateTo("no-such-page");

        IRenderedComponent<CalcKitApp> app = Render<CalcKitApp>();

        Assert.Contains("This page does not exist.", app.Markup);
        Assert.Empty(app.FindAll(".card-slot"));
    }
}
