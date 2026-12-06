# calc-kit: Bestandsaufnahme ee-calc und rf-emc-calc

Ziel: eine gemeinsame Basis für ee-calc, rf-emc-calc und einen zukünftigen Rechner.
Dieses Dokument ändert nichts. Es hält fest, was gleich ist, was auseinandergelaufen ist, und
was die Basis an Parametern und Erweiterungspunkten braucht.

## Stand und Methode

| | ee-calc | rf-emc-calc |
|---|---|---|
| Verglichener Stand (Klon in `calculators/`) | `766d05c` (4 Commits, 05.12.2026) | `05d1324` (60 Commits, 01.–05.12.2026) |
| Original in `source/repos/` | gleich | **einen Commit weiter**: `de03f95` „Change to index“ (nur Beschreibungstext in `index.html`) |
| Karten (`Cards/*Card.razor`) | 32 | 24 |

- Ignoriert: `bin/`, `obj/`, `.git/`, `.vs/`, `.claude/`.
- Vor dem Vergleich wurden die Projektnamen gleichgesetzt (`EeCalc`/`RfCalc`, `EE Calc`/`RF Calc`, `ee-calc`/`rf-emc-calc`).
  „Identisch“ heißt also: gleich bis auf den Namen.
- Dateien wurden nach Pfad **und** nach Dateiname zugeordnet. `Decibel.cs`, `Scale.cs` und `StandardValue.cs`
  liegen in ee-calc direkt in `Core/`, in rf-emc-calc unter `Levels/` bzw. `Filters/`.

| Ergebnis | Anzahl |
|---|---|
| In beiden vorhanden (gleicher Pfad) | 57 |
| davon identisch | 18 |
| davon auseinandergelaufen | 39 |
| In beiden vorhanden, anderer Pfad | 3 (2 identisch, 1 auseinandergelaufen) |
| Nur in ee-calc / nur in rf-emc-calc | 100 / 92 |

### Richtung der Abspaltung

ee-calc wurde aus rf-emc-calc abgespalten, und zwar vom Stand `05d1324`, dem letzten Commit von rf-emc-calc.
Dieser Stand liegt ee-calc am nächsten, ältere Commits liegen weiter weg. Die eigene Entwicklung von ee-calc
steckt im ersten Commit „Add EE Calc“, danach kamen drei kleine Commits (Layout breiter Karten, Tasten auf dem Handy).
rf-emc-calc hat seit der Abspaltung nur `de03f95` bekommen, einen reinen Text.

**Folge:** Bei fast jeder auseinandergelaufenen allgemeinen Datei ist **ee-calc die neuere und vollständigere Fassung**.
ee-calc hat beim Bau verallgemeinert (Kartenbasis, Eingaben, Zahlenformat, Diagramme). rf-emc-calc hat nichts,
was ee-calc fehlt, außer fachspezifischen Dingen (`GetLevelUnit`, Einheitenlisten, eigene Diagramme).
Angleichen heißt deshalb vor allem: **rf-emc-calc übernimmt die ee-calc-Fassung**.

## Kernerkenntnisse

1. **Die Kartenbasis gibt es nur in ee-calc.** Alle 32 ee-Karten erben von `CalculatorCard`
   (Rechnen, Fehler, Warnung, ausgegraute letzte gültige Ergebnisse, Laden/Speichern geteilter Links).
   Die 24 rf-Karten implementieren `IShareableCard` jede für sich. Das ist der größte Brocken beim Angleichen.
2. **`ResultRow` und `CalculatorCard` hängen zusammen.** In ee-calc wirft `ResultRow` bei NaN oder Überlauf,
   und `CalculatorCard` fängt das als Bereichsmeldung. Übernimmt rf-emc-calc die neue `ResultRow` ohne
   `CalculatorCard`, stürzen Karten ab, statt „NaN“ zu zeigen. Beides gehört in denselben Schritt.
3. **Die Einheitenlisten heißen gleich, sind aber verschieden.** `UnitOption.Frequency` hat in rf-emc-calc GHz,
   in ee-calc nicht. `Time` reicht in rf-emc-calc von ps bis ms, in ee-calc von ns bis s. Geteilte Links prüfen
   Einheiten gegen diese Listen. Die Listen müssen deshalb je Rechner bleiben, nur der Mechanismus wandert in die Basis.
4. **Der Katalog ist statisch.** `CardNavigator`, `NavigationShell` und `Home` lesen `CardCatalog.All` direkt.
   Für die Basis braucht es einen Katalog, der von der App gestellt wird (Erweiterungspunkt Nr. 1).
5. **Ein Teil der Basis existiert schon:** `terminal.css` wird von `yannick-korff.github.io/terminal-style/v1/`
   geladen. Das ist die Vorlage für die Versionierung der neuen Basis.
6. **`SpectrumChart.razor` heißt in beiden gleich, ist aber etwas anderes:** in ee-calc ein Balkendiagramm
   der Oberschwingungen, in rf-emc-calc das Trapez-Spektrum. Beide sind fachspezifisch und sollten verschiedene Namen bekommen.

## Tabelle

Spalten: **Status** ist identisch / auseinandergelaufen / parametrisierbar / fachspezifisch.
**Unterschied** sagt, welche Seite welche Änderung hat. **Ziel** ist `CalcKit.Core`, `CalcKit.Web`,
`CalcKit.Testing`, „Vorlage“ (wird beim Anlegen eines Rechners kopiert) oder „bleibt“ (im Rechner).
Pfade in Kurzform: `X` steht für `EeCalc` bzw. `RfCalc`.

### 1. Build, CI, Repository

| Datei | Status | Unterschied | Ziel | Vorschlag | Parameter / Erweiterungspunkte |
|---|---|---|---|---|---|
| `.gitignore` | identisch | – | Vorlage | Unverändert übernehmen | – |
| `LICENSE` | identisch | – | Vorlage | MIT, je Repo eine Kopie | Jahr, Inhaber |
| `global.json` | identisch | – | Vorlage | SDK 10.0.404 zentral festhalten | SDK-Version |
| `X.slnx` | identisch | – | Vorlage | Projekte der Basis zusätzlich aufnehmen | Projektname |
| `src/X.Core/X.Core.csproj` | identisch | – | bleibt | Verweis auf `CalcKit.Core` ergänzen | – |
| `src/X.Web/X.Web.csproj` | identisch | – | bleibt | Verweis auf `CalcKit.Web` ergänzen. Paketversionen zentral, z. B. `Directory.Packages.props` | Paketversionen |
| `tests/X.Core.Tests/X.Core.Tests.csproj` | identisch | – | bleibt | wie oben | – |
| `tests/X.Web.Tests/X.Web.Tests.csproj` | identisch | – | bleibt | Verweis auf `CalcKit.Testing` | – |
| `.github/workflows/pages.yml` | auseinandergelaufen | Nur Kommentare umformuliert, Schritte gleich | calc-kit (wiederverwendbarer Workflow) | Als `workflow_call` in calc-kit, jeder Rechner ruft ihn mit drei Zeilen auf | Pfad des Web-Projekts. Der Basispfad kommt schon heute aus dem Repo-Namen |
| `src/X.Web/Properties/launchSettings.json` | parametrisierbar | Nur Ports (ee 5145/7027, rf 5135/7017) | bleibt | Je Rechner eigene Ports | Ports |
| `.claude/launch.json` (nur in den Originalen) | parametrisierbar | Nur Name und Port | bleibt | – | Port |
| `README.md` | fachspezifisch | Formeln je Rechner. Gemeinsame Abschnitte (Navigation, Development, Deployment, Limitations, Teile von Conventions) sind fast gleich formuliert | bleibt, gemeinsamer Teil nach calc-kit | Gemeinsame Abschnitte einmal in calc-kit, die Rechner verlinken | – |

### 2. Core-Hilfen

| Datei | Status | Unterschied | Ziel | Vorschlag | Parameter / Erweiterungspunkte |
|---|---|---|---|---|---|
| `Core/Guard.cs` | identisch | – | CalcKit.Core | Verschieben | – |
| `Core/Decibel.cs` (rf: `Levels/`) | identisch | Nur Ordner verschieden, Namespace in beiden `X.Core` | CalcKit.Core | Verschieben | – |
| `Core/Scale.cs` (rf: `Levels/`) | identisch | wie oben | CalcKit.Core | Verschieben. Wird auch von `NumberFormatting` (Web) gebraucht | – |
| `Core/StandardValue.cs` (rf: `Filters/`) | auseinandergelaufen | **ee neuer:** `NextAtOrAbove`, `Between`, Toleranz 1e-9, Schutz vor Unterlauf an den Rändern von double, Doku nennt auch Induktivitäten | CalcKit.Core | ee-Fassung. `Nearest` liefert für normale Werte dasselbe, wirft aber bei extremen Werten | – |
| `Core/PhysicalConstants.cs` | auseinandergelaufen | Gemeinsam: `SpeedOfLight`. ee: ε₀, µ₀ (CODATA 2022). rf: `FreeSpaceImpedance = 120·π` (EMV-Konvention) | CalcKit.Core | Vereinigung. Z₀ mit 120·π bleibt mit seinem Kommentar, damit rf-Ergebnisse gleich bleiben | – |
| `Core/Phasor.cs` (nur ee) | allgemein | Komplexe Hilfen (`FromPolar`, `AngleDegree`, `Parallel`) | CalcKit.Core | Mitnehmen, weil `ResultRow.Complex` und `ComplexEntry` es brauchen | – |
| `Core/Ac`, `Dc`, `Fields`, `Practice`, `Signals`, `ThreePhase`, `Transients` (ee) | fachspezifisch | – | bleibt | – | – |
| `Core/Emission`, `Fields`, `Filters` (ohne StandardValue), `Immunity`, `Levels` (ohne Decibel, Scale), `Lines`, `Matching` (rf) | fachspezifisch | – | bleibt | – | – |

### 3. Web-Logik: Eingaben, Teilen, Navigation

| Datei | Status | Unterschied | Ziel | Vorschlag | Parameter / Erweiterungspunkte |
|---|---|---|---|---|---|
| `Inputs/InputReader.cs` | auseinandergelaufen | **ee neuer, Obermenge:** eigene Meldung für „keine Zahl“, `TryReadNotNegative`, `TryReadNumber` mit Einheit, optionale Eingaben, Prozent, Anteil, `TryReadCount`, Schutz vor winzigen Werten. rf hat nichts Eigenes | CalcKit.Web | ee-Fassung. `TryReadPowerFactor` ist ee-typisch und wird ein Erweiterungsmember (C# 14) in ee-calc | Erweiterungsmember für fachliche Leser |
| `Inputs/NumberFormatting.cs` | auseinandergelaufen | **ee neuer:** SI-Präfixe und RKM-Code bei der Eingabe (10k, 4k7), Werte unter 1e-300 abgelehnt, typografisches Minus „−“ in Ergebnissen, `FormatComplex`, `FormatAngle`, öffentliches `ChoosePrefix` mit Sonderfall F → µF | CalcKit.Web | ee-Fassung. Verhaltensänderungen für rf siehe unten | – |
| `Inputs/UnitOption.cs` | auseinandergelaufen + fachspezifisch | Klasse und `ToSi` gleich. Listen verschieden und widersprüchlich (Frequency, Time, Length, Resistance, Inductance, Capacitance). ee hat mehr Listen (Netzspannung, Leistungen, Fläche, Flussdichte) | CalcKit.Web (Klasse), bleibt (Listen) | Klasse und `ToSi` in die Basis. Listen in eine Klasse je Rechner (`EeUnits`, `RfUnits`), Inhalt unverändert, damit alte Links gültig bleiben | Einheitenlisten je Rechner |
| `Inputs/ComplexEntry.cs` (nur ee) | allgemein | Komplexe Eingabe kartesisch/polar mit Teilen | CalcKit.Web | Mitnehmen, zusammen mit `ComplexInput` | – |
| `Inputs/GainUnit.cs` (nur rf) | fachspezifisch | dBi/dBd | bleibt | – | – |
| `Sharing/IShareableCard.cs` | identisch | – | CalcKit.Web | Verschieben | – |
| `Sharing/ShareValues.cs` | auseinandergelaufen | Nur Beispiele in Kommentaren. Dazu hat rf `GetLevelUnit`, das von `LevelUnit` aus RfCalc.Core abhängt | CalcKit.Web | Neutrale Beispiele. `GetLevelUnit` wird Erweiterungsmember in rf-emc-calc | Erweiterungsmember |
| `Navigation/CardCatalog.cs` | auseinandergelaufen + parametrisierbar | `CardEntry` und `Search` gleich. Gruppen und Karten fachspezifisch. ee-Doku nennt die Regel für breite Karten (Diagramm oder ≥ 900 px) | CalcKit.Web (Mechanik), bleibt (Liste) | Aufteilen: `CardEntry` und Suche in die Basis. Gruppen und Karten stellt die App über eine Schnittstelle oder Optionen bereit | **Kartenkatalog, Gruppen** |
| `Navigation/CardLink.cs` | auseinandergelaufen | Nur Beispiele in Kommentaren | CalcKit.Web | Neutrale Beispiele | – |
| `Navigation/CardNavigator.cs` | auseinandergelaufen | **ee neuer:** `HomeTitle`, `TitleFor`, Tab-Titel ändert sich zusammen mit der Adresse über JS. rf setzt den Titel über `<PageTitle>` in `Home` | CalcKit.Web | ee-Fassung. Liest den Katalog über DI statt statisch | Titel der Startseite, Kurzname für den Tab-Titel, **Schlüssel der Pins** (`ee-calc.pinned`, `rf-emc-calc.pinned`, muss je Rechner gleich bleiben) |
| `wwwroot/js/navigation.js` | auseinandergelaufen | **ee neuer:** `setTitle`. Globaler Name `eeNavigation` bzw. `rfNavigation` | CalcKit.Web (statisches Asset) | Ein neutraler Name, z. B. `calcKitNavigation`, geladen über `_content/CalcKit.Web/` | – |
| `Layout/NavigationShell.razor` | auseinandergelaufen | **ee neuer:** Zahl der Gruppen aus dem Katalog (rf: fest „1 … 7“), JS-Name, Kommentare. Platzhalter der Suche mit fachlichem Beispiel | CalcKit.Web | ee-Fassung | Beispiel im Suchfeld |

### 4. Kartenbasis und Komponenten

| Datei | Status | Unterschied | Ziel | Vorschlag | Parameter / Erweiterungspunkte |
|---|---|---|---|---|---|
| `Cards/CalculatorCard.cs` (nur ee) | allgemein | Kartenbasis mit Fehler, Warnung, letzten gültigen Ergebnissen und Teilen | CalcKit.Web | Kernstück der Basis. rf-emc-calc stellt seine 24 Karten darauf um | `Compute`, `Load`, `Save` je Karte (gibt es schon) |
| `Cards/OptionalInputWarning.cs` (nur ee) | allgemein | Einheitliche Warnung für eine optionale Eingabe | CalcKit.Web | Mitnehmen | – |
| `Components/CardMessage.razor` (nur ee) | allgemein | Meldungszeile mit `role="status"` | CalcKit.Web | Mitnehmen | – |
| `Components/ResultGroup.razor` | auseinandergelaufen | **ee neuer:** Kopieren ersetzt „−“ durch „-“ für Tabellenprogramme | CalcKit.Web | ee-Fassung | – |
| `Components/ResultRow.cs` | auseinandergelaufen | **ee neuer:** wirft bei NaN/Überlauf (`mayBeInfinite`), dazu `Angle`, `Complex`, `ComplexBothForms`, `Text` | CalcKit.Web | ee-Fassung, **nur zusammen mit `CalculatorCard`** (siehe Kernerkenntnis 2) | – |
| `Components/Subscript.cs` | identisch | – | CalcKit.Web | Verschieben | – |
| `Components/SubscriptText.razor` | identisch | – | CalcKit.Web | Verschieben | – |
| `Components/UnitSelect.razor` | identisch | – | CalcKit.Web | Verschieben | – |
| `Components/SeriesSelect.razor` (nur ee) | allgemein | Auswahl der E-Reihe | CalcKit.Web | Mitnehmen, gehört zu `StandardValue` | – |
| `Components/ComplexInput.razor` (nur ee) | allgemein | Felder einer komplexen Eingabe | CalcKit.Web | Mitnehmen | – |
| `Components/ConventionNote.razor` (nur ee) | fachspezifisch | Konventionen der AC- und Drehstromkarten | bleibt | – | – |
| `Cards/ConductorTemperatureWarning.cs`, `Cards/WaveformInput.cs` (ee) | fachspezifisch | – | bleibt | – | – |
| `Cards/FieldRegionWarning.cs` (rf) | fachspezifisch | – | bleibt | – | – |
| `Cards/*Card.razor` (ee 32, rf 24) | fachspezifisch | – | bleibt | rf-Karten erben künftig von `CalculatorCard` | – |

### 5. Diagramme

| Datei | Status | Unterschied | Ziel | Vorschlag | Parameter / Erweiterungspunkte |
|---|---|---|---|---|---|
| `Charts/FrequencyChartScale.cs` | auseinandergelaufen | **ee verallgemeinert:** `ChartMarker.X` statt `FrequencyHz`, `XUnit` (Hz oder Ω), `LinearGridLines` statt `DecibelGridLines`, Rundung der Achsenwerte | CalcKit.Web | ee-Fassung. rf benennt Aufrufe um (`FrequencyHz` → `X`, `DecibelGridLines` → `LinearGridLines`) | – |
| `Charts/FrequencyChart.razor` | auseinandergelaufen | **ee neuer:** nutzt `SvgSubscriptText` statt eigener tspan-Logik, `marker.X` | CalcKit.Web | ee-Fassung | – |
| `Charts/SpectrumChart.razor` | fachspezifisch (Namenskonflikt) | Ganz verschiedener Inhalt: ee Balken der Oberschwingungen, rf Trapez-Spektrum | bleibt | Umbenennen, z. B. `HarmonicBarChart` und `TrapezoidSpectrumChart` | – |
| `Charts/ChartCurve.cs`, `ChartLegend.razor`, `FrequencyPlot.razor`, `LinePlot.razor`, `LinearChartScale.cs`, `SvgSubscriptText.razor` (nur ee) | allgemein | Kurven über log. oder lin. Achse mit Legende, Markern, Punkt | CalcKit.Web | Mitnehmen. Später können rf-Diagramme darauf aufbauen | Kurvenstil (Haupt-, gestrichelt, gepunktet) |
| `Charts/PhasorDiagram.razor`, `PhasorShapes.cs` (ee) | fachspezifisch (vorerst) | Zeigerdiagramm | bleibt | Erst in die Basis, wenn ein zweiter Rechner es braucht | – |
| `Charts/AmWaveformChart`, `AttenuationChart`, `DecouplingChart`, `FieldRegionChart`, `ImpedanceChart`, `LevelWaterfallChart`, `SmithChart` (rf) | fachspezifisch | – | bleibt | – | – |

### 6. Layout, Seiten, Assets

| Datei | Status | Unterschied | Ziel | Vorschlag | Parameter / Erweiterungspunkte |
|---|---|---|---|---|---|
| `App.razor` | identisch | – | CalcKit.Web (erledigt) | `CalcKitApp` in der Basis, die Assemblies der Karten kommen aus dem Katalog | – |
| `Program.cs` | identisch | – | bleibt (eine Zeile) | `await CalcKitHost.RunAsync(args, CalculatorApp.Options);` | **Optionen der App** |
| `_Imports.razor` | identisch | – | bleibt | Namespaces der Basis ergänzen | – |
| `Layout/MainLayout.razor` | parametrisierbar | Überschrift, Repo-Link, Untertitel. Datalist: ee Netzspannungen, rf Impedanzen | CalcKit.Web | Gemeinsames Layout mit Parametern und einem Slot für eigene Datalists | Name, Untertitel, Repo-URL, `RenderFragment` für Zusätze |
| `Pages/Home.razor` | auseinandergelaufen | **ee neuer:** kein `<PageTitle>`, Titel kommt vom Navigator. Sonst nur Beispiele | CalcKit.Web | ee-Fassung | – |
| `Pages/NotFound.razor` | auseinandergelaufen | Nur Wortlaut | CalcKit.Web | ee-Wortlaut | – |
| `wwwroot/index.html` | parametrisierbar | Titel, Beschreibung, `og:*`, URLs | bleibt | Skripte aus `_content/CalcKit.Web/`. Ein Test prüft weiter, dass der Titel gleich `HomeTitle` ist | Titel, Beschreibung, URL |
| `wwwroot/css/app.css` | auseinandergelaufen | Grundgerüst gleich (Layout, Navigation, Karten, Ergebnisse, Masonry, Diagrammrahmen). **ee neuer:** Scroll-Abstand auf dem Handy, breite Ergebnisse, ausgegraute Ergebnisse, `value-unit`, `input-table`, `subheading`, Legendenklassen, Nulllinie. Diagrammstile fachspezifisch (rf: Smith, AM, Regionen, Wasserfall; ee: Zeiger, Balken, Farbcode) | CalcKit.Web + bleibt | Teilen in `calc-kit.css` (Basis, nach `terminal.css`) und `app.css` (nur Fachliches) | – |
| `wwwroot/js/masonry.js` | identisch | – | CalcKit.Web | Statisches Asset | – |
| `wwwroot/favicon.svg`, `og-image.svg` | parametrisierbar | Gleiche Kachel, anderes Symbol (Ohm-Zeichen bzw. Sinus) | bleibt | Optional: ein kleines Skript erzeugt beide aus dem Symbolpfad | Symbolpfad |
| `wwwroot/favicon-48.png`, `apple-touch-icon.png`, `og-image.png` | parametrisierbar | Aus den SVGs gerendert | bleibt | wie oben | – |

### 7. Tests

| Datei | Status | Unterschied | Ziel | Vorschlag | Parameter / Erweiterungspunkte |
|---|---|---|---|---|---|
| `X.Core.Tests/DecibelTests.cs` | identisch | – | CalcKit.Core.Tests | Verschieben | – |
| `X.Core.Tests/StandardValueTests.cs` (nur ee) | allgemein | – | CalcKit.Core.Tests | Mitnehmen | – |
| `X.Core.Tests/FieldOptionTests.cs` | fachspezifisch (Namenskonflikt) | Gleicher Name, anderer Inhalt | bleibt | – | – |
| übrige `X.Core.Tests/*` | fachspezifisch | – | bleibt | – | – |
| `X.Web.Tests/InputReaderTests.cs`, `NumberFormattingTests.cs` | auseinandergelaufen | ee prüft mehr (RKM, Minus, komplexe Werte) | CalcKit.Web.Tests | ee-Fassung | – |
| `X.Web.Tests/ShareValuesTests.cs`, `CardLinkTests.cs`, `SubscriptTests.cs` | auseinandergelaufen | Nur Beispieldaten. ee prüft Subscript gründlicher. rf prüft `GetLevelUnit`, ee `ComplexEntry` | CalcKit.Web.Tests + bleibt | Allgemeine Fälle mit neutralen Daten in die Basis, fachliche bleiben | – |
| `X.Web.Tests/OptionalInputWarningTests.cs` (nur ee) | allgemein | – | CalcKit.Web.Tests | Mitnehmen | – |
| `X.Web.Tests/CardTests.cs` | auseinandergelaufen + parametrisierbar | Gleicher Prüfrahmen (feindliche Werte, Laden und Speichern). **ee neuer:** `AssertNoBrokenNumber` (kein NaN/Infinity in Ergebnissen und Diagrammen), Schalter 0/1. Regressionsfälle fachspezifisch | CalcKit.Testing + bleibt | Abstrakte Vertragstests in `CalcKit.Testing`, jeder Rechner erbt und liefert seine Fälle | Katalog, Regressionsfälle, ein Enum-Beispielwert |
| `X.Web.Tests/CardCatalogTests.cs`, `HomeTests.cs`, `NavigationShellTests.cs` | parametrisierbar | Gleiche Prüfungen mit anderen Karten-IDs. rf prüft den Tab-Titel in `HomeTests`, ee in `PageTitleTests` | CalcKit.Testing + bleibt | Als Vertragstests mit Beispielkarten als Parameter | Zwei Beispielkarten, Beispielsuche |
| `X.Web.Tests/PageTitleTests.cs` (nur ee) | parametrisierbar | Titel in `index.html` gleich `HomeTitle` | CalcKit.Testing | Vertragstest | Pfad zu `index.html` |
| `X.Web.Tests/CardValueTests.cs` | fachspezifisch | ee 90, rf 59 Fälle | bleibt | – | – |
| `X.Web.Tests/ConductorTemperatureWarningTests.cs` (ee), `FieldRegionWarningTests.cs` (rf) | fachspezifisch | – | bleibt | – | – |

## Erweiterungspunkte der Basis

Was ein Rechner der Basis mitgeben muss, gesammelt aus der Tabelle:

| Erweiterungspunkt | Form (Vorschlag) | ee-calc | rf-emc-calc |
|---|---|---|---|
| Name | Optionen | `EE Calc` | `RF EMC Calc` |
| Titel der Startseite | Optionen, Test gegen `index.html` | „EE Calc – Electrical engineering calculators in the browser“ | „RF EMC Calc – RF and EMC calculators in the browser“ |
| Untertitel, Repo-URL | Optionen | – | – |
| Präfix für `localStorage` (Pins) | Optionen | `ee-calc` | `rf-emc-calc` |
| Kartenkatalog und Gruppen | Schnittstelle oder Liste in den Optionen | 7 Gruppen, 32 Karten | 7 Gruppen, 24 Karten |
| Beispiel im Suchfeld | Optionen | „drop or filter“ | „vswr or filter“ |
| Datalists und andere Zusätze im Layout | `RenderFragment` | Netzspannungen | Impedanzen |
| Einheitenlisten | eigene Klasse im Rechner | `EeUnits` | `RfUnits` |
| Fachliche Leser für Eingaben und Links | C#-14-Erweiterungsmember | `TryReadPowerFactor` | `GetLevelUnit` |
| Fachliche Diagrammstile | eigenes `app.css` | Zeiger, Balken, Farbcode | Smith, AM, Regionen, Wasserfall |
| `index.html`, Icons, README | Dateien im Rechner | – | – |
| Ports | `launchSettings.json` | 5145 / 7027 | 5135 / 7017 |

### Was nicht brechen darf

Veröffentlichte Links und gespeicherte Einstellungen hängen an diesen Werten. Die Basis muss sie unverändert lassen:

- **Karten-IDs** (`#voltage-drop`, `#lc-filter`, …)
- **Namen der Eingaben** in geteilten Links und die **Einheitensymbole**, gegen die sie geprüft werden
- **Schlüssel der Pins** in `localStorage`
- **Adressen** der Seiten auf GitHub Pages (`/ee-calc/`, `/rf-emc-calc/`)

## Verhaltensänderungen für rf-emc-calc

Wenn rf-emc-calc die ee-Fassungen übernimmt, ändert sich für Nutzer und Tests:

| Änderung | Folge | Wo anpassen |
|---|---|---|
| Ergebnisse zeigen „−“ statt „-“ | Erwartete Texte in Tests | `CardValueTests`, `NumberFormattingTests` |
| Eingaben wie `10k`, `4k7`, `4.7u` werden gelesen | Bisher Fehlermeldung, jetzt ein Wert | `CardTests` (feindliche Werte), `InputReaderTests` |
| Werte unter 1e-300 werden abgelehnt | Neue Meldung statt Rechnung | `CardTests` |
| Meldungen anders formuliert („is not a number“ / „must be greater than zero“ statt „must be a number greater than zero“) | Erwartete Meldungen | `InputReaderTests`, `CardValueTests` |
| NaN und Überlauf in Ergebnissen werden zur Bereichsmeldung | Nur mit `CalculatorCard` sicher | alle 24 Karten |
| Nach einem Fehler bleiben die letzten gültigen Ergebnisse ausgegraut stehen | Andere Darstellung | `CardTests`, ggf. `HomeTests` |
| Tab-Titel über JS statt `<PageTitle>` | Test des Titels zieht um | `HomeTests` → Vertragstest |

## Entscheidungen

| Nr. | Entscheidung | Datum |
|---|---|---|
| 1 | Die Basis kommt per **Git-Submodule** zu den Rechnern (siehe unten). Repos und Pages-Adressen bleiben | 06.12.2026 |
| 2 | Gearbeitet wird in den Klonen unter `calc-kit/calculators/`. Die Originale unter `source/repos/` werden nicht mehr benutzt. Ausgangslage: beide auf dem Stand von GitHub (ee `766d05c`, rf `de03f95`), alle Tests grün (ee 1149 + 575, rf 359 + 245) | 06.12.2026 |
| 3 | Namen: Projekte `CalcKit.Core`, `CalcKit.Web`, `CalcKit.Testing`, Namespaces `CalcKit.*`, Repo `yannick-korff/calc-kit` | 06.12.2026 |

## Einbindung per Git-Submodule

**calc-kit wird ein eigenes Repo** (`yannick-korff/calc-kit`):

```text
calc-kit/
  src/CalcKit.Core/          Bibliothek (Guard, Decibel, Scale, StandardValue, Phasor, PhysicalConstants)
  src/CalcKit.Web/           Razor Class Library (Kartenbasis, Eingaben, Navigation, Layout, Diagramme, CSS, JS)
  src/CalcKit.Testing/       Vertragstests, die die Rechner erben
  tests/CalcKit.Core.Tests/
  tests/CalcKit.Web.Tests/
  .github/workflows/         Tests der Basis; wiederverwendbarer Pages-Workflow
  calculators/               lokale Klone der Rechner, in .gitignore, nicht Teil des Repos
```

**Jeder Rechner** bekommt die Basis als Submodule unter `lib/calc-kit`, festgenagelt auf einen Commit:

| Stelle | Inhalt |
|---|---|
| Submodule anlegen | `git submodule add https://github.com/yannick-korff/calc-kit lib/calc-kit` |
| `Directory.Build.props` | `CalcKitRoot` = `lib\calc-kit\`, überschreibbar per Umgebungsvariable (z. B. auf die Arbeitskopie von calc-kit) |
| `src/X.Web/X.Web.csproj` | `<ProjectReference Include="$(CalcKitRoot)src\CalcKit.Web\CalcKit.Web.csproj" />` |
| `src/X.Core/X.Core.csproj` | `<ProjectReference Include="$(CalcKitRoot)src\CalcKit.Core\CalcKit.Core.csproj" />` |
| `tests/X.Web.Tests/*.csproj` | Verweis auf `CalcKit.Testing` |
| `Program.cs` | `await CalcKitHost.RunAsync(args, CalculatorApp.Options);` (kein eigenes `App.razor` mehr) |
| `index.html` | CSS und JS aus `_content/CalcKit.Web/` |
| `pages.yml` | ruft den wiederverwendbaren Workflow von calc-kit auf, der mit `submodules: true` auscheckt und an beide Stylesheets die Commit-Version hängt |

**Basis aktualisieren** (bewusst, je Rechner):

```powershell
git -C lib\calc-kit fetch
git -C lib\calc-kit checkout <commit oder tag>
git add lib/calc-kit
git commit -m "Update calc-kit"
```

oder kürzer `git submodule update --remote lib/calc-kit`, wenn immer der neueste Stand von `main` gewollt ist.

**Klonen:** `git clone --recurse-submodules …`. Wer ohne klont, holt es mit `git submodule update --init` nach.

**Arbeitsweise beim Ändern der Basis:** im Submodule eines Rechners ändern (ein vollwertiges Repo, nur vorher
`git switch main`, weil ein Submodule ohne Branch ausgecheckt wird), dort committen und pushen, dann im Rechner
den neuen Stand des Submodules committen. Der andere Rechner zieht nach, wenn er so weit ist.

**Versionen:** Tags wie `v1.0.0` in calc-kit, sobald die Basis steht. Der wiederverwendbare Workflow wird mit
demselben Tag aufgerufen (`uses: yannick-korff/calc-kit/.github/workflows/pages.yml@v1.0.0`), damit Workflow und
Submodule zusammenpassen.

## Offene Entscheidungen

1. ~~Wie die Basis zu den Rechnern kommt~~ → Git-Submodule (siehe oben).
2. ~~Wo gearbeitet wird~~ → Klone unter `calc-kit/calculators/`.
3. ~~Namen~~ → `CalcKit.Core`, `CalcKit.Web`, `CalcKit.Testing`, Namespace `CalcKit.*` (Entscheidung 3).
4. ~~Übernimmt rf-emc-calc typografisches Minus und RKM-Eingabe?~~ → Ja, seit Schritt 2.2 in beiden Rechnern.
5. ~~Komplexe Zahlen und Zeigerdiagramm~~ → `Phasor`, `ComplexEntry`, `ComplexInput` gehören zur Basis und stehen
   seit Schritt 2 in beiden Rechnern. `PhasorDiagram` bleibt in ee-calc, bis ein zweiter Rechner es nutzt.
6. **Neue Funktionen ruhen**, solange angeglichen wird. Sonst laufen beide Rechner weiter auseinander.
   Das Angleichen ist im Code fertig. Ob der Stopp mit dem Einbinden der Submodule endet, entscheidet der Nutzer.

## Reihenfolge

Grundsatz: Zusammenführen und Herausziehen nie im selben Schritt. Jeder Schritt ist ein Commit, danach laufen alle Tests.

1. ~~**Ausgangslage sichern.**~~ Erledigt am 06.12.2026 (siehe Entscheidung 2).
2. ~~**rf-emc-calc angleichen**~~, im eigenen Repo auf `main` (Commit und Push am Ende der Arbeit), in dieser Reihenfolge.
   **Erledigt am 06.12.2026**, siehe „Fortschritt“ unten.
   1. Core-Hilfen: `StandardValue`, `PhysicalConstants` (Vereinigung), `Phasor` neu.
   2. `NumberFormatting`, `InputReader`, ihre Tests. `GetLevelUnit` als Erweiterungsmember.
   3. `CalculatorCard`, `CardMessage`, `OptionalInputWarning`, `ResultRow`, `ResultGroup`. Die 24 Karten umstellen,
      in kleinen Gruppen (z. B. nach Kataloggruppe), mit `AssertNoBrokenNumber` in `CardTests`.
   4. Navigation: `CardNavigator`, `NavigationShell`, `navigation.js`, `Home`, `NotFound`.
   5. Diagramme: `FrequencyChartScale`, `FrequencyChart`, `SvgSubscriptText` und die übrigen allgemeinen ee-Diagramme. rf-Aufrufe umbenennen.
   6. CSS: allgemeine ee-Regeln übernehmen.
3. ~~**Erweiterungspunkte vorbereiten**~~, noch in beiden Repos getrennt: Katalog über DI, Optionsobjekt,
   Einheitenlisten in `EeUnits`/`RfUnits`, neutraler JS-Name, `SpectrumChart` umbenennen, CSS in Basis- und Fachteil trennen.
   Danach sind die allgemeinen Dateien in beiden Repos **identisch**. Das ist das Prüfkriterium für den nächsten Schritt.
   **Erledigt am 06.12.2026**, siehe „Fortschritt“ unten.
4. ~~**Herausziehen von unten nach oben**~~ in calc-kit. **Code erledigt am 06.12.2026**, siehe „Fortschritt“. Offen ist nur
   das Einbinden als Submodule (Git-Befehle beim Nutzer). Vorher: calc-kit als Repo auf GitHub anlegen und in beiden
   Rechnern als Submodule unter `lib/calc-kit` einbinden. Dann: `CalcKit.Core` → Web-Logik → Komponenten und Diagramme →
   Layout, CSS, JS → `CalcKit.Testing` → wiederverwendbarer Workflow. Je Schicht erst ee-calc umstellen, dann rf-emc-calc.
5. **Dritter Rechner als Probe:** nur Basis, Optionen, Einheiten, Karten und `index.html`. Muss etwas aus einem
   bestehenden Rechner kopiert werden, fehlt ein Erweiterungspunkt. Der kommt in die Basis, nicht in die Kopie.

## Fortschritt

### 06.12.2026: Abschnitte 2 und 3 angeglichen

rf-emc-calc hat die ee-calc-Fassungen übernommen, ee-calc hat zwei kleine Ergänzungen bekommen.

| Datei | Ergebnis |
|---|---|
| `StandardValue.cs`, `Phasor.cs` (neu in rf), `PhysicalConstants.cs` (Vereinigung, auch in ee) | identisch |
| `NumberFormatting.cs`, `InputReader.cs`, `ComplexEntry.cs` (neu in rf), `ResultGroup.razor`, `navigation.js` | identisch |
| `ShareValues.cs`, `CardNavigator.cs`, `NavigationShell.razor`, `Home.razor` | gleich bis auf Beispiele in Kommentaren und die App-Texte (Titel, Pins-Schlüssel, Suchbeispiel). Die werden in Schritt 3 zu Optionen |
| `CardLink.cs`, `CardCatalog.cs` | unverändert, Unterschiede nur in Kommentaren und im Katalog selbst (Schritt 3) |
| `UnitOption.cs` | unverändert, Listen bleiben je Rechner (Schritt 3) |
| Tests: `StandardValueTests`, `NumberFormattingTests`, `InputReaderTests`, `ShareValuesTests` | identisch |
| Tests: `PageTitleTests` (neu in rf) | gleich bis auf Karten-IDs und Titel |

Neu in rf-emc-calc, weil fachspezifisch: `Sharing/LevelUnitShareValues.cs` (Erweiterungsmethode `GetLevelUnit`,
vorher Teil von `ShareValues`) mit `LevelUnitShareValuesTests.cs`. Der Titeltest aus `HomeTests` ist in `PageTitleTests` aufgegangen.

**Geänderte Erwartungen in rf-emc-calc** (`CardValueTests`), nur das Minuszeichen, die Zahlen sind gleich:

| Test | vorher | jetzt |
|---|---|---|
| `TheLevelConverterFindsTheCarrierFromThePeakEnvelopePower` | `-5.11 dBm` | `−5.11 dBm` |
| `TheVswrCardShowsTheUncertaintyWithASecondPort` | `-0.56 dB` | `−0.56 dB` |
| `ThePathLossCardSubtractsTheOtherLosses` | `-44.99 dBm` | `−44.99 dBm` |
| `TheNoiseFloorCardAddsTheLossInFront` | `-110.18 dBm` | `−110.18 dBm` |
| `TheLevelConverterFindsTheCarrierFromTheAveragePower` | `-1.21 dBm` | `−1.21 dBm` |

Der Überlauftest in `InputReaderTests` nutzt jetzt in beiden Rechnern `1e308 MHz`, weil `MHz` in beiden Frequenzlisten steht.

**Tests:** rf-emc-calc 369 Core + 289 Web, ee-calc 1149 + 575, alle grün.
**Im Browser geprüft (rf-emc-calc):** Tab-Titel folgt der Karte, Ergebnisse mit „−“, `1k5` gleich `1500`,
`5m` gibt die Meldung „is not a number“, keine Fehler in der Konsole.

### 06.12.2026: Kartenbasis, Diagramme und CSS angeglichen (Schritte 2.3, 2.5, 2.6)

| Datei | Ergebnis |
|---|---|
| `CalculatorCard.cs`, `OptionalInputWarning.cs`, `CardMessage.razor`, `ResultRow.cs`, `SeriesSelect.razor`, `ComplexInput.razor` (alle neu in rf) | identisch |
| `ChartCurve.cs`, `ChartLegend.razor`, `FrequencyPlot.razor`, `LinePlot.razor`, `LinearChartScale.cs`, `SvgSubscriptText.razor`, `FrequencyChart.razor`, `FrequencyChartScale.cs` | identisch |
| `NotFound.razor` | identisch |
| Die 24 Karten in rf-emc-calc | erben von `CalculatorCard`: `Compute`, `ClearResults`, `Load` (ohne Rechnen), `SaveInputs`. Eigene `ShowResults(...)` heißen jetzt `FillResults(...)` |
| `AttenuationChart.razor`, `SpectrumChart.razor` (rf) | rufen `LinearGridLines` statt `DecibelGridLines` auf |
| `app.css` (rf) | allgemeiner Teil aus ee-calc, darunter ein eigener Abschnitt für die Legenden und Diagramme der rf-Karten. Die Trennung in Basis- und Fachdatei folgt in Schritt 3 |
| `CardTests.cs` | ee-Prüfgerüst (`AssertNoBrokenNumber`, Umschalttest für jedes Auswahlfeld, `ExtremeLinksDoNotBreakTheCard`) mit den rf-eigenen Fällen |

**Verhaltensänderungen in rf-emc-calc:**

- Nach einer ungültigen Eingabe bleiben die letzten gültigen Ergebnisse ausgegraut stehen (`.results.stale`), mit der Meldung darüber.
  Der Test zu `DecibelRatio` in `CardValueTests` prüft das jetzt.
- Ergebnisse, die NaN oder unendlich werden, zeigen die Bereichsmeldung statt einer kaputten Zahl. Wo unendlich ein
  richtiges Ergebnis ist, steht `mayBeInfinite: true`: X_C, Serienreaktanz und Resonanz in `ReactanceCard`
  (L oder C gleich 0), VSWR in `MismatchCard` (Totalreflexion).
- `path-loss` und `antenna-factor` zeigen bei absurden Gewinnen (z. B. 1e12 dB) die Bereichsmeldung statt „∞ W“.
- `DecouplingCard` prüft die Eckfrequenzen und Impedanzen mit `CheckFinite`, bevor sie das Diagramm zeichnet.
  Vorher konnte NaN im SVG landen.
- `TrapezoidCard` braucht keinen eigenen try/catch mehr, sondern prüft die zweite Eckfrequenz mit `CheckFinite`.
- `WavelengthCard`: Laden übernimmt Kabelvorgabe, Verkürzungsfaktor und Permittivität, ohne zu rechnen. Gerechnet wird
  einmal in der Basis.
- Eigene Meldungen behalten `FieldUnits`, `LevelConverter` und `Mismatch` (z. B. „The impedance must be a positive number.“).

**Tests:** rf-emc-calc 369 Core + 313 Web (vorher 289, +24 durch den Umschalttest), ee-calc 1149 + 575, alle grün.
**Im Browser geprüft (rf-emc-calc):** 24 Karten, 13 Diagramme, kein NaN in einem SVG, ausgegraute Ergebnisse
nach `5m` im Level converter, Diagramme und Legenden in `decoupling` und `trapezoid` richtig, keine Fehler in der Konsole.

**Blieb für Schritt 3:** App-Texte als Optionen, Katalog über DI, Einheitenlisten, JS-Name, `SpectrumChart`, CSS-Trennung (erledigt, siehe unten).

### 06.12.2026: Erweiterungspunkte vorbereitet (Schritt 3)

Was jeder Rechner der Basis mitgibt, steht jetzt an einer Stelle: `CalculatorApp.cs` im Web-Projekt. Die allgemeinen
Dateien lesen alles daraus und sind in beiden Repos **identisch** (bis auf den Namespace `EeCalc`/`RfCalc`).

| Erweiterungspunkt | Umsetzung |
|---|---|
| Name, Titel der Startseite, Untertitel, Repo-Link, Beispiel im Suchfeld, Kurzname (Pfad `~/ee-calc`, Pins-Schlüssel `ee-calc.pinned`) | `CalcKitOptions` (neu, allgemein), gefüllt in `CalculatorApp.Options` |
| Kartenkatalog und Gruppen | `CardCatalog` ist eine Klasse mit `Groups`, `All`, `Find`, `Search`. Die Karten stehen in `CalculatorApp.Catalog` |
| Dienste | `CalcKitServices.AddCalcKit(options)` registriert Optionen, Katalog und `CardNavigator`. `Program.cs` ist in beiden Rechnern gleich |
| Datalists im Layout | `CalcKitOptions.PageExtras`: ein Komponententyp, den `MainLayout` am Ende der Seite zeigt (`Layout/PageDatalists.razor` je Rechner) |
| Einheitenlisten | `UnitOption` hat nur noch Klasse und `ToSi` (Konstruktor öffentlich). Die Listen stehen in `Inputs/EeUnits.cs` bzw. `Inputs/RfUnits.cs`, Inhalt unverändert |
| JS-Name | `window.calcKitNavigation` in beiden |
| `SpectrumChart` | ee: `HarmonicBarChart` (mit `SpectrumBar` in eigener Datei, vorher in `ChartCurve.cs`), rf: `TrapezoidSpectrumChart` |
| CSS | `wwwroot/css/calc-kit.css` (allgemein, identisch) und `app.css` (nur eigene Karten). `index.html` lädt beide, der Pages-Workflow hängt an beide die Commit-Version |

**Geprüft:** die alten ee-Regeln stehen alle in `calc-kit.css` + `app.css` (Regel für Regel verglichen), einzige Änderung:
`.chart .phasor-label` steht als eigene Regel in ee `app.css` statt in der gemeinsamen Gruppe mit `.marker-label`.

**Tests gleichgezogen:** `CardCatalogTests`, `HomeTests`, `NavigationShellTests`, `PageTitleTests`, `CardLinkTests`,
`SubscriptTests`, `InputReaderTests`, `ShareValuesTests` sind identisch. Ihre Beispielkarten kommen aus `SampleCards.cs`
(je Rechner: zwei Karten und drei Suchen), `InputReaderTests` und `ShareValuesTests` haben eine eigene Einheitenliste.
Das sind die Vorlagen für die Vertragstests in `CalcKit.Testing`.

**Weiterhin verschieden, weil fachspezifisch:** `CalculatorApp.cs`, `PageDatalists.razor`, `EeUnits`/`RfUnits`, `app.css`,
`index.html`, `launchSettings.json`, `SampleCards.cs`, `CardTests.cs` (Regressionsfälle), `CardValueTests.cs`, Karten und Core-Fachteile.

**Tests:** ee-calc 1149 + 575, rf-emc-calc 369 + 315 (+2 durch die ee-Fassung von `SubscriptTests`), alle grün.
**Im Browser geprüft (beide):** Überschrift, Untertitel, Repo-Link, Datalist, Suchfeld-Beispiel, Pfad und Tab-Titel einer Karte,
beide Stylesheets geladen, Zeiger- und Balkenstile (ee), Legenden und Diagramme (rf), Pins weiter unter `rf-emc-calc.pinned`.

**Für Schritt 4 zu wissen:** `CardTests` braucht als Vertragstest noch Parameter (Katalog, feindliche Enum-Werte,
Regressionsfälle). Der README-Abschnitt über die Styles nennt jetzt `calc-kit.css`; die gemeinsamen README-Teile ziehen
erst mit Schritt 4 nach calc-kit.

### 06.12.2026: Basis nach calc-kit gezogen (Schritt 4, ohne Submodule)

calc-kit hat jetzt `CalcKit.slnx`, `global.json`, `LICENSE`, `README.md` und:

| Projekt | Inhalt | Tests |
|---|---|---|
| `src/CalcKit.Core` | `Guard` (jetzt `public`), `Decibel`, `Scale`, `StandardValue`, `Phasor`, `PhysicalConstants` | `tests/CalcKit.Core.Tests`: 17 (`DecibelTests`, `StandardValueTests`) |
| `src/CalcKit.Web` | Razor Class Library mit den 36 gemeinsamen Web-Dateien: Optionen, Kartenbasis, Eingaben, Navigation, Teilen, Komponenten, allgemeine Diagramme, `MainLayout`, `NavigationShell`, `Home`, `NotFound`, `calc-kit.css`, `masonry.js`, `navigation.js` (unter `_content/CalcKit.Web/`, Skripte mit Fingerprint, ohne .br/.gz) | `tests/CalcKit.Web.Tests`: 104 (`InputReader`, `NumberFormatting`, `ShareValues`, `CardLink`, `Subscript`, `OptionalInputWarning`) |
| `src/CalcKit.Testing` | Vertragstests `CardContract`, `CardCatalogContract`, `HomeContract`, `NavigationShellContract`, `PageTitleContract`, generisch über `ICalculatorUnderTest` (statische Member: Optionen, Web-Projekt, zwei Beispielkarten, Suchen, ein Enum-Wert) | laufen in den Rechnern |
| `.github/workflows/pages.yml` | wiederverwendbarer Test- und Pages-Workflow (`workflow_call`, Eingaben `solution` und `web-project`) | – |
| `.github/workflows/ci.yml` | Tests von calc-kit selbst | – |

**In beiden Rechnern:** `Directory.Build.props` mit `CalcKitRoot` (Standard `lib\calc-kit\`); Verweise auf CalcKit.Core,
CalcKit.Web und CalcKit.Testing über `$(CalcKitRoot)`; `App.razor` mit `AdditionalAssemblies`; `index.html` lädt CSS und
Skripte aus `_content/CalcKit.Web/`; `pages.yml` ruft `yannick-korff/calc-kit/.github/workflows/pages.yml@main` auf;
`TestedCalculator.cs` + `ContractTests.cs` statt der kopierten Tests, `CardTests.cs` nur noch mit den Regressionsfällen.
Leere App-Namespaces (`Navigation`, `Pages`, ee `Sharing`, rf `Components`) sind weg. README ergänzt (Submodule, Klonen, `CalcKitRoot`).

**Bewusst anders als oben geplant:** Die Projekte der Basis stehen **nicht** in `EeCalc.slnx`/`RfCalc.slnx`. Sie werden über
die Verweise mitgebaut; eine Solution-Zeile würde immer `lib/calc-kit` nennen, auch wenn `CalcKitRoot` woanders hinzeigt.
Die Basis wird über `CalcKit.slnx` bearbeitet.

**Tests:** calc-kit 17 + 104, ee-calc 1132 + 471, rf-emc-calc 352 + 212, alle grün. Zusammen gleich viele wie vorher
(ee 1149 + 575, rf 369 + 315), weil jeder Rechner die Basistests nicht mehr selbst enthält.
**Geprüft:** `dotnet publish` von ee-calc mit den Schritten des Workflows (Basispfad, `?v=` an beiden Stylesheets);
beide Rechner im Browser: Stylesheets und Skripte aus `_content/CalcKit.Web/`, Seite für unbekannte Adressen,
ausgegraute Ergebnisse, Tab-Titel, keine Fehler in der Konsole.

**Gebaut wurde gegen die Arbeitskopie** (`CalcKitRoot` = `calc-kit\`), weil das Submodule erst nach dem ersten Push von
calc-kit angelegt werden kann. Bis dahin baut ein Rechner nur mit gesetztem `CalcKitRoot`.

### 06.12.2026: Kleine Punkte

| Punkt | Ergebnis |
|---|---|
| Paketversionen zentral | `Directory.Packages.props` in calc-kit (`ManagePackageVersionsCentrally`, ASP.NET Core über `$(AspNetCoreVersion)`). Die Rechner importieren sie über `$(CalcKitRoot)`; kein `PackageReference` hat mehr ein `Version` |
| Gemeinsame README-Teile | Navigation (Knöpfe, Auswahl, Tastenkürzel, Touch), Konventionen (markierte Ergebnisse, Beschriftungen, geteilte Links, Zahleneingabe, Ergebnisse) und Deployment stehen in der README von calc-kit. Die Rechner behalten ihre Beispiele, Gruppen und Fachkonventionen und verweisen auf die Anker `#navigation`, `#conventions`, `#deployment` |
| Workflow auf Tag | Beide Rechner rufen `pages.yml@v1.0.0` auf. README von calc-kit: neue Version = neuer Tag, Rechner zieht Submodule und Tag in `pages.yml` zusammen nach |
| Entscheidung 3 (Namen) | als entschieden eingetragen |
| Icon-Skript (optional) | **ausgelassen.** Die SVGs sind je Rechner zwei kleine Dateien; die PNGs (`favicon-48.png`, `apple-touch-icon.png`, `og-image.png`) brauchen einen Renderer (z. B. Inkscape oder ein Node-Paket), den das Repo sonst nicht braucht. Lohnt sich erst, wenn der dritte Rechner sein Icon bekommt |

**Tests:** calc-kit 17 + 104, ee-calc 1132 + 471, rf-emc-calc 352 + 212, alle grün, 0 Warnungen.

### 06.12.2026: Weitere Teile in die Basis

| Teil | Ergebnis |
|---|---|
| Projekteinstellungen | `build/CalcKit.Calculator.props` in calc-kit, eingebunden von `Directory.Build.props` der Rechner. Setzt je nach Namensende (`.Core`, `.Web`, `.Core.Tests`, `.Web.Tests`) Zielframework, `InvariantGlobalization`, `CompressionEnabled`, Pakete, Verweise auf calc-kit und dessen Namespaces. Die `.csproj` der Rechner nennen nur noch das eigene Projekt und die eigenen Namespaces. Ein leeres `Directory.Build.props` in calc-kit hält die Einstellungen der Rechner von den Projekten der Basis fern, wenn sie als Submodule darin liegt |
| Test-Hilfen | `CardTestContext<T>` in `CalcKit.Testing`: Dienste, `RenderCard`, `LoadInputs`/`LoadInputsAsync` (aus Link-Text oder `ShareValues`), `SaveInputs`, `FindRow`, `RowValue`. `CardContract`, beide `CardValueTests` und ees `OptionalInputWarningTests` erben davon |
| Grundformeln | `Reactance` (aus rf) und `FirstOrderCorner` (die überlaufsichere Fassung aus ee: Eckfrequenz von RC und RL, C und L für eine Eckfrequenz, R ∥ R_L) in `CalcKit.Core`, mit 12 Tests. ees `Resonance.UndampedHz` nutzt `Reactance`. `RcFilter` (rf) und `FirstOrderFilter` (ee) behalten nur ihre fachlichen Teile. Die beiden `FilterType` bleiben getrennt, weil ee nur Tief- und Hochpass kennt |
| Zahlenfelder | `NumberField` in `CalcKit.Web/Components`: Beschriftung (mit tiefgestelltem Index bei „_“), Feld mit `inputmode="decimal"`, optional die Einheitenauswahl, `List`, `Placeholder`, `Disabled`, `LabelClass`, `Changed`. 307 der 310 Zahlenfelder nutzen es, auch `ComplexInput`. Nur die Felder in Tabellenzellen (ee `harmonics`, `unbalanced`) bleiben eigene `<input>`, weil sie keine Beschriftung haben. 6 Tests |

**Verhaltensänderung in rf-emc-calc:** Eine Eckfrequenz im RC-Filter, die über- oder unterläuft, gibt jetzt die Meldung statt 0 oder ∞ (wie in ee).

**Tests:** calc-kit 29 + 110, ee-calc 1127 + 471, rf-emc-calc 344 + 212, alle grün, 0 Warnungen. Die 13 Formeltests aus den Rechnern stehen jetzt als 12 Tests in calc-kit.
**Im Browser geprüft (beide):** Tippen rechnet sofort, Einheitenwechsel, ungültige Eingabe mit ausgegrauten Ergebnissen, komplexe Eingabe, Bauteilliste (ee `series-parallel`, rf `decoupling` mit schmalen Feldern), gesperrte Felder, Datalists, Platzhalter, keine Fehler in der Konsole.

### 06.12.2026: Ergebnisrahmen und Auswahlfelder in die Basis

| Teil | Ergebnis |
|---|---|
| `CardResults` | In `CalcKit.Web/Cards`: Meldungszeile (Fehler und Warnung) und darunter die Ergebnisse, ausgegraut nach ungültiger Eingabe. 54 Karten enden mit `<CardResults Of="this">`. `errorMessage`, `warningMessage`, `ShowResults` und `ResultsClass` sind dafür `protected internal`. 23 Karten gaben die Warnung bisher nicht weiter, sie setzen aber auch keine, also ändert sich nichts. `lc-filter` und `trapezoid` behalten ihren eigenen Aufbau, weil sie zusätzlich auf ein Ergebnisobjekt warten |
| `ChoiceField<TValue>` | Auswahlfeld mit Beschriftung, Optionen als Inhalt, Wert als Enum oder Text, `Disabled`, `LabelClass`, `Changed`. 97 von 98 Auswahlfeldern, auch das CISPR-Band in `noise-floor`. Nur das Auswahlfeld in der Tabelle von `unbalanced` bleibt ein `<select>` |
| `CheckField` | Check-Box mit Beschriftung, die beiden in rf (`level-converter`, `noise-floor`) |

**Tests:** calc-kit 29 + 115 (5 neue für `ChoiceField` und `CheckField`), ee-calc 1127 + 471, rf-emc-calc 344 + 212, alle grün, 0 Warnungen.
**Im Browser geprüft (beide):** Auswahl wechselt Beschriftungen und Ergebnisse (Ohm's law, Resonance, RC filter), gesperrte Felder bei DC und ohne Vorverstärker, Check-Boxen, CISPR-Band setzt RBW und Einheit, Warnung im Nahfeld, ausgegraute Ergebnisse und ihre Rückkehr, keine Fehler in der Konsole.

### 06.12.2026: App-Start in die Basis

| Teil | Ergebnis |
|---|---|
| `CalcKitApp.razor` | Router in `CalcKit.Web` mit Layout, Fokus auf `h1` und `NotFound`. Die Assemblies der Karten liest er aus dem Katalog, ein Rechner muss sie nicht nennen |
| `CalcKitHost.RunAsync(args, options)` | Baut den WebAssembly-Host mit `CalcKitApp` und `HeadOutlet`, ruft `AddCalcKit` und startet. `CalcKit.Web` verweist dafür auf `Microsoft.AspNetCore.Components.WebAssembly` |
| Rechner | `App.razor` gelöscht, `Program.cs` ist ein Aufruf |
| `AppContract` | In `CalcKit.Testing`: Startseite mit Name und allen Karten, unbekannte Adresse zeigt `NotFound`. Je Rechner `class AppTests : AppContract<TestedCalculator>` |

**Bewusst nicht ausgelagert:** die Achse des Wasserfalls in rf über `LinearAxis` und `FrequencyChartScale.SampleFrequencies`. Beide nutzt nur ein Rechner, und in die Basis kommt nur, was ein zweiter braucht.

**Tests:** calc-kit 29 + 115, ee-calc 1127 + 473, rf-emc-calc 344 + 214 (je 2 neue `AppTests`), alle grün, 0 Warnungen. rf zusätzlich im Release veröffentlicht.
**Im Browser geprüft (beide):** Startseite mit Name und allen Karten (ee 32, rf 24), `/no-such-page` zeigt die Seite für unbekannte Adressen, keine Fehler in der Konsole.

**Offen:**
- calc-kit committen, auf GitHub anlegen und `v1.0.0` taggen, dann in beiden Rechnern `git submodule add … lib/calc-kit` (Befehle beim Nutzer).
  Der Tag muss vor dem ersten Push der Rechner auf GitHub sein, sonst findet ihr Pages-Lauf den Workflow nicht.
- Danach ohne `CalcKitRoot` bauen und testen, den Pages-Lauf beider Rechner prüfen, `CalcKitRoot` aus `.claude/launch.json` nehmen.
- Entscheidung 6 (Funktionsstopp) aufheben oder nicht: beim Nutzer.
- Schritt 5: dritter Rechner als Probe. Thema steht noch aus.
