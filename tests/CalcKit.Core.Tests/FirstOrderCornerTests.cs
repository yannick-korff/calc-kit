using CalcKit.Core;

namespace CalcKit.Core.Tests;

public class FirstOrderCornerTests
{
    private const double OmegaThousandHz = 1000 / (2 * Math.PI);

    [Fact]
    public void TheCornerOfRcAndRlFollowsFromTheTimeConstant()
    {
        Assert.Equal(159.155, FirstOrderCorner.FromRcHz(1e3, 1e-6), 1e-3);
        Assert.Equal(15915.5, FirstOrderCorner.FromRlHz(1e3, 10e-3), 0.1);
        Assert.Equal(1591.55, FirstOrderCorner.FromRcHz(1e3, 100e-9), 1e-2);
        Assert.Equal(1e-6, FirstOrderCorner.CapacitanceFaradFor(159.1549431, 1e3), 1e-15);
        Assert.Equal(10e-3, FirstOrderCorner.InductanceHenryFor(15915.49431, 1e3), 1e-10);
    }

    /// <summary>
    /// RC: f_c = 1/(2π · 10 Ω · 100 µF) = 159.155 Hz. RL: f_c = R/(2π·L) = 10 Ω/(2π · 10 mH) = 159.155 Hz.
    /// Both have τ = 1 ms, so the same corner.
    /// </summary>
    [Fact]
    public void RcAndRlWithTheSameTimeConstantHaveTheSameCorner()
    {
        AssertRelative(OmegaThousandHz, FirstOrderCorner.FromRcHz(10, 100e-6));
        AssertRelative(OmegaThousandHz, FirstOrderCorner.FromRlHz(10, 10e-3));
        AssertRelative(100e-6, FirstOrderCorner.CapacitanceFaradFor(OmegaThousandHz, 10));
        AssertRelative(10e-3, FirstOrderCorner.InductanceHenryFor(OmegaThousandHz, 10));
    }

    /// <summary>
    /// R ∥ R_L = 1/(1/1 kΩ + 1/1 kΩ) = 500 Ω. Without a load the resistance stays R. 1 kΩ with 10 kΩ moves the corner
    /// up by 10 %.
    /// </summary>
    [Fact]
    public void TheLoadLiesParallelToR()
    {
        Assert.Equal(500, FirstOrderCorner.LoadedResistanceOhm(1e3, 1e3), 1e-9);
        Assert.Equal(909.09, FirstOrderCorner.LoadedResistanceOhm(1e3, 10e3), 1e-2);
        Assert.Equal(1e3, FirstOrderCorner.LoadedResistanceOhm(1e3, null));
        AssertRelative(1e300 / 2, FirstOrderCorner.LoadedResistanceOhm(1e300, 1e300));
    }

    [Fact]
    public void ZeroPartsAreRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => FirstOrderCorner.LoadedResistanceOhm(1e3, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => FirstOrderCorner.FromRcHz(0, 1e-6));
        Assert.Throws<ArgumentOutOfRangeException>(() => FirstOrderCorner.FromRcHz(1e3, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => FirstOrderCorner.FromRlHz(1e3, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => FirstOrderCorner.CapacitanceFaradFor(0, 1e3));
        Assert.Throws<ArgumentOutOfRangeException>(() => FirstOrderCorner.InductanceHenryFor(1e3, 0));
    }

    /// <summary>
    /// 1/(2π · 1e-200 Ω · 1e-200 F) overflows to infinity, which is rejected instead of returned.
    /// </summary>
    [Fact]
    public void ACornerThatOverflowsIsRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => FirstOrderCorner.FromRcHz(1e-200, 1e-200));
        Assert.Throws<ArgumentOutOfRangeException>(() => FirstOrderCorner.FromRlHz(1e200, 1e-200));
    }

    private static void AssertRelative(double expected, double actual, double tolerance = 1e-9)
    {
        Assert.Equal(expected, actual, Math.Abs(expected) * tolerance);
    }
}
