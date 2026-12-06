namespace CalcKit.Web.Navigation;

/// <summary>
/// One calculator card: its address on the page, its title, its group and its component.
/// </summary>
/// <remarks>
/// The ID is the anchor in the URL, for example "card-id" in …/#card-id,
/// so it should not change once the page is online, or saved links would break.
/// The title is the heading of the card on the page, and the search finds cards by it.
/// </remarks>
public sealed class CardEntry
{
    public CardEntry(string id, string title, string group, Type componentType, bool isWide = false)
    {
        Id = id;
        Title = title;
        Group = group;
        ComponentType = componentType;
        IsWide = isWide;
    }

    public string Id { get; }

    public string Title { get; }

    public string Group { get; }

    public Type ComponentType { get; }

    /// <summary>
    /// A tall card takes two columns of the page, and its content flows in two columns inside,
    /// so it gets about half as high. This applies only with at least two columns. On a phone the card has the full width anyway.
    /// A card counts as tall if it has a chart or is at least 900 px high in one column of a 1920 px wide window.
    /// </summary>
    public bool IsWide { get; }
}

/// <summary>
/// All cards of a calculator in the order of the page, grouped by topic. The page, the search, the path in the
/// header, the keyboard shortcuts and the phone menu all use this one catalog, so a new card is only added to it.
/// </summary>
/// <remarks>
/// Every calculator builds its catalog in its CalculatorApp class and hands it over with <see cref="CalcKitOptions"/>.
/// </remarks>
public sealed class CardCatalog
{
    public CardCatalog(IReadOnlyList<string> groups, IReadOnlyList<CardEntry> cards)
    {
        Groups = groups;
        All = cards;
    }

    /// <summary>
    /// The groups in the order of the page. The keys 1 to 9 jump to them, so there are at most nine.
    /// </summary>
    public IReadOnlyList<string> Groups { get; }

    public IReadOnlyList<CardEntry> All { get; }

    /// <summary>
    /// The card with this ID, or null if there is none, for example after a card was removed from an old link.
    /// </summary>
    public CardEntry? Find(string? cardId) => All.FirstOrDefault(entry => entry.Id == cardId);

    /// <summary>
    /// The cards whose title, ID or group contain every word of the query, ignoring case.
    /// A word may be any part of a word, so "volt dr" finds a card titled "Voltage drop".
    /// </summary>
    public IReadOnlyList<CardEntry> Search(string query)
    {
        string[] words = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        return All
            .Where(entry => words.All(word =>
                $"{entry.Title} {entry.Id} {entry.Group}".Contains(word, StringComparison.OrdinalIgnoreCase)))
            .ToList();
    }
}
