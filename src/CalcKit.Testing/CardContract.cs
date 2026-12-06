using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace CalcKit.Testing;

/// <summary>
/// Renders every card of the catalog, so a new card is tested without writing a new test.
/// A calculator adds its own regression cases in its subclass, with the helpers below and those of CardTestContext.
/// </summary>
public abstract class CardContract<TCalculator> : CardTestContext<TCalculator>
    where TCalculator : ICalculatorUnderTest
{

    public static TheoryData<string> CardIds()
    {
        var ids = new TheoryData<string>();

        foreach (CardEntry entry in TCalculator.Options.Catalog.All)
        {
            ids.Add(entry.Id);
        }

        return ids;
    }

    /// <summary>
    /// Values that a hand-edited link could contain. None of them may break a card.
    /// </summary>
    private static readonly string[] HostileValues =
    [
        "", "abc", "-1", "0", "1e308", "1e-320", "1e400", "NaN", "Infinity", "∞", "dBµV", TCalculator.EnumValueExample, "999",
    ];

    [Theory]
    [MemberData(nameof(CardIds))]
    public void ACardHasNoHeadingOfItsOwn(string cardId)
    {
        // The page draws the heading from the catalog, so a second one in the card would show twice.
        CardEntry entry = TCalculator.Options.Catalog.All.Single(card => card.Id == cardId);

        IRenderedComponent<DynamicComponent> card = RenderCard(entry);

        Assert.Empty(card.FindAll("h2"));
    }

    [Theory]
    [MemberData(nameof(CardIds))]
    public void EveryCardCanBeShared(string cardId)
    {
        CardEntry entry = TCalculator.Options.Catalog.All.Single(card => card.Id == cardId);

        Assert.True(entry.ComponentType.IsAssignableTo(typeof(IShareableCard)), $"{cardId} has no share link.");
    }

    /// <summary>
    /// Every number in the link is doubled and loaded into a new card. Saving that card must give
    /// exactly the changed values back. This finds an input that is saved under one name and loaded
    /// under another, or not loaded at all.
    /// </summary>
    [Theory]
    [MemberData(nameof(CardIds))]
    public void ChangedInputsComeBackFromTheLink(string cardId)
    {
        CardEntry entry = TCalculator.Options.Catalog.All.Single(card => card.Id == cardId);
        Dictionary<string, string> saved = ReadPairs(SaveInputs(RenderCard(entry)));

        var changed = new ShareValues();

        foreach ((string name, string value) in saved)
        {
            // "0" and "1" can be switches (ShareValues.FromBool), which have no doubled value.
            changed[name] = value is not ("0" or "1") && double.TryParse(value, System.Globalization.CultureInfo.InvariantCulture, out double number)
                ? (number * 2).ToString(System.Globalization.CultureInfo.InvariantCulture)
                : value;
        }

        IRenderedComponent<DynamicComponent> secondCard = RenderCard(entry);
        LoadInputs(secondCard, changed);

        Assert.Equal(ReadPairs(changed.ToText()), ReadPairs(SaveInputs(secondCard)));
    }

    /// <summary>
    /// Each input of a card gets each hostile value, one after the other. The card must neither throw
    /// nor fail to render. It may only show an error message.
    /// </summary>
    [Theory]
    [MemberData(nameof(CardIds))]
    public void HostileValuesInALinkDoNotBreakTheCard(string cardId)
    {
        CardEntry entry = TCalculator.Options.Catalog.All.Single(card => card.Id == cardId);
        IEnumerable<string> names = ReadPairs(SaveInputs(RenderCard(entry))).Keys;

        foreach (string name in names)
        {
            foreach (string hostileValue in HostileValues)
            {
                IRenderedComponent<DynamicComponent> card = RenderCard(entry);

                Exception? exception = Record.Exception(() => LoadInputs(card, new ShareValues { [name] = hostileValue }));

                Assert.True(exception is null, $"{cardId}: {name}={hostileValue} throws {exception?.GetType().Name}: {exception?.Message}");
                AssertNoBrokenNumber(card, $"{cardId}: {name}={hostileValue}");
            }
        }
    }

    /// <summary>
    /// Every option of every select can be chosen and chosen back, as in the browser. The select gets the value of the
    /// option and afterwards shows it. An option without a value (Blazor drops value="@false") fails here.
    /// </summary>
    [Theory]
    [MemberData(nameof(CardIds))]
    public void EverySelectCanBeSwitchedBackAndForth(string cardId)
    {
        CardEntry entry = TCalculator.Options.Catalog.All.Single(card => card.Id == cardId);
        IRenderedComponent<DynamicComponent> card = RenderCard(entry);

        for (int index = 0; index < card.FindAll("select").Count; index++)
        {
            var options = card.FindAll("select")[index].QuerySelectorAll("option").ToList();
            string first = options[0].GetAttribute("value") ?? "";

            foreach (var option in options)
            {
                Assert.True(option.HasAttribute("value"), $"{cardId}: an option \"{option.TextContent.Trim()}\" has no value.");
            }

            foreach (string value in options.Skip(1).Select(option => option.GetAttribute("value")!).Append(first))
            {
                card.FindAll("select")[index].Change(value);
                Assert.Equal(value, card.FindAll("select")[index].GetAttribute("value"));
            }
        }
    }

    // ---------- Helpers ----------

    /// <summary>
    /// The card renders and no result or chart shows a broken number. The inputs themselves may hold
    /// "NaN". So only the results and the charts are searched.
    /// </summary>
    protected static void AssertNoBrokenNumber(IRenderedComponent<DynamicComponent> card, string context)
    {
        Assert.NotEmpty(card.Markup);

        IEnumerable<string> shown = card.FindAll(".result-group .value").Select(cell => cell.TextContent)
            .Concat(card.FindAll("svg").Select(chart => chart.OuterHtml));

        foreach (string text in shown)
        {
            Assert.False(text.Contains("NaN") || text.Contains("Infinity"), $"{context} shows a broken number: {text}");
        }
    }

    private static Dictionary<string, string> ReadPairs(string text)
    {
        return text.Split('&', StringSplitOptions.RemoveEmptyEntries)
            .Select(pair => pair.Split('=', 2))
            .ToDictionary(parts => Uri.UnescapeDataString(parts[0]), parts => Uri.UnescapeDataString(parts[1]));
    }
}
