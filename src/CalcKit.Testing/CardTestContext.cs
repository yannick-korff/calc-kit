using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace CalcKit.Testing;

/// <summary>
/// The base of every test class that renders cards: the services of the calculator, rendering a card by its ID,
/// loading inputs as from a link and reading the result table. The tests of the values of a calculator inherit
/// from it, and so does <see cref="CardContract{TCalculator}"/>.
/// </summary>
public abstract class CardTestContext<TCalculator> : BunitContext
    where TCalculator : ICalculatorUnderTest
{
    protected CardTestContext()
    {
        // The cards only call the clipboard, which needs no answer in a test.
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddCalcKit(TCalculator.Options);
    }

    /// <summary>
    /// Renders the card with the ID from the catalog, as the page does.
    /// </summary>
    protected IRenderedComponent<DynamicComponent> RenderCard(string cardId)
    {
        return RenderCard(TCalculator.Options.Catalog.All.Single(card => card.Id == cardId));
    }

    protected IRenderedComponent<DynamicComponent> RenderCard(CardEntry entry)
    {
        return Render<DynamicComponent>(parameters => parameters.Add(component => component.Type, entry.ComponentType));
    }

    /// <summary>
    /// Loads the inputs of a link, for example "frequency=10&amp;frequencyUnit=kHz".
    /// </summary>
    protected static void LoadInputs<TComponent>(IRenderedComponent<TComponent> card, string inputs)
        where TComponent : IComponent
    {
        LoadInputs(card, ShareValues.Parse(inputs));
    }

    /// <summary>
    /// The card calls StateHasChanged, so the inputs are set on the dispatcher of the renderer, like in the app.
    /// </summary>
    protected static void LoadInputs<TComponent>(IRenderedComponent<TComponent> card, ShareValues values)
        where TComponent : IComponent
    {
        LoadInputsAsync(card, values).GetAwaiter().GetResult();
    }

    protected static Task LoadInputsAsync<TComponent>(IRenderedComponent<TComponent> card, ShareValues values)
        where TComponent : IComponent
    {
        return card.InvokeAsync(() => Shareable(card).LoadInputs(values));
    }

    protected static string SaveInputs<TComponent>(IRenderedComponent<TComponent> card)
        where TComponent : IComponent
    {
        return Shareable(card).SaveInputs().ToText();
    }

    /// <summary>
    /// Finds the first result row with the label as the code writes it, for example "I_k" or "Corner f_c".
    /// With a unit, the row must also have that unit. A label of null finds a row without a label.
    /// </summary>
    /// <remarks>
    /// The table lowers the index in a sub element, so the text of the cell is "Ik" without the "_".
    /// The helper compares in that form. A test that reads TextContent itself must leave out the "_" too.
    /// </remarks>
    protected static (string Value, string Unit) FindRow<TComponent>(IRenderedComponent<TComponent> card, string? label, string? unit = null)
        where TComponent : IComponent
    {
        string? shownLabel = label is null ? null : ShownText(label);

        var row = card.FindAll(".result-group tr").FirstOrDefault(row =>
            row.QuerySelector(".label")?.TextContent.Trim() == shownLabel
            && (unit is null || row.QuerySelector(".unit")?.TextContent.Trim() == unit));

        Assert.True(row is not null,
            $"No result row \"{label}\"{(unit is null ? "" : $" in {unit}")}. Message: {card.FindAll(".message").FirstOrDefault()?.TextContent}");

        return (row.QuerySelector(".value")!.TextContent.Trim(), row.QuerySelector(".unit")!.TextContent.Trim());
    }

    /// <summary>
    /// The value and the unit of a result row as one text, for example "629.37 kΩ". See <see cref="FindRow"/>.
    /// </summary>
    protected static string RowValue<TComponent>(IRenderedComponent<TComponent> card, string? label, string? unit = null)
        where TComponent : IComponent
    {
        (string value, string shownUnit) = FindRow(card, label, unit);
        return $"{value} {shownUnit}";
    }

    /// <summary>
    /// The text of a label on the page: "I_k" becomes "Ik", because the index is in its own sub element.
    /// </summary>
    protected static string ShownText(string label) => string.Concat(Subscript.Split(label).Select(part => part.Text));

    /// <summary>
    /// The card itself: either the rendered component, or the card inside a DynamicComponent.
    /// </summary>
    private static IShareableCard Shareable<TComponent>(IRenderedComponent<TComponent> card)
        where TComponent : IComponent
    {
        return card.Instance as IShareableCard
            ?? (card.Instance as DynamicComponent)?.Instance as IShareableCard
            ?? throw new InvalidOperationException($"{typeof(TComponent).Name} is not a card that can be shared.");
    }
}
