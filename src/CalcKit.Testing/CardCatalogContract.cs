namespace CalcKit.Testing;

public abstract class CardCatalogContract<TCalculator>
    where TCalculator : ICalculatorUnderTest
{
    [Fact]
    public void EveryCardHasItsOwnId()
    {
        IEnumerable<string> duplicates = TCalculator.Options.Catalog.All
            .GroupBy(entry => entry.Id)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key);

        Assert.Empty(duplicates);
    }

    [Fact]
    public void EveryCardBelongsToAKnownGroup()
    {
        IEnumerable<string> unknownGroups = TCalculator.Options.Catalog.All
            .Select(entry => entry.Group)
            .Where(group => !TCalculator.Options.Catalog.Groups.Contains(group));

        Assert.Empty(unknownGroups);
    }

    [Fact]
    public void TheNumberKeysReachEveryGroup()
    {
        // The keys 1 to 9 jump to the groups, so there can be at most nine.
        Assert.InRange(TCalculator.Options.Catalog.Groups.Count, 1, 9);
    }

    public static TheoryData<string, string> Searches()
    {
        var searches = new TheoryData<string, string>();

        foreach ((string query, string cardId) in TCalculator.Searches)
        {
            searches.Add(query, cardId);
        }

        return searches;
    }

    [Theory]
    [MemberData(nameof(Searches))]
    public void TheSearchFindsCardsByTitleIdOrGroup(string query, string expectedId)
    {
        Assert.Contains(TCalculator.Options.Catalog.Search(query), entry => entry.Id == expectedId);
    }

    [Fact]
    public void AnEmptySearchFindsAllCards()
    {
        Assert.Equal(TCalculator.Options.Catalog.All.Count, TCalculator.Options.Catalog.Search("  ").Count);
    }
}
