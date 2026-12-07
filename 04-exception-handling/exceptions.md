
# Fehlerbehandlung in C#

Bei der Ausführung eines Programms können
unerwartete Fehler auftreten.

Mithilfe der Fehlerbehandlung können solche
Fehler kontrolliert verarbeitet werden, anstatt
das Programm unkontrolliert abstürzen zu lassen.

## Arten von Programmierfehlern

| Fehlerart | Beschreibung |
|---|---|
| Syntaxfehler | Fehler im Aufbau des Quellcodes |
| Compilerfehler | Fehler, die beim Kompilieren erkannt werden |
| Laufzeitfehler | Fehler während der Programmausführung |
| Logikfehler | Das Programm läuft, liefert aber falsche Ergebnisse |

Syntaxfehler gehören zu den Compilerfehlern.

## Syntaxfehler

```csharp
int zahl = 10
Console.WriteLine(zahl);
```

Hier fehlt das Semikolon hinter der
Variablendeklaration.

Der Compiler erkennt den Fehler.

## Laufzeitfehler

```csharp
int zahl = int.Parse("Hallo");
```

Der Quellcode ist syntaktisch korrekt.

Während der Ausführung entsteht jedoch
eine FormatException, da die Zeichenkette
nicht in eine Ganzzahl umgewandelt werden kann.

## Logikfehler

```csharp
int a = 10;
int b = 5;

int summe = a - b;

Console.WriteLine(summe);
```

Das Programm lässt sich ausführen.

Anstatt einer Addition wird jedoch eine
Subtraktion durchgeführt.

Erwartetes Ergebnis: 15

Tatsächliches Ergebnis: 5

Solche Fehler können beispielsweise durch
gezielte Tests erkannt werden.

## Was ist eine Exception?

Eine Exception ist eine Ausnahme, die während
der Programmausführung ausgelöst werden kann.

Wird eine Exception nicht behandelt, kann
das Programm beendet werden.

C# stellt verschiedene Exception-Typen zur
Verfügung.

## Häufige Exceptions

| Exception | Ursache |
|---|---|
| FormatException | Ungültiges Eingabeformat |
| DivideByZeroException | Ganzzahl- oder Decimal-Division durch 0 |
| NullReferenceException | Zugriff über eine Nullreferenz |
| IndexOutOfRangeException | Ungültiger Arrayindex |
| ArgumentException | Ungültiges Argument |
| ArgumentNullException | Unzulässiger Nullwert |
| ArgumentOutOfRangeException | Argument außerhalb des erlaubten Bereichs |
| OverflowException | Zahlenwert außerhalb des darstellbaren Bereichs |
| FileNotFoundException | Datei wurde nicht gefunden |
| KeyNotFoundException | Dictionary-Schlüssel existiert nicht |

## try-catch

Mit try-catch können Exceptions abgefangen
und behandelt werden.

```csharp
try
{
    int zahl = int.Parse("Hallo");

    Console.WriteLine(zahl);
}
catch (FormatException)
{
    Console.WriteLine("Ungültige Eingabe.");
}
```

### Ablauf

1. Der Code innerhalb des try-Blocks wird ausgeführt.
2. Eine Exception tritt auf.
3. Der verbleibende try-Block wird übersprungen.
4. Der passende catch-Block wird ausgeführt.
5. Das Programm kann anschließend weiterlaufen.

## Mehrere catch-Blöcke

Unterschiedliche Exceptions können individuell
behandelt werden.

```csharp
try
{
    Console.Write("Erste Zahl: ");
    int a = int.Parse(Console.ReadLine() ?? "");

    Console.Write("Zweite Zahl: ");
    int b = int.Parse(Console.ReadLine() ?? "");

    int ergebnis = a / b;

    Console.WriteLine(ergebnis);
}
catch (FormatException)
{
    Console.WriteLine("Bitte gültige Zahlen eingeben.");
}
catch (DivideByZeroException)
{
    Console.WriteLine("Division durch 0 nicht erlaubt.");
}
catch (OverflowException)
{
    Console.WriteLine("Der Zahlenwert ist zu groß oder zu klein.");
}
```

Dadurch kann für unterschiedliche Fehlerursachen
eine passende Fehlermeldung ausgegeben werden.

## Exception-Informationen auslesen

Eine Exception kann zusätzliche Informationen
über den aufgetretenen Fehler enthalten.

```csharp
try
{
    int zahl = int.Parse("Hallo");
}
catch (FormatException ex)
{
    Console.WriteLine(ex.Message);
}
```

| Eigenschaft | Bedeutung |
|---|---|
| Message | Beschreibung des Fehlers |
| StackTrace | Informationen zum Aufrufverlauf |
| InnerException | Gegebenenfalls zugrunde liegende Exception |

Diese Informationen können bei der Fehlersuche
und beim Debugging hilfreich sein.

## Allgemeine Fehlerbehandlung

Mit Exception können auch allgemeinere
Exceptions abgefangen werden.

```csharp
try
{
    int zahl = int.Parse("Hallo");
}
catch (Exception ex)
{
    Console.WriteLine($"Fehler: {ex.Message}");
}
```

Wenn möglich, sollten konkrete Exception-Typen
behandelt werden.

Spezifische catch-Blöcke müssen vor allgemeineren
catch-Blöcken stehen.

```csharp
try
{
    int zahl = int.Parse("Hallo");
}
catch (FormatException)
{
    Console.WriteLine("Ungültiges Format.");
}
catch (Exception ex)
{
    Console.WriteLine($"Sonstiger Fehler: {ex.Message}");
}
```

## finally

Der finally-Block wird beim regulären Verlassen
der try-catch-Struktur ausgeführt, unabhängig
davon, ob eine Exception aufgetreten ist.

```csharp
try
{
    int zahl = int.Parse("Hallo");

    Console.WriteLine(zahl);
}
catch (FormatException)
{
    Console.WriteLine("Ungültige Eingabe.");
}
finally
{
    Console.WriteLine("Verarbeitung abgeschlossen.");
}
```

Ausgabe:

```text
Ungültige Eingabe.
Verarbeitung abgeschlossen.
```

finally eignet sich beispielsweise für
Aufräumarbeiten und die Freigabe von Ressourcen.

Bei einem abrupten Prozessabbruch ist die
Ausführung von finally nicht garantiert.

## Eigene Exceptions mit throw auslösen

Exceptions können auch bewusst ausgelöst werden.

```csharp
static decimal BerechnePreis(decimal preis, int menge)
{
    if (preis < 0)
    {
        throw new ArgumentException(
            "Der Preis darf nicht negativ sein.");
    }

    if (menge <= 0)
    {
        throw new ArgumentOutOfRangeException(
            nameof(menge));
    }

    return preis * menge;
}
```

Dadurch wird verhindert, dass ungültige Daten
weiterverarbeitet werden.

## nameof

Mit nameof kann der Name einer Variable,
eines Parameters oder eines anderen benannten
Programmelements ermittelt werden.

```csharp
throw new ArgumentOutOfRangeException(
    nameof(menge));
```

nameof(menge) ergibt die Zeichenkette "menge".

Im Gegensatz zu einer fest geschriebenen
Zeichenkette kann der Compiler den verwendeten
Bezeichner überprüfen.

## Exceptions erneut auslösen

Eine abgefangene Exception kann mit throw
weitergegeben werden.

```csharp
try
{
    int zahl = int.Parse("Hallo");
}
catch (FormatException)
{
    Console.WriteLine("Fehler wurde erkannt.");

    throw;
}
```

Mit throw; bleibt der ursprüngliche
StackTrace erhalten.

Die Exception muss anschließend an einer
anderen Stelle behandelt werden, wenn das
Programm weiterlaufen soll.

## Datenvalidierung

Nicht jede ungültige Eingabe muss zwangsläufig
durch eine Exception behandelt werden.

Viele Fehler können bereits vor der eigentlichen
Verarbeitung durch Bedingungen verhindert werden.

```csharp
int menge = -5;

if (menge <= 0)
{
    Console.WriteLine("Ungültige Menge.");
}
else
{
    Console.WriteLine("Menge wird verarbeitet.");
}
```

Datenvalidierung und Exception Handling
ergänzen sich gegenseitig.

## Praktisches Beispiel: Shop-Anwendung

In meiner objektorientierten Shop-Anwendung
werden Artikeldaten bereits bei der Erstellung
eines Objekts überprüft.

```csharp
public class Artikel
{
    public string Produktname { get; private set; }
    public decimal Preis { get; private set; }

    public Artikel(string produktname, decimal preis)
    {
        if (string.IsNullOrWhiteSpace(produktname))
        {
            throw new ArgumentException(
                "Produktname darf nicht leer sein.");
        }

        if (preis < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(preis));
        }

        Produktname = produktname;
        Preis = preis;
    }
}
```

Ungültige Artikel können dadurch nicht
erfolgreich erstellt werden.

Eine Exception kann beim Erstellen des
Objekts abgefangen werden.

```csharp
try
{
    Artikel artikel = new Artikel("Jasminreis", -4.99m);
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message);
}
```

Dieses Beispiel zeigt eine vereinfachte
Version meiner ursprünglichen Artikelklasse.

## Praktisches Beispiel: Wettrennen

Auch in meiner Rennsimulation werden
Konstruktorparameter überprüft.

```csharp
public Rennen(int streckenlaenge)
{
    if (streckenlaenge <= 0)
    {
        throw new ArgumentException(
            "Ungültige Streckenlänge.");
    }

    this.streckenlaenge = streckenlaenge;
}
```

Ein Rennen mit einer Streckenlänge von
0 oder weniger Metern ist nicht zulässig.

Auch der Teilnehmername wird überprüft.

```csharp
public Teilnehmer(string name)
{
    if (string.IsNullOrWhiteSpace(name))
    {
        throw new ArgumentException(
            "Name darf nicht leer sein.");
    }

    Name = name;
    Position = 0;
}
```

Dadurch besitzen erfolgreich erstellte
Teilnehmer einen gültigen Namen und eine
festgelegte Startposition.

## Praktisches Beispiel: Lagerbestandsprüfung

Bei einer gewöhnlichen Bestandsprüfung
verwende ich dagegen einen booleschen
Rückgabewert.

```csharp
public bool BestandReduzieren(int menge)
{
    if (menge <= 0 || menge > Lagerbestand)
    {
        return false;
    }

    Lagerbestand -= menge;

    return true;
}
```

Ein nicht ausreichender Lagerbestand ist
ein erwartbarer Vorgang beim Einkaufen.

Deshalb kann dieser Fall mit false
signalisiert werden, ohne eine Exception
auszulösen.

## Exception oder Rückgabewert?

| Situation | Mögliche Behandlung |
|---|---|
| Ungültige Benutzereingabe | TryParse |
| Artikel ausverkauft | false |
| Artikel nicht gefunden | null |
| Ungültiger Konstruktorparameter | Exception |
| Datei nicht gefunden | Exception oder vorherige Prüfung |
| Fehlerhafte Berechnungslogik | Debugging und Unit-Tests |

Die passende Fehlerbehandlung hängt von
der jeweiligen Aufgabenstellung ab.

## Häufige Fehler

- Exceptions vollständig ignorieren.
- Leere catch-Blöcke verwenden.
- Ausschließlich allgemeine Exceptions abfangen.
- Spezifische catch-Blöcke falsch anordnen.
- Exceptions für gewöhnliche Programmabläufe verwenden.
- Ungültige Daten ungeprüft weiterverarbeiten.
- Fehlermeldungen ohne verständliche Informationen ausgeben.
- Logikfehler mit Laufzeitfehlern verwechseln.

## Merksätze

- try enthält potenziell fehlerhaften Code.
- catch behandelt passende Exceptions.
- finally dient insbesondere Aufräumarbeiten.
- throw löst eine Exception aus oder gibt sie weiter.
- nameof ermittelt den Namen eines Bezeichners.
- Datenvalidierung verhindert ungültige Zustände.
- Erwartbare Fehlerfälle können häufig durch
  Bedingungen und Rückgabewerte behandelt werden.
- Unit-Tests helfen beim Erkennen von Logikfehlern.
- Gute Fehlerbehandlung verbessert die Stabilität
  und Wartbarkeit eines Programms.

---

[Zurück zur Übersicht](../README.md)
