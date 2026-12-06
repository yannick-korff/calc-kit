namespace CalcKit.Web.Inputs;

/// <summary>
/// A unit in a select box together with its factor to the SI unit, for example "kHz" with 1e3.
/// </summary>
/// <remarks>
/// Every calculator collects its lists in a class of its own, so all its cards offer the same units for the same quantity.
/// A value is converted into the SI unit with <see cref="ToSi"/>, for example 100 kHz into 1e5 Hz.
/// </remarks>
public sealed class UnitOption
{
    public UnitOption(string symbol, double factor)
    {
        Symbol = symbol;
        Factor = factor;
    }

    public string Symbol { get; }

    public double Factor { get; }

    public static double ToSi(double value, string symbol, UnitOption[] units)
    {
        foreach (UnitOption unit in units)
        {
            if (unit.Symbol == symbol)
            {
                return value * unit.Factor;
            }
        }

        throw new ArgumentException($"Unknown unit \"{symbol}\".", nameof(symbol));
    }
}
