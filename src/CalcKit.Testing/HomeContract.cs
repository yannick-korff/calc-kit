using Bunit;
using Microsoft.Extensions.DependencyInjection;

namespace CalcKit.Testing;

public abstract class HomeContract<TCalculator> : BunitContext
    where TCalculator : ICalculatorUnderTest
{
    protected HomeContract()
    {
        // The page only reads the pins and the clipboard, which need no answer in a test.
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddCalcKit(TCalculator.Options);
    }

    [Fact]
    public void EveryCardIsOnThePageWithItsTitleAsHeading()
    {
        IRenderedComponent<Home> page = Render<Home>();

        foreach (CardEntry entry in TCalculator.Options.Catalog.All)
        {
            var headings = page.FindAll($"#{entry.Id} h2");

            Assert.Single(headings);
            Assert.Equal(entry.Title, headings[0].TextContent.Trim());
        }
    }

    [Fact]
    public void AClickIntoACardSelectsItAndOnlyIt()
    {
        IRenderedComponent<Home> page = Render<Home>();

        page.Find("#" + TCalculator.FirstCard).Click();
        page.Find("#" + TCalculator.SecondCard).Click();

        Assert.Contains("selected", page.Find("#" + TCalculator.SecondCard).ClassList);
        Assert.DoesNotContain("selected", page.Find("#" + TCalculator.FirstCard).ClassList);
        Assert.Single(page.FindAll(".card-slot.selected"));
    }

    [Theory]
    [InlineData("Copy link to")]
    [InlineData("Share")]
    [InlineData("Pin")]
    public void TheButtonsOfACardSelectItToo(string buttonLabelStart)
    {
        IRenderedComponent<Home> page = Render<Home>();

        page.FindAll("#" + TCalculator.FirstCard + " .card-tool")
            .Single(button => button.GetAttribute("aria-label")!.StartsWith(buttonLabelStart))
            .Click();

        Assert.Equal(TCalculator.FirstCard, page.Find(".card-slot.selected").Id);
    }

    [Theory]
    [InlineData(" .card input")]
    [InlineData(" .card-tool[aria-label^='Share']")]
    [InlineData(" .card-tool[aria-label^='Copy link to']")]
    public void TheAddressNamesOnlyTheSelectedCard(string clickedElementInCard)
    {
        IRenderedComponent<Home> page = Render<Home>();

        page.Find("#" + TCalculator.FirstCard + clickedElementInCard).Click();

        // Also after "share", the address names only the card and not the link with all inputs.
        var addressChange = JSInterop.Invocations["history.replaceState"].Last();
        Assert.Equal("#" + TCalculator.FirstCard, addressChange.Arguments[2]);
    }
}
