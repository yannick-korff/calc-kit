using System.Text.RegularExpressions;
using Bunit;
using Microsoft.Extensions.DependencyInjection;

namespace CalcKit.Testing;

/// <summary>
/// The title of the tab follows the selected card, like the address. Without a selected card, it is the title of the home page.
/// </summary>
public abstract class PageTitleContract<TCalculator> : BunitContext
    where TCalculator : ICalculatorUnderTest
{
    protected PageTitleContract()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddCalcKit(TCalculator.Options);
    }

    [Fact]
    public async Task SelectingACardPutsItsTitleFirst()
    {
        CardNavigator navigator = Services.GetRequiredService<CardNavigator>();

        await navigator.SelectAsync(TCalculator.FirstCard);

        Assert.Equal($"{TCalculator.Options.Catalog.Find(TCalculator.FirstCard)!.Title} – {TCalculator.Options.Name}", LastTitle());
    }

    [Fact]
    public async Task ATitleIsSetOnceAndFollowsTheNextCard()
    {
        CardNavigator navigator = Services.GetRequiredService<CardNavigator>();

        await navigator.SelectAsync(TCalculator.FirstCard);
        await navigator.SelectAsync(TCalculator.FirstCard);
        await navigator.SelectAsync(TCalculator.SecondCard);

        Assert.Equal(2, JSInterop.Invocations["calcKitNavigation.setTitle"].Count);
        Assert.Equal($"{TCalculator.Options.Catalog.Find(TCalculator.SecondCard)!.Title} – {TCalculator.Options.Name}", LastTitle());
    }

    [Fact]
    public void WithoutASelectedCardTheHomeTitleHolds()
    {
        Assert.Equal(TCalculator.Options.HomeTitle, Services.GetRequiredService<CardNavigator>().TitleFor(null));
        Assert.Null(Services.GetRequiredService<CardNavigator>().SelectedCard);
        Assert.Empty(JSInterop.Invocations["calcKitNavigation.setTitle"]);
    }

    /// <summary>
    /// A tab shows about 60 characters before it cuts the title off, and a search result about the same.
    /// </summary>
    [Fact]
    public void TheHomeTitleIsShortAndNamesTheApp()
    {
        string homeTitle = TCalculator.Options.HomeTitle;

        Assert.True(homeTitle.Length < 60, homeTitle);
        Assert.StartsWith($"{TCalculator.Options.Name} – ", homeTitle);
    }

    /// <summary>
    /// index.html shows the title before the app has loaded, and a link preview reads og:title from it.
    /// Both must say the same as the app.
    /// </summary>
    [Fact]
    public void IndexHtmlHasTheHomeTitleAndALinkPreview()
    {
        string html = File.ReadAllText(FindIndexHtml());

        Assert.Contains($"<title>{TCalculator.Options.HomeTitle}</title>", html);
        Assert.Contains($"<meta property=\"og:title\" content=\"{TCalculator.Options.HomeTitle}\" />", html);
        Assert.Contains("<meta property=\"og:type\" content=\"website\" />", html);
        Assert.Matches(new Regex("<meta property=\"og:url\" content=\"https://[^\"]+/\" />"), html);

        string description = Regex.Match(html, "<meta name=\"description\" content=\"([^\"]+)\" />").Groups[1].Value;
        Assert.NotEmpty(description);
        Assert.Contains($"<meta property=\"og:description\" content=\"{description}\" />", html);
    }

    private string LastTitle()
    {
        return (string)JSInterop.Invocations["calcKitNavigation.setTitle"][^1].Arguments[0]!;
    }

    /// <summary>
    /// The index.html of the web project, searched from the folder of the test upwards.
    /// </summary>
    private static string FindIndexHtml()
    {
        string relative = Path.Combine(TCalculator.WebProject, "wwwroot", "index.html");

        for (DirectoryInfo? directory = new(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            string candidate = Path.Combine(directory.FullName, relative);

            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        throw new FileNotFoundException($"{relative} was not found above the test folder.");
    }
}
