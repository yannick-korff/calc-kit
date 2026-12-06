using Bunit;

namespace CalcKit.Web.Tests;

/// <summary>
/// The number field of the cards: label, decimal input and, with units, the select box of the unit.
/// </summary>
public class NumberFieldTests : BunitContext
{
    private static readonly UnitOption[] Frequencies = [new("Hz", 1), new("kHz", 1e3), new("MHz", 1e6)];

    [Fact]
    public void EveryKeySetsTheTextAndThenCallsChanged()
    {
        var calls = new List<string>();
        string text = "1";

        IRenderedComponent<NumberField> field = Render<NumberField>(parameters => parameters
            .Add(component => component.Label, "Frequency f")
            .Add(component => component.Text, text)
            .Add(component => component.TextChanged, (string value) => { text = value; calls.Add($"text {value}"); })
            .Add(component => component.Changed, () => calls.Add($"changed with {text}")));

        field.Find("input").Input("12");

        Assert.Equal(["text 12", "changed with 12"], calls);
    }

    [Fact]
    public void TheUnitSelectSetsTheUnitAndThenCallsChanged()
    {
        var calls = new List<string>();

        IRenderedComponent<NumberField> field = Render<NumberField>(parameters => parameters
            .Add(component => component.Label, "Frequency f")
            .Add(component => component.Units, Frequencies)
            .Add(component => component.Unit, "kHz")
            .Add(component => component.UnitChanged, (string unit) => calls.Add($"unit {unit}"))
            .Add(component => component.Changed, () => calls.Add("changed")));

        Assert.Equal("kHz", field.Find("select").GetAttribute("value"));

        field.Find("select").Change("MHz");

        Assert.Equal(["unit MHz", "changed"], calls);
    }

    [Fact]
    public void WithoutUnitsThereIsNoSelect()
    {
        IRenderedComponent<NumberField> field = Render<NumberField>(parameters => parameters.Add(component => component.Label, "Order n"));

        Assert.Empty(field.FindAll("select"));
        Assert.Equal("decimal", field.Find("input").GetAttribute("inputmode"));
    }

    [Fact]
    public void AnIndexInTheLabelIsLowered()
    {
        IRenderedComponent<NumberField> field = Render<NumberField>(parameters => parameters.Add(component => component.Label, "Corner f_c"));

        Assert.Equal("c", field.Find("label sub").TextContent);
    }

    [Fact]
    public void ListPlaceholderDisabledAndClassReachTheMarkup()
    {
        IRenderedComponent<NumberField> field = Render<NumberField>(parameters => parameters
            .Add(component => component.Label, "Voltage U (V)")
            .Add(component => component.List, "mains-voltages")
            .Add(component => component.Placeholder, "optional")
            .Add(component => component.Disabled, true)
            .Add(component => component.LabelClass, "narrow"));

        var input = field.Find("input");
        Assert.Equal("mains-voltages", input.GetAttribute("list"));
        Assert.Equal("optional", input.GetAttribute("placeholder"));
        Assert.True(input.HasAttribute("disabled"));
        Assert.Equal("narrow", field.Find("label").GetAttribute("class"));
    }

    [Fact]
    public void WithoutTheOptionsTheInputHasNoEmptyAttributes()
    {
        IRenderedComponent<NumberField> field = Render<NumberField>(parameters => parameters.Add(component => component.Label, "Order n"));

        var input = field.Find("input");
        Assert.False(input.HasAttribute("list"));
        Assert.False(input.HasAttribute("placeholder"));
        Assert.False(input.HasAttribute("disabled"));
        Assert.False(field.Find("label").HasAttribute("class"));
    }
}
