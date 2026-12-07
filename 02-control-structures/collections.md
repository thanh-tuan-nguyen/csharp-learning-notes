
# Arrays und Collections in C#

Arrays und Collections ermöglichen es, mehrere
Werte innerhalb einer Datenstruktur zu speichern
und zu verwalten.

Je nach Anforderung eignen sich unterschiedliche
Datenstrukturen.

## Array

Ein Array speichert mehrere Elemente desselben
Datentyps.

Die Größe eines Arrays wird bei seiner Erstellung
festgelegt und kann anschließend nicht direkt
verändert werden.

```csharp
int[] zahlen = { 10, 20, 30, 40, 50 };

Console.WriteLine(zahlen[0]);
Console.WriteLine(zahlen[2]);
```

Ausgabe:

```text
10
30
```

Die Indizierung beginnt bei 0.

### Eigenschaften und Methoden

```csharp
Console.WriteLine(zahlen.Length);

zahlen[0] = 100;

Array.Sort(zahlen);
Array.Reverse(zahlen);
```

| Bestandteil | Bedeutung |
|---|---|
| Length | Anzahl der Elemente |
| Array.Sort() | Array sortieren |
| Array.Reverse() | Reihenfolge umkehren |
| zahlen[index] | Auf ein Element zugreifen |

### Array durchlaufen

```csharp
foreach (int zahl in zahlen)
{
    Console.WriteLine(zahl);
}
```

## List

Eine List ist eine dynamische Datenstruktur.
Im Gegensatz zu einem Array kann ihre Anzahl
an Elementen verändert werden.

```csharp
List<string> teilnehmer = new List<string>();

teilnehmer.Add("Mario");
teilnehmer.Add("Luigi");
teilnehmer.Add("Yoshi");

Console.WriteLine(teilnehmer.Count);
```

Die Liste enthält anschließend drei Elemente.

### Wichtige Methoden

```csharp
teilnehmer.Add("Bowser");
teilnehmer.Remove("Luigi");

bool vorhanden = teilnehmer.Contains("Mario");

Console.WriteLine(teilnehmer[0]);
Console.WriteLine(teilnehmer.Count);
```

| Methode oder Eigenschaft | Bedeutung |
|---|---|
| Add() | Element hinzufügen |
| Remove() | Element anhand seines Werts entfernen |
| RemoveAt() | Element anhand seines Index entfernen |
| Contains() | Vorhandensein überprüfen |
| Clear() | Alle Elemente entfernen |
| Count | Anzahl der Elemente |
| Sort() | Liste sortieren |
| Insert() | Element an einer Position einfügen |

Listen können mehrfach denselben Wert enthalten.

### Listen mit eigenen Klassen

Listen können nicht nur grundlegende Datentypen,
sondern auch selbst erstellte Objekte speichern.

```csharp
List<Teilnehmer> teilnehmerListe =
    new List<Teilnehmer>();

teilnehmerListe.Add(new Teilnehmer("Mario"));
teilnehmerListe.Add(new Teilnehmer("Luigi"));
```

Dieses Prinzip wird in meinem Wettrennen
zur Verwaltung der Teilnehmer verwendet.

## Dictionary

Ein Dictionary speichert Informationen in Form
von Schlüssel-Wert-Paaren.

Jeder Schlüssel muss eindeutig sein.

```csharp
Dictionary<string, int> lagerbestand =
    new Dictionary<string, int>();

lagerbestand.Add("Jasminreis", 10);
lagerbestand.Add("Instantnudeln", 20);
lagerbestand.Add("Sojasauce", 5);

Console.WriteLine(lagerbestand["Jasminreis"]);
```

Ausgabe:

```text
10
```

In diesem Beispiel ist der Produktname der
Schlüssel und der Lagerbestand der Wert.

### Werte verändern

```csharp
lagerbestand["Jasminreis"] = 15;

lagerbestand["Jasminreis"] -= 3;
```

Der Lagerbestand von Jasminreis beträgt
anschließend 12.

### Schlüssel überprüfen

```csharp
if (lagerbestand.ContainsKey("Jasminreis"))
{
    Console.WriteLine("Artikel vorhanden.");
}
```

### Sicherer Zugriff mit TryGetValue

```csharp
if (lagerbestand.TryGetValue("Jasminreis", out int bestand))
{
    Console.WriteLine($"Bestand: {bestand}");
}
else
{
    Console.WriteLine("Artikel nicht gefunden.");
}
```

TryGetValue verhindert, dass beim Zugriff
auf einen nicht vorhandenen Schlüssel eine
KeyNotFoundException ausgelöst wird.

### Dictionary durchlaufen

```csharp
foreach (var artikel in lagerbestand)
{
    Console.WriteLine(
        $"{artikel.Key}: {artikel.Value}");
}
```

| Bestandteil | Bedeutung |
|---|---|
| Key | Schlüssel |
| Value | Zugehöriger Wert |
| Add() | Schlüssel-Wert-Paar hinzufügen |
| Remove() | Eintrag anhand des Schlüssels entfernen |
| ContainsKey() | Schlüssel überprüfen |
| TryGetValue() | Wert sicher abfragen |
| Count | Anzahl der Einträge |
| Clear() | Alle Einträge entfernen |

## HashSet

Ein HashSet speichert eindeutige Elemente.

Mehrfach vorhandene Werte werden nicht erneut
aufgenommen.

```csharp
HashSet<string> kategorien =
    new HashSet<string>();

kategorien.Add("Lebensmittel");
kategorien.Add("Haushaltswaren");
kategorien.Add("Lebensmittel");

Console.WriteLine(kategorien.Count);
```

Ausgabe:

```text
2
```

Obwohl drei Werte hinzugefügt wurden, enthält
das HashSet nur zwei unterschiedliche Elemente.

Ein HashSet bietet keinen Zugriff über einen
numerischen Index und garantiert keine bestimmte
Reihenfolge der Elemente.

### Mengenoperationen

```csharp
HashSet<int> mengeA = new HashSet<int>
{
    1, 2, 3
};

HashSet<int> mengeB = new HashSet<int>
{
    3, 4, 5
};

mengeA.UnionWith(mengeB);
```

mengeA enthält anschließend:

```text
1, 2, 3, 4, 5
```

Weitere Mengenoperationen:

| Methode | Bedeutung |
|---|---|
| UnionWith() | Vereinigungsmenge |
| IntersectWith() | Schnittmenge |
| ExceptWith() | Differenzmenge |
| SymmetricExceptWith() | Symmetrische Differenz |
| Contains() | Element überprüfen |

Ein HashSet eignet sich beispielsweise für
eindeutige Artikelnummern, Kategorien oder
Benutzernamen.

## Tuple

Ein Tuple fasst mehrere zusammengehörige
Werte in einer Datenstruktur zusammen.

Die Werte können unterschiedliche
Datentypen besitzen.

```csharp
(string Name, decimal Preis, int Bestand) artikel =
    ("Jasminreis", 4.99m, 10);

Console.WriteLine(artikel.Name);
Console.WriteLine(artikel.Preis);
Console.WriteLine(artikel.Bestand);
```

### Tuple als Rückgabewert

Eine Methode kann mithilfe eines Tuples
mehrere Ergebnisse zurückgeben.

```csharp
static (int Minimum, int Maximum) WerteErmitteln()
{
    return (10, 50);
}

var ergebnis = WerteErmitteln();

Console.WriteLine(ergebnis.Minimum);
Console.WriteLine(ergebnis.Maximum);
```

### Dekonstruktion

Die einzelnen Werte eines Tuples können
direkt separaten Variablen zugewiesen werden.

```csharp
var (minimum, maximum) = WerteErmitteln();

Console.WriteLine(minimum);
Console.WriteLine(maximum);
```

Ein Tuple eignet sich besonders für einfache,
zusammengehörige Daten.

Bei komplexeren Daten mit eigenen Eigenschaften,
Methoden und Validierungen sind Klassen häufig
die bessere Wahl.

## Vergleich der Datenstrukturen

| Datenstruktur | Dynamische Größe | Duplikate | Zugriff |
|---|---|---|---|
| Array | Nein | Ja | Index |
| List | Ja | Ja | Index |
| Dictionary | Ja | Nur bei Werten | Schlüssel |
| HashSet | Ja | Nein | Element |
| Tuple | Feste Anzahl an Werten | Ja | Position oder Name |

## Praktisches Beispiel: Lagerverwaltung

In meiner Lagerverwaltung werden ein Dictionary
und benannte Tuples miteinander kombiniert.

```csharp
Dictionary<string,
    (string Name, int Bestand,
     decimal Preis, int Mindestbestand)> lager =
        new Dictionary<string,
            (string Name, int Bestand,
             decimal Preis, int Mindestbestand)>();

lager.Add("A001", ("Jasminreis", 10, 4.99m, 3));
lager.Add("A002", ("Instantnudeln", 20, 1.49m, 5));

foreach (var eintrag in lager)
{
    Console.WriteLine($"Artikelnummer: {eintrag.Key}");
    Console.WriteLine($"Name: {eintrag.Value.Name}");
    Console.WriteLine($"Bestand: {eintrag.Value.Bestand}");
    Console.WriteLine($"Preis: {eintrag.Value.Preis:F2}");
    Console.WriteLine();
}
```

Die Artikelnummer dient als eindeutiger Schlüssel.
Das Tuple enthält die zugehörigen Produktdaten.

## Praktisches Beispiel: Shop-Anwendung

In meiner objektorientierten Shop-Anwendung
werden zwei unterschiedliche Listen verwendet.

```csharp
private readonly List<Artikel> sortiment =
    new List<Artikel>();

private readonly List<WarenkorbPosition> positionen =
    new List<WarenkorbPosition>();
```

Das Sortiment enthält die angebotenen Artikel.

Die Liste der Warenkorbpositionen speichert
Artikel gemeinsam mit ihrer jeweiligen Menge.

Dadurch können mehrfach ausgewählte Artikel
zusammengefasst werden.

## Praktisches Beispiel: Wettrennen

In meinem Wettrennen speichert eine Liste
sämtliche Teilnehmer.

Eine zweite Liste enthält die Teilnehmer mit
der aktuell höchsten Position.

```csharp
List<Teilnehmer> fuehrende =
    new List<Teilnehmer>();

int hoechstePosition = 0;

foreach (Teilnehmer teilnehmer in teilnehmerListe)
{
    if (teilnehmer.Position > hoechstePosition)
    {
        hoechstePosition = teilnehmer.Position;

        fuehrende.Clear();
        fuehrende.Add(teilnehmer);
    }
    else if (teilnehmer.Position == hoechstePosition)
    {
        fuehrende.Add(teilnehmer);
    }
}
```

Bei einem Gleichstand können mehrere Teilnehmer
in der Liste der Führenden gespeichert werden.

Am Ende des Rennens wird bei gleicher höchster
Zielposition zufällig ein Gewinner ausgewählt.

## Häufige Fehler

- Arraygrenzen überschreiten.
- Length und Count verwechseln.
- Einen bereits vorhandenen Dictionary-Schlüssel
  mit Add() erneut hinzufügen.
- Auf nicht vorhandene Dictionary-Schlüssel zugreifen.
- Eine Liste während einer foreach-Schleife
  strukturell verändern.
- Eine feste Reihenfolge bei HashSets voraussetzen.

## Merksätze

- Arrays besitzen eine feste Länge.
- Listen können dynamisch erweitert werden.
- Dictionary speichert Schlüssel-Wert-Paare.
- Dictionary-Schlüssel müssen eindeutig sein.
- HashSet verhindert doppelte Elemente.
- Tuples fassen zusammengehörige Werte zusammen.
- Collections können eigene Objekte speichern.
- Die Wahl der Datenstruktur hängt von der
  jeweiligen Aufgabenstellung ab.

---

[Zurück zur Übersicht](../README.md)
