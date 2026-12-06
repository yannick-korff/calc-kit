namespace CalcKit.Testing;

/// <summary>
/// What the contract tests need to know about a calculator. Its test project implements this once and hands the
/// class to every contract, for example <c>public class CardTests : CardContract&lt;TestedCalculator&gt;</c>.
/// </summary>
/// <remarks>
/// The members are static, so a theory can list the cards of the catalog before the test class exists.
/// </remarks>
public interface ICalculatorUnderTest
{
    static abstract CalcKitOptions Options { get; }

    /// <summary>
    /// The folder of the web project, seen from the repository root, for example "src/EeCalc.Web".
    /// Its wwwroot/index.html must name the same title as <see cref="CalcKitOptions.HomeTitle"/>.
    /// </summary>
    static abstract string WebProject { get; }

    /// <summary>
    /// A card with inputs and the buttons to copy and share a link.
    /// </summary>
    static abstract string FirstCard { get; }

    /// <summary>
    /// A second card, in another group than <see cref="FirstCard"/>.
    /// </summary>
    static abstract string SecondCard { get; }

    /// <summary>
    /// Searches by title, ID or group, each with a card it must find.
    /// </summary>
    static abstract IReadOnlyList<(string Query, string CardId)> Searches { get; }

    /// <summary>
    /// The name of a value of an enum of one of the cards. A hand-edited link may carry it into any other input.
    /// </summary>
    static abstract string EnumValueExample { get; }
}
