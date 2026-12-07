
# Dateioperationen in C#

Mit Dateioperationen können Informationen dauerhaft
gespeichert und zu einem späteren Zeitpunkt erneut
eingelesen werden.

Variablen, Arrays und Collections speichern ihre
Daten während der Programmausführung im Arbeitsspeicher.

Wird das Programm beendet, gehen diese Daten verloren,
sofern sie nicht dauerhaft gespeichert wurden.

## System.IO

Der Namespace System.IO stellt Klassen und Methoden
für die Verarbeitung von Dateien und Verzeichnissen bereit.

```csharp
using System.IO;
```

In modernen .NET-Konsolenprojekten kann dieser
Namespace bereits durch ImplicitUsings eingebunden sein.

## Die File-Klasse

Die statische Klasse File stellt verschiedene
Methoden zur Dateiverarbeitung bereit.

| Methode | Beschreibung |
|---|---|
| File.Exists() | Existenz einer Datei überprüfen |
| File.WriteAllText() | Text in eine Datei schreiben |
| File.ReadAllText() | Gesamten Dateiinhalt einlesen |
| File.AppendAllText() | Text an eine Datei anhängen |
| File.WriteAllLines() | Mehrere Zeilen speichern |
| File.ReadAllLines() | Datei zeilenweise einlesen |
| File.AppendAllLines() | Mehrere Zeilen anhängen |
| File.Delete() | Datei löschen |
| File.Copy() | Datei kopieren |
| File.Move() | Datei verschieben oder umbenennen |

## Datei erstellen und beschreiben

Mit File.WriteAllText() kann eine Textdatei
erstellt und beschrieben werden.

```csharp
string dateipfad = "daten.txt";

File.WriteAllText(dateipfad, "Hallo Welt!");
```

Existiert die Datei noch nicht, wird sie erstellt.

Existiert sie bereits, wird der bisherige
Dateiinhalt überschrieben.

## Datei einlesen

Mit File.ReadAllText() kann der vollständige
Inhalt einer Textdatei eingelesen werden.

```csharp
string dateipfad = "daten.txt";

string inhalt = File.ReadAllText(dateipfad);

Console.WriteLine(inhalt);
```

Ausgabe:

```text
Hallo Welt!
```

Existiert die Datei nicht, kann eine
FileNotFoundException ausgelöst werden.

## Existenz einer Datei überprüfen

Vor dem Einlesen kann überprüft werden,
ob die Datei überhaupt vorhanden ist.

```csharp
string dateipfad = "daten.txt";

if (File.Exists(dateipfad))
{
    string inhalt = File.ReadAllText(dateipfad);

    Console.WriteLine(inhalt);
}
else
{
    Console.WriteLine("Datei nicht gefunden.");
}
```

File.Exists() gibt einen booleschen Wert zurück.

- true: Die Datei existiert.
- false: Die Datei existiert nicht oder ihre
  Existenz konnte nicht festgestellt werden.

## Inhalte an eine Datei anhängen

Mit File.AppendAllText() können zusätzliche
Informationen gespeichert werden, ohne den
bisherigen Dateiinhalt zu überschreiben.

```csharp
string dateipfad = "daten.txt";

File.AppendAllText(
    dateipfad,
    Environment.NewLine + "Neue Information");
```

Environment.NewLine erzeugt einen zum
Betriebssystem passenden Zeilenumbruch.

### WriteAllText und AppendAllText

| Methode | Vorhandener Dateiinhalt |
|---|---|
| WriteAllText() | Wird überschrieben |
| AppendAllText() | Bleibt erhalten |

AppendAllText eignet sich beispielsweise
für Protokolle oder Verlaufsdaten.

## Mehrere Zeilen speichern

Mit File.WriteAllLines() können Arrays
und andere passende Collections gespeichert werden.

```csharp
string[] produkte =
{
    "Jasminreis",
    "Instantnudeln",
    "Sojasauce"
};

File.WriteAllLines("produkte.txt", produkte);
```

Dateiinhalt:

```text
Jasminreis
Instantnudeln
Sojasauce
```

Jedes Element wird in einer eigenen Zeile gespeichert.

## Datei zeilenweise einlesen

```csharp
string[] produkte =
    File.ReadAllLines("produkte.txt");

foreach (string produkt in produkte)
{
    Console.WriteLine(produkt);
}
```

File.ReadAllLines() liefert ein Array
vom Datentyp string zurück.

Jede Zeile der Datei entspricht einem
Element des Arrays.

## Daten aus einer List speichern

Auch eine dynamische Liste kann gespeichert werden.

```csharp
List<string> teilnehmer = new List<string>
{
    "Mario",
    "Luigi",
    "Yoshi",
    "Bowser"
};

File.WriteAllLines("teilnehmer.txt", teilnehmer);
```

Die Daten bleiben dadurch auch nach
dem Beenden des Programms erhalten.

## Daten aus einer Datei in eine List laden

```csharp
List<string> teilnehmer = new List<string>();

if (File.Exists("teilnehmer.txt"))
{
    teilnehmer = new List<string>(
        File.ReadAllLines("teilnehmer.txt"));
}
```

Im Gegensatz zu einem Array kann diese
Liste anschließend dynamisch erweitert werden.

## Relative und absolute Dateipfade

Ein relativer Dateipfad bezieht sich auf
das aktuelle Arbeitsverzeichnis des Programms.

```csharp
string dateipfad = "daten.txt";
```

Ein absoluter Dateipfad enthält den
vollständigen Speicherort einer Datei.

```csharp
string dateipfad = @"C:\Projekte\daten.txt";
```

Das @ vor der Zeichenkette ermöglicht
unter anderem die direkte Verwendung
von Backslashes in Windows-Dateipfaden.

Für portable GitHub-Projekte sind relative
Dateipfade häufig besser geeignet.

Dadurch ist das Programm nicht von einem
bestimmten Benutzerkonto oder Computer abhängig.

## Aktuelles Arbeitsverzeichnis

Das aktuelle Arbeitsverzeichnis kann
folgendermaßen angezeigt werden:

```csharp
Console.WriteLine(
    Directory.GetCurrentDirectory());
```

Dies ist besonders hilfreich, wenn eine
erstellte Datei nicht gefunden werden kann.

Das Arbeitsverzeichnis muss nicht zwingend
dem Speicherort des Quellcodes entsprechen.

## Dateipfade mit Path.Combine

Mit Path.Combine() können einzelne
Pfadbestandteile verbunden werden.

```csharp
string ordner = "data";

string dateipfad =
    Path.Combine(ordner, "lager.txt");

Console.WriteLine(dateipfad);
```

Dadurch müssen betriebssystemspezifische
Pfadtrennzeichen nicht manuell angegeben werden.

## Verzeichnisse erstellen

Die Klasse Directory ermöglicht die
Verwaltung von Verzeichnissen.

```csharp
string ordner = "data";

Directory.CreateDirectory(ordner);
```

Existiert das Verzeichnis bereits,
kann es weiterhin verwendet werden.

Anschließend kann eine Datei darin
gespeichert werden.

```csharp
string dateipfad =
    Path.Combine(ordner, "produkte.txt");

File.WriteAllText(dateipfad, "Jasminreis");
```

## Datei löschen

```csharp
string dateipfad = "daten.txt";

if (File.Exists(dateipfad))
{
    File.Delete(dateipfad);

    Console.WriteLine("Datei gelöscht.");
}
```

Dateien sollten nur gelöscht werden,
wenn dies tatsächlich beabsichtigt ist.

## Datei kopieren

```csharp
File.Copy(
    "daten.txt",
    "backup.txt",
    true);
```

Der dritte Parameter bestimmt, ob eine
bereits vorhandene Zieldatei überschrieben
werden darf.

In diesem Beispiel wird eine einfache
Sicherungskopie erstellt.

## Datei verschieben oder umbenennen

```csharp
File.Move(
    "daten.txt",
    "archiv.txt");
```

Dadurch wird die Datei umbenannt.

Mit einem anderen Zielverzeichnis
kann die Datei auch verschoben werden.

## Fehlerbehandlung bei Dateioperationen

Dateioperationen können aus unterschiedlichen
Gründen fehlschlagen.

| Exception | Mögliche Ursache |
|---|---|
| FileNotFoundException | Datei nicht vorhanden |
| DirectoryNotFoundException | Verzeichnis nicht vorhanden |
| UnauthorizedAccessException | Fehlende Zugriffsrechte |
| IOException | Allgemeiner Ein- oder Ausgabefehler |
| ArgumentException | Ungültiger Parameter |

Dateioperationen können deshalb mit
try-catch abgesichert werden.

```csharp
try
{
    string inhalt =
        File.ReadAllText("daten.txt");

    Console.WriteLine(inhalt);
}
catch (FileNotFoundException)
{
    Console.WriteLine("Datei nicht gefunden.");
}
catch (UnauthorizedAccessException)
{
    Console.WriteLine("Zugriff verweigert.");
}
catch (IOException ex)
{
    Console.WriteLine($"Dateifehler: {ex.Message}");
}
```

Auch nach einer erfolgreichen Prüfung mit
File.Exists() können beim Einlesen noch
Fehler auftreten.

Beispielsweise könnte die Datei zwischen
der Prüfung und dem Zugriff gelöscht werden.

## StreamWriter

Mit StreamWriter können Inhalte schrittweise
in eine Datei geschrieben werden.

```csharp
using (StreamWriter writer =
    new StreamWriter("protokoll.txt", true))
{
    writer.WriteLine("Programm gestartet.");
    writer.WriteLine("Daten verarbeitet.");
    writer.WriteLine("Programm beendet.");
}
```

Der zweite Konstruktorparameter true
bewirkt, dass neue Inhalte angehängt werden.

## StreamReader

Mit StreamReader kann eine Datei
schrittweise eingelesen werden.

```csharp
using (StreamReader reader =
    new StreamReader("protokoll.txt"))
{
    string? zeile;

    while ((zeile = reader.ReadLine()) != null)
    {
        Console.WriteLine(zeile);
    }
}
```

Diese Vorgehensweise eignet sich
insbesondere für größere Dateien,
die nicht vollständig auf einmal
eingelesen werden sollen.

## Ressourcenverwaltung mit using

Dateien und Streams verwenden Ressourcen
des Betriebssystems.

Diese Ressourcen müssen nach ihrer
Verwendung wieder freigegeben werden.

Der using-Block sorgt dafür, dass
die verwendete Ressource beim Verlassen
des Blocks ordnungsgemäß freigegeben wird.

Eine kürzere Schreibweise ist ebenfalls möglich:

```csharp
using StreamWriter writer =
    new StreamWriter("daten.txt");

writer.WriteLine("Beispiel");
```

Die Ressource wird am Ende ihres
Gültigkeitsbereichs freigegeben.

## File.ReadAllLines und File.ReadLines

File.ReadAllLines() liest alle Zeilen
einer Datei direkt in ein Array ein.

```csharp
string[] zeilen =
    File.ReadAllLines("daten.txt");
```

File.ReadLines() ermöglicht dagegen
eine schrittweise Verarbeitung.

```csharp
foreach (string zeile in File.ReadLines("daten.txt"))
{
    Console.WriteLine(zeile);
}
```

Bei großen Dateien kann File.ReadLines()
den benötigten Arbeitsspeicher reduzieren.

## Dateioperationen in eigene Klassen auslagern

Dateiverarbeitung kann in einer eigenen
Hilfsklasse zusammengefasst werden.

Dadurch bleibt das Hauptprogramm übersichtlich.

### DateiHelfer.cs

```csharp
public static class DateiHelfer
{
    public static void Speichern(
        string dateipfad, string inhalt)
    {
        File.WriteAllText(dateipfad, inhalt);
    }

    public static string Laden(string dateipfad)
    {
        if (!File.Exists(dateipfad))
        {
            return "";
        }

        return File.ReadAllText(dateipfad);
    }

    public static void Anhaengen(
        string dateipfad, string inhalt)
    {
        File.AppendAllText(
            dateipfad,
            inhalt + Environment.NewLine);
    }
}
```

### Program.cs

```csharp
DateiHelfer.Speichern(
    "daten.txt", "Jasminreis");

DateiHelfer.Anhaengen(
    "daten.txt",
    Environment.NewLine + "Instantnudeln");

string inhalt =
    DateiHelfer.Laden("daten.txt");

Console.WriteLine(inhalt);
```

Die Hilfsklasse übernimmt die Dateioperationen,
während das Hauptprogramm die Methoden aufruft.

Weitere Exceptions können beim Aufrufer
mit try-catch behandelt werden.

## Praktisches Beispiel: Lagerverwaltung

Bei einer Lagerverwaltung sollen Produktdaten
auch nach dem Programmende erhalten bleiben.

Eine vereinfachte Speicherung könnte
folgendermaßen aufgebaut sein:

```csharp
Dictionary<string, int> lager =
    new Dictionary<string, int>
    {
        { "Jasminreis", 10 },
        { "Instantnudeln", 20 },
        { "Sojasauce", 5 }
    };

List<string> zeilen = new List<string>();

foreach (var artikel in lager)
{
    zeilen.Add($"{artikel.Key};{artikel.Value}");
}

File.WriteAllLines("lager.txt", zeilen);
```

Dateiinhalt:

```text
Jasminreis;10
Instantnudeln;20
Sojasauce;5
```

Produktname und Lagerbestand werden
durch ein Semikolon voneinander getrennt.

## Gespeicherte Lagerdaten einlesen

```csharp
Dictionary<string, int> lager =
    new Dictionary<string, int>();

if (File.Exists("lager.txt"))
{
    foreach (string zeile in
        File.ReadLines("lager.txt"))
    {
        string[] daten = zeile.Split(';');

        if (daten.Length == 2 &&
            !string.IsNullOrWhiteSpace(daten[0]) &&
            int.TryParse(daten[1], out int bestand) &&
            bestand >= 0)
        {
            lager[daten[0]] = bestand;
        }
    }
}
```

Mit Split() wird jede Zeile anhand
des Semikolons aufgeteilt.

TryParse überprüft, ob der gespeicherte
Lagerbestand eine gültige Ganzzahl ist.

Zusätzlich wird verhindert, dass negative
Bestände übernommen werden.

Ungültige Zeilen werden in diesem
vereinfachten Beispiel übersprungen.

Diese Vorgehensweise bildet eine Grundlage
für die spätere Verarbeitung strukturierter
Dateiformate wie CSV und JSON.

## Praktisches Beispiel: Automatische Speicherung

Nach einer Änderung des Lagerbestands
können die Daten unmittelbar gespeichert werden.

```csharp
lager["Jasminreis"] += 5;

List<string> zeilen = new List<string>();

foreach (var artikel in lager)
{
    zeilen.Add($"{artikel.Key};{artikel.Value}");
}

File.WriteAllLines("lager.txt", zeilen);
```

Dieses Prinzip wird als automatische
Speicherung beziehungsweise Autosave bezeichnet.

Für eine produktive Anwendung müssten
zusätzlich mögliche Schreibfehler und
unterbrochene Speichervorgänge berücksichtigt werden.

## Testfälle für Dateioperationen

| Testfall | Erwartetes Verhalten |
|---|---|
| Datei existiert nicht | Kontrollierte Behandlung |
| Datei erstmalig speichern | Datei wird erstellt |
| WriteAllText erneut ausführen | Inhalt wird überschrieben |
| AppendAllText ausführen | Inhalt wird ergänzt |
| Leere Datei einlesen | Leerer Inhalt |
| Ungültige Lagerdaten | Fehlerhafte Zeile überspringen |
| Negativer Lagerbestand | Wert nicht übernehmen |
| Fehlende Schreibrechte | Exception behandeln |

## Häufige Fehler

- Falsche Dateipfade verwenden.
- Das Arbeitsverzeichnis nicht berücksichtigen.
- Vorhandene Inhalte versehentlich überschreiben.
- Dateioperationen nicht gegen Fehler absichern.
- Eingelesene Daten ungeprüft verarbeiten.
- Streams nicht ordnungsgemäß freigeben.
- Persönliche oder vertrauliche Daten in ein
  öffentliches GitHub-Repository hochladen.
- Absolute, computerspezifische Pfade verwenden.

## Merksätze

- System.IO ermöglicht die Verarbeitung von Dateien.
- File.WriteAllText überschreibt vorhandene Inhalte.
- File.AppendAllText ergänzt vorhandene Inhalte.
- File.ReadAllText liest den vollständigen Inhalt.
- File.ReadAllLines liefert ein Array von Zeilen.
- File.Exists überprüft die Existenz einer Datei.
- Path.Combine verbindet Pfadbestandteile.
- Directory verwaltet Verzeichnisse.
- using sorgt für die Freigabe von Ressourcen.
- Eingelesene Daten sollten validiert werden.
- Dateioperationen ermöglichen dauerhafte Speicherung.

---

[Zurück zur Übersicht](../README.md)
