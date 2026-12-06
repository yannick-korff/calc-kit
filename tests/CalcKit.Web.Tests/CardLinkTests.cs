namespace CalcKit.Web.Tests;

public class CardLinkTests
{
    [Theory]
    [InlineData("https://example.org/calc/", null, null)]
    [InlineData("https://example.org/calc/#card-id", "card-id", null)]
    [InlineData("https://example.org/calc/#card-id?mode=Advanced&length=50", "card-id", "mode=Advanced&length=50")]
    [InlineData("https://example.org/calc/?utm=1#other-card", "other-card", null)]
    [InlineData("https://example.org/calc/#card-id?", "card-id", "")]
    public void TheAddressGivesTheCardAndItsInputs(string address, string? expectedCardId, string? expectedInputs)
    {
        (string? cardId, string? inputs) = CardLink.Read(address);

        Assert.Equal(expectedCardId, cardId);
        Assert.Equal(expectedInputs, inputs);
    }

    [Fact]
    public void AHashHoldsTheCardAndOptionallyItsInputs()
    {
        Assert.Equal("other-card", CardLink.Hash("other-card"));
        Assert.Equal("other-card?length=2", CardLink.Hash("other-card", new ShareValues { ["length"] = "2" }));
    }

    [Fact]
    public void AHashCanBeReadBack()
    {
        string hash = CardLink.Hash("card-id", new ShareValues { ["type"] = "Advanced", ["order"] = "3" });

        (string? cardId, string? inputs) = CardLink.Read("https://example.org/#" + hash);

        Assert.Equal("card-id", cardId);
        Assert.Equal("Advanced", ShareValues.Parse(inputs!).Get("type", ""));
    }
}
