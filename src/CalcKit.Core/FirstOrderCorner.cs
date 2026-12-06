namespace CalcKit.Core;

/// <summary>
/// The corner of an RC or RL filter of the first order and the parts for a wanted corner.
/// </summary>
/// <remarks>
/// RC and RL have one time constant τ (R·C or L/R) and the corner f_c = 1 / (2π·τ), where the output is 3 dB below
/// the passband. Only the product counts, so a corner alone does not fix R and C: one of them is chosen, and the other
/// one follows. A load R_L across the output is seen by the source through R in parallel with R_L (Thévenin),
/// so τ uses R ∥ R_L.
/// A result that overflows or underflows is rejected instead of returned, so a card shows a message and not ∞ or 0.
/// </remarks>
public static class FirstOrderCorner
{
    /// <summary>
    /// The resistance that sets τ: R ∥ R_L with a load, R without one (null).
    /// </summary>
    public static double LoadedResistanceOhm(double resistanceOhm, double? loadOhm)
    {
        Guard.Positive(resistanceOhm);

        if (loadOhm is not double load)
        {
            return resistanceOhm;
        }

        Guard.Positive(load);

        // The sum of the conductances does not overflow for large R and R_L like the product R·R_L would.
        return 1 / (1 / resistanceOhm + 1 / load);
    }

    /// <summary>
    /// f_c = 1 / (2π·R·C).
    /// </summary>
    public static double FromRcHz(double resistanceOhm, double capacitanceFarad)
    {
        Guard.Positive(resistanceOhm);
        Guard.Positive(capacitanceFarad);

        return Checked(1 / (2 * Math.PI * resistanceOhm * capacitanceFarad));
    }

    /// <summary>
    /// f_c = R / (2π·L).
    /// </summary>
    public static double FromRlHz(double resistanceOhm, double inductanceHenry)
    {
        Guard.Positive(resistanceOhm);
        Guard.Positive(inductanceHenry);

        return Checked(resistanceOhm / (2 * Math.PI * inductanceHenry));
    }

    /// <summary>
    /// The capacitor that gives the corner with the chosen resistor: C = 1 / (2π·f_c·R).
    /// </summary>
    public static double CapacitanceFaradFor(double cornerHz, double resistanceOhm)
    {
        Guard.Positive(cornerHz);
        Guard.Positive(resistanceOhm);

        return Checked(1 / (2 * Math.PI * cornerHz * resistanceOhm));
    }

    /// <summary>
    /// The inductor that gives the corner with the chosen resistor: L = R / (2π·f_c).
    /// </summary>
    public static double InductanceHenryFor(double cornerHz, double resistanceOhm)
    {
        Guard.Positive(cornerHz);
        Guard.Positive(resistanceOhm);

        return Checked(resistanceOhm / (2 * Math.PI * cornerHz));
    }

    private static double Checked(double value)
    {
        Guard.Positive(value);
        return value;
    }
}
