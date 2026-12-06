# calc-kit

The shared base of the browser calculators [EE Calc](https://github.com/yannick-korff/ee-calc) and [RF EMC Calc](https://github.com/yannick-korff/rf-emc-calc). A calculator only brings its formulas, its cards, its unit lists and its `index.html`. Everything else comes from here.

## What is in it

```
src/
  CalcKit.Core/           formula helpers: Guard, Decibel, Scale, StandardValue (E series), Phasor, PhysicalConstants,
                          Reactance (X_L, X_C, resonance), FirstOrderCorner (corner of RC and RL, R ∥ R_L)
  CalcKit.Web/            Razor class library
    CalcKitOptions.cs     what a calculator tells the base about itself: name, texts, card catalog
    CalcKitHost.cs        RunAsync(args, options), the whole Program.cs of a calculator
    CalcKitApp.razor      the router: the pages of calc-kit and the assemblies of the cards
    CalcKitServices.cs    AddCalcKit(options), the services, also used by the tests
    Cards/                CalculatorCard, the base of every card: errors, warnings, greyed results, sharing;
                          CardResults, the message line and the results at the end of a card
    Charts/               frequency and line plots, legends, scales
    Components/           number fields with their unit, select and check boxes, result tables, complex inputs,
                          E series select, messages, lowered indices
    Inputs/               reading and formatting numbers (SI prefixes, 4k7), UnitOption, complex entries
    Layout/, Pages/       page frame, navigation bar, start page, page for unknown addresses
    Navigation/           card catalog, jumps, links, pins, tab title
    Sharing/              the inputs of a card in a shared link
    wwwroot/              calc-kit.css, masonry.js, navigation.js (served under _content/CalcKit.Web/)
  CalcKit.Testing/        contract tests that every calculator runs against itself, and CardTestContext, the base of its own card tests
tests/
  CalcKit.Core.Tests/     tests of the formula helpers
  CalcKit.Web.Tests/      tests of reading, formatting, links, shared values and the input fields
build/
  CalcKit.Calculator.props  the shared settings of the projects of a calculator
.github/workflows/
  ci.yml                  runs the tests of calc-kit
  pages.yml               the shared test and deploy workflow of the calculators
```

The look comes from the [terminal style](https://github.com/yannick-korff/terminal-style). `calc-kit.css` adds what all calculators share, and the `app.css` of a calculator adds the rules of its own cards.

## Navigation

All calculators are used the same way. The bar at the top shows the path of the selected card, for example `~/ee-calc/ac/resonance`. Every card has its own link, like `…/ee-calc/#resonance`, which opens the page at that card. The buttons at the top right of each card do the following:

- `link`: Copies the link to the card.
- `share`: Copies a link that also holds all inputs of the card, for example `…/#lc-filter?type=BandPass&response=Chebyshev&order=3`. Whoever opens it sees the same calculation. Every input has a name in the link, so a link still works when a card gets a new input. A missing or invalid value keeps the value that the card has at that moment, which is its default on a freshly opened page.
- `☆`: Pins the card to the top of the page. The pinned cards are saved in the own browser only.

A click into a card or on one of its buttons selects it. The selected card keeps a green border after a link, a jump or the search, and `j`, `l` and the arrow keys go on from it. The address in the browser and the title of the tab always name the selected card, for example `…/#resonance` and "Resonant circuit – EE Calc". The card comes first in the title, because a browser cuts long tab titles off at the right. A shared link with inputs fills in its card, and then the address also names only the card. Scrolling changes neither. A link shared in Teams, Slack or mail gets a preview from the Open Graph tags in `index.html`.

| Key | Action |
|---|---|
| `/` or Ctrl+K | Search the calculators |
| `1` … `9` | Jump to a group, in the order of the page. Each calculator lists its groups in its README. |
| `j` / `l` | Previous / next card |
| ← ↑ / → ↓ | Previous / next card. In input fields and in the search, the arrow keys keep their usual function. |
| `?` | List of the shortcuts |
| Esc | Close the search or the list |

On touch devices like phones and tablets, the buttons at the bottom right open the search and the groups. This depends on the input, not on the width of the window.

## Conventions

All calculators follow the same rules, so they look and work alike. Each calculator adds the conventions of its field in its README.

- **Marked results:** A green, bold row with a "›" in front is the answer of the card, for example the needed smoothing capacitor or the needed amplifier power. A converter like a level converter has no single answer, so nothing is green there. The row that repeats the entered value is muted and tagged "input".
- **Labels:** An input shows its name and, if the hint or a formula of the card uses it, its symbol, for example "Inductance L". A fixed unit follows in brackets, for example "Frequency f (Hz)". If a select box next to the field sets the unit, the label has none. "optional" goes last into the brackets. An index is lowered, as in f<sub>c</sub>. In the code, it is written with "_", as in "Corner f_c", and `SubscriptText` lowers it in labels and result tables. A hint is HTML and uses `<sub>` directly. Error messages are plain text, so they name the quantity in words.
- **Shared links:** The inputs use whole words in camelCase, for example `loadResistance`, and the unit of a field adds `Unit`, as in `frequencyUnit`. A select box stores the name of its option, for example `BandPass`. Symbols like `f` or `l` are not used, because they are ambiguous.
- **Number input:** Every number field of a card is a `NumberField`: label, field and, if the unit can be chosen, the select box of the unit, for example `<NumberField Label="Corner f_c" @bind-Text="cornerText" Units="Units.Frequency" @bind-Unit="cornerUnit" Changed="Calculate" />`. A select box is a `ChoiceField` with the options inside, a check box a `CheckField`, and the results stand in `<CardResults Of="this">`, which also shows the message line. A decimal point or a decimal comma, an exponent (`1e-3`) and the typographic minus (−) are accepted. A number may end with an SI prefix: `p`, `n`, `u` or `µ`, `k` or `K`, `M`, `G`. So `10k` is 10·10³ and `4.7u` is 4.7·10⁻⁶. The RKM code printed on parts (IEC 60062) works too: `4k7` is 4.7 k, `4R7` is 4.7 and `2M2` is 2.2 M. The prefix multiplies the number before the unit of the select. So `10k` with the unit kΩ gives 10 MΩ. The letter `m` is not accepted, because in a length field it reads as metre to some users and as milli to others. A percent field accepts a trailing `%`.
- **Results:** Negative results are written with the typographic minus (−). A copied value gets a plain "-" again, so a spreadsheet reads it as a number. After an invalid input, the card shows the message and keeps the results of the last valid input, greyed out.

## How a calculator uses it

calc-kit is a git submodule in `lib/calc-kit` of every calculator, pinned to one commit. A calculator updates it when it is ready for the change.

| Place in the calculator | Content |
|---|---|
| `Directory.Build.props` | `CalcKitRoot`, the folder of calc-kit: `lib\calc-kit\` unless set as an environment variable. Then it imports `$(CalcKitRoot)build\CalcKit.Calculator.props`, which gives every project the target framework, its packages, its references to calc-kit and the namespaces of calc-kit. The kind of a project comes from the end of its name: `.Core`, `.Web`, `.Core.Tests`, `.Web.Tests` |
| `Directory.Packages.props` | imports the package versions of calc-kit |
| `*.csproj` | only the reference to the own project below it and the own namespaces |
| `src/X.Web/CalculatorApp.cs` | the `CalcKitOptions` with the name, the texts and the card catalog |
| `src/X.Web/Program.cs` | `await CalcKitHost.RunAsync(args, CalculatorApp.Options);`. There is no `App.razor`: the router is `CalcKitApp` and finds the cards through the catalog |
| `src/X.Web/wwwroot/index.html` | `_content/CalcKit.Web/css/calc-kit.css` and the two scripts from `_content/CalcKit.Web/js/` |
| `tests/X.Web.Tests/TestedCalculator.cs` | implements `ICalculatorUnderTest`: options, path of the web project, two sample cards, searches |
| `tests/X.Web.Tests/ContractTests.cs`, `CardTests.cs` | one small class per contract, for example `class HomeTests : HomeContract<TestedCalculator>` or `class AppTests : AppContract<TestedCalculator>` |
| `tests/X.Web.Tests/CardValueTests.cs` | inherits `CardTestContext<TestedCalculator>`: `RenderCard("id")`, `LoadInputs(card, "frequency=10")`, `FindRow(card, "f_c")` |
| `.github/workflows/pages.yml` | calls `yannick-korff/calc-kit/.github/workflows/pages.yml@v1.0.0` with the solution and the web project. The tag should be the one the submodule is on |

These values must not change once a calculator is online, because saved links and pins depend on them: the card IDs, the names of the inputs in shared links and their unit symbols, `CalcKitOptions.Id` (the key of the pins) and the address on GitHub Pages.

## Deployment

Every push to the branch main of a calculator runs its tests. If all tests pass, the app is built and published to GitHub Pages. Pull requests are tested, but not published. The calculator's `.github/workflows/pages.yml` calls `.github/workflows/pages.yml` of calc-kit, which checks out the submodule, runs the tests, sets the base path to the name of the repository and publishes the app. For the first deployment, GitHub Pages has to be enabled once in the repository of the calculator under **Settings → Pages → Source: GitHub Actions**.

A change of the shared terminal style is published in its own repository and reaches the calculators without a new deployment, after up to 10 minutes of caching. A change that needs both, for example a new shared class that `calc-kit.css` builds on, is published in the terminal style first.

## Changing the base

A change is made in calc-kit, tested here, committed and pushed. Then each calculator takes it over when it is ready:

```bash
git -C lib/calc-kit fetch
git -C lib/calc-kit checkout v1.1.0
git add lib/calc-kit
git commit -m "Update calc-kit"
```

A new version of calc-kit gets a tag like `v1.1.0`. A calculator that updates its submodule to it also changes the tag in its `pages.yml`, so the workflow fits the base it builds. Inside one major version, a change must not break a calculator.

To try a change in a calculator before it is committed, the environment variable `CalcKitRoot` points the calculator to the working copy of calc-kit, with a slash at the end.

## Development

The .NET 10 SDK is needed, in the version from `global.json` or a newer patch of it. The tests are run with:

```bash
dotnet test CalcKit.slnx
```

The contract tests in `CalcKit.Testing` run in the test projects of the calculators, because they need cards.

## License

MIT, see [LICENSE](LICENSE).
