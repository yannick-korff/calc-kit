using Bunit;

namespace CalcKit.Web.Tests;

/// <summary>
/// The select box and the check box of the cards.
/// </summary>
public class ChoiceFieldTests : BunitContext
{
    public enum Shape
    {
        Round,
        Square,
    }

    private const string ShapeOptions = "<option value=\"Round\">round</option><option value=\"Square\">square</option>";

    [Fact]
    public void AnEnumIsShownByItsNameAndSetThenChangedIsCalled()
    {
        var calls = new List<string>();
        Shape shape = Shape.Square;

        IRenderedComponent<ChoiceField<Shape>> field = Render<ChoiceField<Shape>>(parameters => parameters
            .Add(component => component.Label, "Shape")
            .Add(component => component.Value, shape)
            .Add(component => component.ValueChanged, (Shape value) => { shape = value; calls.Add($"value {value}"); })
            .Add(component => component.Changed, () => calls.Add($"changed with {shape}"))
            .AddChildContent(ShapeOptions));

        Assert.Equal("Square", field.Find("select").GetAttribute("value"));

        field.Find("select").Change("Round");

        Assert.Equal(["value Round", "changed with Round"], calls);
    }

    [Fact]
    public void AValueThatDoesNotConvertIsIgnored()
    {
        var calls = new List<string>();

        IRenderedComponent<ChoiceField<Shape>> field = Render<ChoiceField<Shape>>(parameters => parameters
            .Add(component => component.Label, "Shape")
            .Add(component => component.ValueChanged, (Shape value) => calls.Add($"value {value}"))
            .Add(component => component.Changed, () => calls.Add("changed"))
            .AddChildContent(ShapeOptions));

        field.Find("select").Change("Triangle");

        Assert.Empty(calls);
    }

    [Fact]
    public void AStringValueIsKeptAsItIs()
    {
        string? chosen = null;

        IRenderedComponent<ChoiceField<string>> field = Render<ChoiceField<string>>(parameters => parameters
            .Add(component => component.Label, "Band")
            .Add(component => component.Value, "C/D")
            .Add(component => component.ValueChanged, (string value) => chosen = value)
            .AddChildContent("<option value=\"\">other</option><option value=\"C/D\">C/D</option>"));

        Assert.Equal("C/D", field.Find("select").GetAttribute("value"));

        field.Find("select").Change("");

        Assert.Equal("", chosen);
    }

    [Fact]
    public void TheLabelClassAndAnIndexInTheLabelReachTheMarkup()
    {
        IRenderedComponent<ChoiceField<Shape>> field = Render<ChoiceField<Shape>>(parameters => parameters
            .Add(component => component.Label, "Given R_L")
            .Add(component => component.LabelClass, "wide")
            .Add(component => component.Disabled, true)
            .AddChildContent(ShapeOptions));

        Assert.Equal("wide", field.Find("label").GetAttribute("class"));
        Assert.Equal("L", field.Find("label sub").TextContent);
        Assert.True(field.Find("select").HasAttribute("disabled"));
    }

    [Fact]
    public void TheCheckBoxSetsTheValueThenCallsChanged()
    {
        var calls = new List<string>();

        IRenderedComponent<CheckField> field = Render<CheckField>(parameters => parameters
            .Add(component => component.Label, "Preamplifier")
            .Add(component => component.ValueChanged, (bool value) => calls.Add($"value {value}"))
            .Add(component => component.Changed, () => calls.Add("changed")));

        Assert.False(field.Find("input").HasAttribute("checked"));

        field.Find("input").Change(true);

        Assert.Equal(["value True", "changed"], calls);
        Assert.Equal("Preamplifier", field.Find("label").TextContent.Trim());
    }
}
