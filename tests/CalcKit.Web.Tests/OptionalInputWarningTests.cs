namespace CalcKit.Web.Tests;

/// <summary>
/// The warning for an optional input that cannot be read. All cards word it the same way.
/// </summary>
public class OptionalInputWarningTests
{
    [Fact]
    public void TheWarningAddsWhatTheCardLeavesOut()
    {
        Assert.Equal(
            "The frequency is not a number. Without it, the card leaves out the gain and the phase at f.",
            OptionalInputWarning.For("The frequency is not a number.", "the gain and the phase at f"));
    }
}
