using CalcKit.Web.Navigation;

namespace CalcKit.Web;

/// <summary>
/// What a calculator tells the shared parts about itself: its name, its texts and its cards.
/// Every calculator fills one object in its CalculatorApp class, and Program.cs hands it to
/// <see cref="CalcKitServices.AddCalcKit"/>.
/// </summary>
/// <remarks>
/// <see cref="Id"/> and the card IDs in <see cref="Catalog"/> are part of saved links and pins,
/// so they must not change once the calculator is online.
/// </remarks>
public sealed class CalcKitOptions
{
    /// <summary>
    /// The name in the header and at the end of the tab title of a card.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The short name of the repository and of the address on GitHub Pages. The path in the bar starts with it
    /// (~/id/group/card), and the pinned cards are saved in the browser under "id.pinned".
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The title of the page without a selected card. index.html has the same text in its title element,
    /// so the tab and a search engine show it before the app has loaded. A test keeps both equal.
    /// </summary>
    public required string HomeTitle { get; init; }

    /// <summary>
    /// The line under the name in the header.
    /// </summary>
    public required string Subtitle { get; init; }

    /// <summary>
    /// The address of the GitHub icon in the header.
    /// </summary>
    public required string SourceUrl { get; init; }

    /// <summary>
    /// Two search words for the empty search field, as "word or word".
    /// </summary>
    public required string SearchExample { get; init; }

    public required CardCatalog Catalog { get; init; }

    /// <summary>
    /// An optional component that the layout shows once at the end of the page, for example datalists
    /// with suggestions that several cards share. Null if the calculator needs none.
    /// </summary>
    public Type? PageExtras { get; init; }
}
