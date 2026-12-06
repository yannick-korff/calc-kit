using CalcKit.Core;

namespace CalcKit.Core.Tests;

public class ReactanceTests
{
    [Fact]
    public void OneNanohenryHasAbout0Point63OhmAt100Megahertz()
    {
        Assert.Equal(0.62832, Reactance.OfInductorOhm(100e6, 1e-9), 1e-5);
    }

    [Fact]
    public void HundredNanofaradHasAbout16MilliohmAt100Megahertz()
    {
        Assert.Equal(0.0159155, Reactance.OfCapacitorOhm(100e6, 100e-9), 1e-7);
    }

    [Fact]
    public void HundredNanofaradWithOneNanohenryResonatesAtAbout15Point9Megahertz()
    {
        double resonanceHz = Reactance.ResonanceFrequencyHz(1e-9, 100e-9);

        Assert.Equal(15.9155e6, resonanceHz, 1e2);
        Assert.Equal(0, Reactance.OfSeriesCircuitOhm(resonanceHz, 1e-9, 100e-9), 1e-12);
    }

    [Fact]
    public void TheReverseResonanceGivesThePartBack()
    {
        double resonanceHz = Reactance.ResonanceFrequencyHz(1e-9, 100e-9);

        Assert.Equal(100e-9, Reactance.CapacitanceForResonanceFarad(resonanceHz, 1e-9), 1e-18);
        Assert.Equal(1e-9, Reactance.InductanceForResonanceHenry(resonanceHz, 100e-9), 1e-20);
    }

    [Fact]
    public void AnIdealCapacitorWithoutEslHasNoResonance()
    {
        Assert.Equal(0, Reactance.OfInductorOhm(100e6, 0), 1e-12);
        Assert.Equal(Reactance.OfCapacitorOhm(100e6, 100e-9), Reactance.OfSeriesCircuitOhm(100e6, 0, 100e-9), 1e-12);
        Assert.True(double.IsPositiveInfinity(Reactance.ResonanceFrequencyHz(0, 100e-9)));
    }

    [Fact]
    public void ZeroCapacitanceIsAnOpenCircuit()
    {
        Assert.True(double.IsPositiveInfinity(Reactance.OfCapacitorOhm(100e6, 0)));
        Assert.True(double.IsPositiveInfinity(Reactance.OfSeriesCircuitOhm(100e6, 1e-9, 0)));
        Assert.True(double.IsPositiveInfinity(Reactance.ResonanceFrequencyHz(1e-9, 0)));
    }

    [Fact]
    public void NegativeValuesAreRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Reactance.OfCapacitorOhm(100e6, -1e-9));
        Assert.Throws<ArgumentOutOfRangeException>(() => Reactance.OfInductorOhm(100e6, -1e-9));
    }
}
