
# JSON und CSV in C#

JSON und CSV sind Dateiformate, mit denen
strukturierte Daten gespeichert und zwischen
verschiedenen Anwendungen ausgetauscht werden können.

Im Gegensatz zu einfachen Textdateien besitzen
sie eine festgelegte Datenstruktur.

## JSON

JSON steht für JavaScript Object Notation.

Es handelt sich um ein textbasiertes Format,
das unabhängig von einer bestimmten
Programmiersprache verwendet werden kann.

JSON eignet sich besonders zur Speicherung
von Objekten, Listen und verschachtelten Daten.

## Aufbau einer JSON-Datei

```json
{
    "Artikelnummer": "A001",
    "Name": "Jasminreis",
    "Preis": 4.99,
    "Bestand": 10
}
```

Ein JSON-Objekt besteht aus Schlüssel-Wert-Paaren.

| Bestandteil | Bedeutung |
|---|---|
| Geschweifte Klammern | JSON-Objekt |
| Eckige Klammern | JSON-Array |
| Doppelpunkt | Trennt Schlüssel und Wert |
| Komma | Trennt einzelne Einträge |
| Anführungszeichen | Kennzeichnen Zeichenketten |

## JSON-Datentypen

JSON unterstützt folgende Werttypen:

- Zeichenketten
- Zahlen
- Wahrheitswerte
- Objekte
- Arrays
- null

Beispiel:

```json
{
    "Name": "Jasminreis",
    "Preis": 4.99,
    "Bestand": 10,
    "Verfuegbar": true,
    "Beschreibung": null
}
```

## JSON-Arrays

Mehrere Objekte können innerhalb eines
JSON-Arrays gespeichert werden.

```json
[
    {
        "Artikelnummer": "A001",
        "Name": "Jasminreis",
        "Preis": 4.99,
        "Bestand": 10
    },
    {
        "Artikelnummer": "A002",
        "Name": "Instantnudeln",
        "Preis": 1.49,
        "Bestand": 20
    }
]
```

## System.Text.Json

.NET stellt mit System.Text.Json einen
Namespace zur Verarbeitung von JSON bereit.

```csharp
using System.Text.Json;
```

Die Klasse JsonSerializer ermöglicht die
Umwandlung zwischen C#-Objekten und JSON.

## Serialisierung

Unter Serialisierung versteht man die
Umwandlung eines Objekts in ein Format,
das gespeichert oder übertragen werden kann.

Beispielsweise wird ein C#-Objekt in
eine JSON-Zeichenkette umgewandelt.

### Artikel.cs

```csharp
public class Artikel
{
    public string Artikelnummer { get; set; } = "";
    public string Name { get; set; } = "";
    public decimal Preis { get; set; }
    public int Bestand { get; set; }
}
```

### Program.cs

```csharp
using System.Text.Json;

Artikel artikel = new Artikel
{
    Artikelnummer = "A001",
    Name = "Jasminreis",
    Preis = 4.99m,
    Bestand = 10
};

string json = JsonSerializer.Serialize(artikel);

Console.WriteLine(json);
```

Ausgabe:

```json
{"Artikelnummer":"A001","Name":"Jasminreis","Preis":4.99,"Bestand":10}
```

## Formatierte JSON-Ausgabe

Mit JsonSerializerOptions kann die
JSON-Ausgabe besser lesbar gestaltet werden.

```csharp
JsonSerializerOptions optionen =
    new JsonSerializerOptions
    {
        WriteIndented = true
    };

string json =
    JsonSerializer.Serialize(artikel, optionen);

Console.WriteLine(json);
```

WriteIndented fügt Einrückungen und
Zeilenumbrüche hinzu.

## JSON-Datei speichern

```csharp
string json =
    JsonSerializer.Serialize(artikel, optionen);

File.WriteAllText("artikel.json", json);
```

Das Objekt wird zunächst serialisiert.

Anschließend wird die JSON-Zeichenkette
in einer Datei gespeichert.

## Deserialisierung

Die Deserialisierung ist der umgekehrte
Vorgang zur Serialisierung.

Dabei werden gespeicherte JSON-Daten
wieder in C#-Objekte umgewandelt.

```csharp
string json =
    File.ReadAllText("artikel.json");

Artikel? artikel =
    JsonSerializer.Deserialize<Artikel>(json);

if (artikel != null)
{
    Console.WriteLine(artikel.Name);
    Console.WriteLine(artikel.Bestand);
}
```

Der gewünschte Datentyp wird innerhalb
der spitzen Klammern angegeben.

Das Ergebnis kann null sein, beispielsweise
wenn die JSON-Datei den Wert null enthält.

## Serialisierung und Deserialisierung

| Vorgang | Umwandlung |
|---|---|
| Serialisierung | C#-Objekt zu JSON |
| Deserialisierung | JSON zu C#-Objekt |

## Listen als JSON speichern

Nicht nur einzelne Objekte, sondern auch
vollständige Collections können serialisiert werden.

```csharp
List<Artikel> artikelListe =
    new List<Artikel>
    {
        new Artikel
        {
            Artikelnummer = "A001",
            Name = "Jasminreis",
            Preis = 4.99m,
            Bestand = 10
        },
        new Artikel
        {
            Artikelnummer = "A002",
            Name = "Instantnudeln",
            Preis = 1.49m,
            Bestand = 20
        }
    };

string json = JsonSerializer.Serialize(
    artikelListe,
    new JsonSerializerOptions
    {
        WriteIndented = true
    });

File.WriteAllText("lager.json", json);
```

## Listen aus JSON laden

```csharp
string json = File.ReadAllText("lager.json");

List<Artikel> artikelListe =
    JsonSerializer.Deserialize<List<Artikel>>(json)
    ?? new List<Artikel>();

foreach (Artikel artikel in artikelListe)
{
    Console.WriteLine(
        $"{artikel.Name}: {artikel.Bestand}");
}
```

Der Null-Koaleszenzoperator sorgt dafür,
dass bei einem null-Ergebnis stattdessen
eine leere Liste verwendet wird.

## Dictionary und Tuple als JSON speichern

In meiner ersten Lagerverwaltung wurden
ein Dictionary und benannte Tuples verwendet.

```csharp
Dictionary<string,
    (string Name, int Bestand,
     decimal Preis, int Mindestbestand)> lager =
        new Dictionary<string,
            (string Name, int Bestand,
             decimal Preis, int Mindestbestand)>();

lager.Add("A001", ("Jasminreis", 10, 4.99m, 3));
lager.Add("A002", ("Instantnudeln", 20, 1.49m, 5));
```

Bei ValueTuples werden die einzelnen Werte
als öffentliche Felder gespeichert.

System.Text.Json berücksichtigt standardmäßig
öffentliche Eigenschaften, aber nicht
automatisch alle öffentlichen Felder.

Deshalb wird IncludeFields aktiviert.

```csharp
JsonSerializerOptions optionen =
    new JsonSerializerOptions
    {
        WriteIndented = true,
        IncludeFields = true
    };

string json =
    JsonSerializer.Serialize(lager, optionen);

File.WriteAllText("lager.json", json);
```

Die gespeicherte JSON-Struktur sieht
beispielsweise folgendermaßen aus:

```json
{
    "A001": {
        "Item1": "Jasminreis",
        "Item2": 10,
        "Item3": 4.99,
        "Item4": 3
    }
}
```

Die benannten Tuple-Elemente werden dabei
nicht automatisch unter ihren individuellen
Namen gespeichert.

Statt Name, Bestand, Preis und Mindestbestand
werden die tatsächlichen Feldnamen Item1,
Item2, Item3 und Item4 verwendet.

## Dictionary aus JSON laden

```csharp
string json = File.ReadAllText("lager.json");

var lager =
    JsonSerializer.Deserialize<
        Dictionary<string,
            (string Name, int Bestand,
             decimal Preis, int Mindestbestand)>>(
                 json, optionen)
    ?? new Dictionary<string,
        (string Name, int Bestand,
         decimal Preis, int Mindestbestand)>();
```

Beim Einlesen müssen die passenden
Serialisierungsoptionen verwendet werden.

Für größere Anwendungen sind eigene
Datenklassen häufig übersichtlicher,
da ihre Eigenschaften verständliche
JSON-Schlüssel besitzen.

## Fehlerbehandlung bei JSON

JSON-Dateien können fehlen, beschädigt
sein oder ungültige Daten enthalten.

```csharp
using System.Text.Json;

try
{
    string json = File.ReadAllText("lager.json");

    List<Artikel> artikelListe =
        JsonSerializer.Deserialize<List<Artikel>>(json)
        ?? new List<Artikel>();

    Console.WriteLine("Daten erfolgreich geladen.");
}
catch (FileNotFoundException)
{
    Console.WriteLine("Datei nicht gefunden.");
}
catch (JsonException)
{
    Console.WriteLine("Ungültige JSON-Daten.");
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

Auch erfolgreich deserialisierte Daten
müssen bei Bedarf fachlich validiert werden.

Ein negativer Lagerbestand kann beispielsweise
syntaktisch gültiges JSON sein, obwohl er
für die Lagerverwaltung unzulässig ist.

## CSV

CSV steht für Comma-Separated Values.

CSV ist ein textbasiertes Dateiformat
zur Speicherung tabellarischer Daten.

Die einzelnen Werte werden durch
Trennzeichen voneinander getrennt.

Häufig werden Kommas verwendet.

Im deutschsprachigen Raum sind auch
Semikolons als Trennzeichen verbreitet.

## Aufbau einer CSV-Datei

```csv
Artikelnummer;Name;Preis;Bestand;Mindestbestand
A001;Jasminreis;4.99;10;3
A002;Instantnudeln;1.49;20;5
A003;Sojasauce;3.49;5;2
```

Die erste Zeile enthält die Spaltennamen.

Jede weitere Zeile stellt einen
Datensatz dar.

## CSV-Datei erstellen

```csharp
string[] zeilen =
{
    "Artikelnummer;Name;Preis;Bestand",
    "A001;Jasminreis;4.99;10",
    "A002;Instantnudeln;1.49;20"
};

File.WriteAllLines("lager.csv", zeilen);
```

Dadurch wird eine CSV-Datei mit
mehreren Artikeln erstellt.

## CSV-Datei einlesen

```csharp
string[] zeilen =
    File.ReadAllLines("lager.csv");

foreach (string zeile in zeilen)
{
    string[] spalten = zeile.Split(';');

    foreach (string wert in spalten)
    {
        Console.WriteLine(wert);
    }
}
```

Mit Split werden die einzelnen Werte
anhand des Trennzeichens aufgeteilt.

Diese einfache Variante eignet sich nur
für kontrollierte Daten ohne Trennzeichen
oder Zeilenumbrüche innerhalb eines Feldes.

## Kopfzeile überspringen

Die erste Zeile enthält normalerweise
die Spaltenüberschriften.

Sie soll nicht als Artikel verarbeitet werden.

```csharp
string[] zeilen =
    File.ReadAllLines("lager.csv");

for (int i = 1; i < zeilen.Length; i++)
{
    Console.WriteLine(zeilen[i]);
}
```

Da die Indizierung bei 0 beginnt,
starten wir die Schleife bei Index 1.

## CSV-Daten validieren

```csharp
using System.Globalization;

string[] zeilen =
    File.ReadAllLines("lager.csv");

for (int i = 1; i < zeilen.Length; i++)
{
    string[] daten = zeilen[i].Split(';');

    if (daten.Length != 4)
    {
        Console.WriteLine("Ungültiger Datensatz.");
        continue;
    }

    string artikelnummer = daten[0];
    string name = daten[1];

    if (string.IsNullOrWhiteSpace(artikelnummer)
        || string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("Artikeldaten fehlen.");
        continue;
    }

    if (!decimal.TryParse(
        daten[2],
        NumberStyles.AllowDecimalPoint |
        NumberStyles.AllowLeadingSign,
        CultureInfo.InvariantCulture,
        out decimal preis)
        || preis < 0)
    {
        Console.WriteLine("Ungültiger Preis.");
        continue;
    }

    if (!int.TryParse(daten[3], out int bestand)
        || bestand < 0)
    {
        Console.WriteLine("Ungültiger Bestand.");
        continue;
    }

    Console.WriteLine(
        $"{artikelnummer}: {name}, {preis:F2}, {bestand}");
}
```

Dabei werden folgende Anforderungen überprüft:

- Richtige Anzahl an Spalten.
- Artikelnummer darf nicht leer sein.
- Produktname darf nicht leer sein.
- Preis muss eine gültige Dezimalzahl sein.
- Preis darf nicht negativ sein.
- Bestand muss eine gültige Ganzzahl sein.
- Bestand darf nicht negativ sein.

Ungültige Datensätze werden mit continue
übersprungen.

## CultureInfo bei CSV-Dateien

Unterschiedliche Spracheinstellungen können
zu Problemen bei Dezimalzahlen führen.

Beispiele:

- Deutsch: 4,99
- Englisch: 4.99

Für ein einheitliches Dateiformat kann
CultureInfo.InvariantCulture verwendet werden.

```csharp
using System.Globalization;

decimal preis = 4.99m;

string formatierterPreis =
    preis.ToString(CultureInfo.InvariantCulture);

Console.WriteLine(formatierterPreis);
```

Ausgabe:

```text
4.99
```

Dadurch wird der Preis unabhängig von
den aktuellen Spracheinstellungen mit
einem Punkt als Dezimaltrennzeichen gespeichert.

## CSV-Export einer Lagerverwaltung

```csharp
using System.Globalization;

List<string> zeilen = new List<string>
{
    "Artikelnummer;Name;Preis;Bestand"
};

foreach (Artikel artikel in artikelListe)
{
    string preis = artikel.Preis.ToString(
        CultureInfo.InvariantCulture);

    zeilen.Add(
        $"{artikel.Artikelnummer};" +
        $"{artikel.Name};" +
        $"{preis};" +
        $"{artikel.Bestand}");
}

File.WriteAllLines("lager.csv", zeilen);
```

Dieses Beispiel setzt voraus, dass die
Artikelnummern und Produktnamen keine
Semikolons, Anführungszeichen oder
Zeilenumbrüche enthalten.

Für einen vollständigen CSV-Export müssen
solche Sonderfälle korrekt behandelt werden.

## Besonderheiten des CSV-Formats

Produktnamen können selbst Trennzeichen
oder Anführungszeichen enthalten.

Beispiel:

```csv
A001;"Reis; Premium";4.99;10
A002;"Schüssel ""Asia""";5.99;5
```

Ein einfaches Split kann solche Felder
nicht zuverlässig verarbeiten.

Für umfangreichere CSV-Anwendungen kann
deshalb eine spezialisierte Bibliothek
wie CsvHelper verwendet werden.

## JSON und CSV im Vergleich

| Eigenschaft | JSON | CSV |
|---|---|---|
| Textbasiert | Ja | Ja |
| Struktur | Objekte und Arrays | Tabellen |
| Verschachtelte Daten | Gut geeignet | Nur eingeschränkt |
| Datentypen | Im Format unterscheidbar | Zunächst Textwerte |
| Tabellenkalkulation | Eingeschränkt | Gut geeignet |
| Speicherung komplexer Objekte | Gut geeignet | Aufwendiger |
| Datenaustausch | Ja | Ja |

## Praktisches Beispiel: Lagerverwaltung

In meiner Lagerverwaltung übernehmen
JSON und CSV unterschiedliche Aufgaben.

JSON eignet sich zur dauerhaften Speicherung
der internen Datenstruktur.

CSV eignet sich beispielsweise für den Export
der Produktdaten zur weiteren Verarbeitung
in einer Tabellenkalkulation.

Geplanter Ablauf der Anwendung:

1. Programm starten.
2. Gespeicherte JSON-Daten laden.
3. Artikel hinzufügen oder bearbeiten.
4. Lagerbestände aktualisieren.
5. Änderungen als JSON speichern.
6. Bei Bedarf einen CSV-Export erstellen.

## Automatische Speicherung

Nach einer erfolgreichen Änderung können
die Lagerdaten unmittelbar gespeichert werden.

```csharp
static void LagerSpeichern(
    List<Artikel> artikelListe)
{
    JsonSerializerOptions optionen =
        new JsonSerializerOptions
        {
            WriteIndented = true
        };

    string json =
        JsonSerializer.Serialize(artikelListe, optionen);

    File.WriteAllText("lager.json", json);
}
```

Nach dem Hinzufügen eines Artikels:

```csharp
artikelListe.Add(new Artikel
{
    Artikelnummer = "A004",
    Name = "Sojasauce",
    Preis = 3.49m,
    Bestand = 5
});

LagerSpeichern(artikelListe);
```

Durch diese automatische Speicherung
bleiben die Daten auch nach dem
Programmende erhalten.

Für eine produktive Anwendung müssten
zusätzlich Sicherungskopien und eine
robustere Behandlung von Schreibfehlern
berücksichtigt werden.

## Pseudocode: Lagerdaten speichern

```text
BEGINN

    WANDLE Lagerdaten IN JSON UM

    SPEICHERE JSON IN Datei

ENDE
```

## Pseudocode: Lagerdaten laden

```text
BEGINN

    WENN Datei vorhanden IST

        LESE Datei EIN

        WANDLE JSON IN Lagerdaten UM

        ÜBERPRÜFE geladene Daten

    SONST

        ERSTELLE leeres Lager

    ENDE WENN

ENDE
```

## Testfälle

| Testfall | Erwartetes Verhalten |
|---|---|
| Gültige JSON-Datei | Daten werden geladen |
| JSON-Datei fehlt | Kontrollierte Fehlerbehandlung |
| Beschädigte JSON-Datei | JsonException behandeln |
| Leere Artikelliste speichern | Leeres JSON-Array |
| Gültige CSV-Datei | Artikel werden eingelesen |
| Falsche Spaltenanzahl | Datensatz ablehnen |
| Negativer Bestand | Datensatz ablehnen |
| Ungültiger Preis | Datensatz ablehnen |
| Sonderzeichen im Produktnamen | CSV-Feld korrekt behandeln |
| Änderungen speichern | Daten bleiben nach Neustart erhalten |

## Häufige Fehler

- Serialisierung und Deserialisierung verwechseln.
- Ungültige JSON-Daten ungeprüft verarbeiten.
- IncludeFields bei ValueTuples vergessen.
- Unterschiedliche Dezimaltrennzeichen ignorieren.
- CSV-Kopfzeilen als Datensätze verarbeiten.
- Falsche Anzahl an CSV-Spalten übernehmen.
- Sonderzeichen innerhalb von CSV-Feldern ignorieren.
- Vorhandene Dateien versehentlich überschreiben.
- Persönliche oder vertrauliche Daten veröffentlichen.

## Merksätze

- JSON speichert strukturierte Daten.
- CSV eignet sich besonders für tabellarische Daten.
- Serialisierung wandelt Objekte in ein Speicherformat um.
- Deserialisierung stellt Objekte aus gespeicherten Daten her.
- System.Text.Json ermöglicht die JSON-Verarbeitung.
- WriteIndented verbessert die Lesbarkeit.
- IncludeFields berücksichtigt öffentliche Felder.
- CultureInfo ermöglicht ein einheitliches Zahlenformat.
- Eingelesene Daten müssen validiert werden.
- JSON und CSV ermöglichen dauerhafte Datenspeicherung.

---

[Zurück zur Übersicht](../README.md)
