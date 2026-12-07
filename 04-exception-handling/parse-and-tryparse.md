
# Parse und TryParse in C#

Benutzereingaben über die Konsole werden in C#
zunächst als Zeichenketten eingelesen.

Für mathematische Berechnungen müssen diese
Zeichenketten häufig in numerische Datentypen
umgewandelt werden.

Dafür stehen unter anderem Parse und TryParse
zur Verfügung.

## Benutzereingaben mit Console.ReadLine()

```csharp
Console.Write("Bitte Alter eingeben: ");

string eingabe = Console.ReadLine() ?? "";
```

Auch wenn der Benutzer eine Zahl eingibt,
handelt es sich zunächst um einen string.

Für eine Berechnung muss die Eingabe
entsprechend umgewandelt werden.

## Parse

Parse wandelt eine Zeichenkette in einen
bestimmten Datentyp um.

```csharp
string eingabe = "42";

int zahl = int.Parse(eingabe);

Console.WriteLine(zahl + 10);
```

Ausgabe:

```text
52
```

## Parse mit unterschiedlichen Datentypen

```csharp
int ganzzahl = int.Parse("42");
long grosseZahl = long.Parse("5000000000");
double temperatur = double.Parse("25");
decimal preis = decimal.Parse("19");
bool status = bool.Parse("true");
```

Bei Dezimalzahlen müssen die jeweiligen
Spracheinstellungen berücksichtigt werden.

## Probleme bei Parse

Enthält die Zeichenkette keinen gültigen
Wert, kann eine Exception ausgelöst werden.

```csharp
int zahl = int.Parse("Hallo");
```

Hier entsteht eine FormatException.

Weitere mögliche Fehler:

| Eingabe | Mögliche Exception bei int.Parse |
|---|---|
| "Hallo" | FormatException |
| "" | FormatException |
| "2.5" | FormatException |
| "999999999999999" | OverflowException |
| null | ArgumentNullException |

## Parse mit try-catch

Eine Exception kann mithilfe von try-catch
abgefangen werden.

```csharp
try
{
    Console.Write("Bitte Zahl eingeben: ");

    int zahl = int.Parse(Console.ReadLine() ?? "");

    Console.WriteLine($"Zahl: {zahl}");
}
catch (FormatException)
{
    Console.WriteLine("Ungültiges Zahlenformat.");
}
catch (OverflowException)
{
    Console.WriteLine("Zahl außerhalb des Wertebereichs.");
}
```

Das Programm kann dadurch auch nach einer
ungültigen Eingabe weiter ausgeführt werden.

## TryParse

TryParse versucht ebenfalls, eine Zeichenkette
in einen bestimmten Datentyp umzuwandeln.

Im Gegensatz zu Parse wird bei einer
gewöhnlichen ungültigen Eingabe keine
Exception ausgelöst.

```csharp
string eingabe = "42";

bool erfolgreich =
    int.TryParse(eingabe, out int zahl);

Console.WriteLine(erfolgreich);
Console.WriteLine(zahl);
```

Ausgabe:

```text
True
42
```

TryParse liefert einen booleschen Rückgabewert:

- true: Die Umwandlung war erfolgreich.
- false: Die Umwandlung ist fehlgeschlagen.

Die umgewandelte Zahl wird über den
out-Parameter bereitgestellt.

## Ungültige Eingaben mit TryParse

```csharp
bool erfolgreich =
    int.TryParse("Hallo", out int zahl);

Console.WriteLine(erfolgreich);
Console.WriteLine(zahl);
```

Ausgabe:

```text
False
0
```

Bei einer fehlgeschlagenen int-Umwandlung
enthält der out-Parameter den Wert 0.

Dieser Wert sollte nicht ohne vorherige
Erfolgsprüfung weiterverarbeitet werden.

## TryParse mit einer if-Anweisung

```csharp
Console.Write("Bitte Zahl eingeben: ");

if (int.TryParse(Console.ReadLine(), out int zahl))
{
    Console.WriteLine($"Gültige Zahl: {zahl}");
}
else
{
    Console.WriteLine("Ungültige Eingabe.");
}
```

Diese Variante eignet sich besonders für
interaktive Konsolenanwendungen.

## TryParse mit unterschiedlichen Datentypen

```csharp
int.TryParse("42", out int ganzzahl);

double.TryParse("25", out double temperatur);

decimal.TryParse("19", out decimal preis);

bool.TryParse("true", out bool status);
```

Das grundlegende Prinzip bleibt bei
allen Beispielen gleich.

In einer realen Anwendung sollte der
boolesche Rückgabewert überprüft werden.

## Umwandlung und Datenvalidierung

Eine erfolgreiche Typumwandlung bedeutet
nicht automatisch, dass der eingegebene
Wert fachlich gültig ist.

Beispielsweise kann "-5" erfolgreich in
eine Ganzzahl umgewandelt werden.

Als Artikelmenge wäre dieser Wert
jedoch ungültig.

```csharp
Console.Write("Gewünschte Menge: ");

if (!int.TryParse(Console.ReadLine(), out int menge)
    || menge <= 0)
{
    Console.WriteLine("Ungültige Menge.");
}
else
{
    Console.WriteLine($"Artikelmenge: {menge}");
}
```

Hier werden zwei unterschiedliche
Prüfungen miteinander kombiniert:

1. Ist die Eingabe eine gültige Ganzzahl?
2. Ist die Artikelmenge größer als 0?

## Kurzschlussauswertung

Der logische ODER-Operator || verwendet
eine Kurzschlussauswertung.

```csharp
if (!int.TryParse(eingabe, out int menge)
    || menge <= 0)
{
    Console.WriteLine("Ungültige Eingabe.");
}
```

Ist die erste Bedingung bereits wahr,
muss die zweite Bedingung nicht mehr
ausgewertet werden.

Dadurch können Prüfungen effizient
miteinander kombiniert werden.

## Eingaben wiederholen

Mithilfe einer Schleife kann der Benutzer
so lange zur Eingabe aufgefordert werden,
bis ein gültiger Wert vorliegt.

```csharp
int alter;

while (true)
{
    Console.Write("Bitte Alter eingeben: ");

    if (int.TryParse(Console.ReadLine(), out alter)
        && alter >= 0
        && alter <= 120)
    {
        break;
    }

    Console.WriteLine("Ungültiges Alter.");
}

Console.WriteLine($"Alter: {alter}");
```

Die Schleife endet erst, wenn alle
Bedingungen erfüllt sind.

Der Wertebereich von 0 bis 120 Jahren
ist eine beispielhafte Validierungsregel.

## Dezimalzahlen und Spracheinstellungen

Bei double und decimal können unterschiedliche
Dezimaltrennzeichen verwendet werden.

In Deutschland wird normalerweise ein
Komma als Dezimaltrennzeichen verwendet.

```csharp
decimal preis = decimal.Parse("4,99");
```

Bei englischen Spracheinstellungen wird
häufig ein Punkt verwendet.

Für eine sprachunabhängig festgelegte
Verarbeitung kann CultureInfo verwendet werden.

```csharp
using System.Globalization;

bool erfolgreich = decimal.TryParse(
    "4.99",
    NumberStyles.Number,
    CultureInfo.InvariantCulture,
    out decimal preis);

if (erfolgreich)
{
    Console.WriteLine(preis);
}
```

InvariantCulture verwendet bei Dezimalzahlen
einen Punkt als Dezimaltrennzeichen.

Das ist beispielsweise bei standardisierten
Dateiformaten und beim Datenaustausch hilfreich.

## Praktisches Beispiel: Parkhausabrechnung

In meiner Parkhausabrechnung muss die
eingegebene Parkdauer überprüft werden.

```csharp
Console.Write("Parkdauer in Minuten: ");

if (!int.TryParse(Console.ReadLine(), out int minuten))
{
    Console.WriteLine("Bitte eine Ganzzahl eingeben.");
}
else if (minuten < 0 || minuten > 1440)
{
    Console.WriteLine("Ungültige Parkdauer.");
}
else
{
    Console.WriteLine($"Parkdauer: {minuten} Minuten");
}
```

Die zulässige Parkdauer liegt in diesem
vereinfachten Beispiel zwischen 0 und
1440 Minuten.

## Praktisches Beispiel: Shop-Anwendung

In meiner Shop-Anwendung wird TryParse
verwendet, um Artikelmengen einzulesen.

```csharp
Console.Write("Gewünschte Menge: ");

if (!int.TryParse(Console.ReadLine(), out int menge)
    || menge <= 0)
{
    Console.WriteLine("Ungültige Menge.");
}
else if (wagen.ArtikelHinzufuegen(artikel, menge))
{
    Console.WriteLine("Artikel hinzugefügt.");
}
else
{
    Console.WriteLine("Nicht genügend Ware vorhanden.");
}
```

Dabei werden drei unterschiedliche
Anforderungen berücksichtigt:

- Die Eingabe muss eine Ganzzahl sein.
- Die Menge muss größer als 0 sein.
- Es muss genügend Lagerbestand vorhanden sein.

Die eigentliche Bestandsprüfung erfolgt
innerhalb der Einkaufswagenklasse.

## Parse und TryParse im Vergleich

| Eigenschaft | Parse | TryParse |
|---|---|---|
| Typumwandlung | Ja | Ja |
| Rückgabewert | Umgewandelter Wert | bool |
| Ergebnis über out | Nein | Ja |
| Exception bei ungültigem Zahlenformat | Ja | Nein |
| Für Benutzereingaben geeignet | Mit Fehlerbehandlung | Besonders geeignet |

## Testfälle

Beispiel für eine gültige Artikelmenge,
die größer als 0 sein muss:

| Eingabe | TryParse erfolgreich | Menge gültig |
|---|---|---|
| "3" | Ja | Ja |
| "100" | Ja | Ja |
| "0" | Ja | Nein |
| "-5" | Ja | Nein |
| "Hallo" | Nein | Nein |
| "2,5" | Nein | Nein |
| "" | Nein | Nein |
| "999999999999999" | Nein | Nein |

Solche Testfälle helfen dabei, die
Eingabevalidierung systematisch zu überprüfen.

## Häufige Fehler

- Benutzereingaben direkt mit Parse verarbeiten,
  ohne mögliche Exceptions zu berücksichtigen.
- Den Rückgabewert von TryParse ignorieren.
- Typumwandlung und Datenvalidierung verwechseln.
- Negative Zahlen nicht überprüfen.
- Ungültige Wertebereiche zulassen.
- Unterschiedliche Dezimaltrennzeichen ignorieren.
- Den out-Parameter falsch verwenden.

## Merksätze

- Console.ReadLine liefert eine Zeichenkette
  oder null.
- Parse wandelt Zeichenketten in andere
  Datentypen um.
- Parse kann Exceptions auslösen.
- TryParse liefert einen booleschen Rückgabewert.
- out stellt den umgewandelten Wert bereit.
- Erfolgreiche Typumwandlung bedeutet nicht
  automatisch gültige Eingabe.
- TryParse eignet sich besonders für
  Benutzereingaben.
- Datenvalidierung verbessert die Stabilität
  eines Programms.

---

[Zurück zur Übersicht](../README.md)
