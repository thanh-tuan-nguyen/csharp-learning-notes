
# Konstruktoren in C#

Ein Konstruktor ist ein spezieller Bestandteil
einer Klasse, der bei der Erstellung eines
Objekts ausgeführt wird.

Er dient insbesondere zur Initialisierung von
Eigenschaften, Feldern und Ausgangszuständen
sowie zur Überprüfung übergebener Daten.

## Aufbau eines Konstruktors

```csharp
public class Teilnehmer
{
    public string Name { get; private set; }
    public int Position { get; private set; }

    public Teilnehmer(string name)
    {
        Name = name;
        Position = 0;
    }
}
```

Ein Konstruktor besitzt folgende Merkmale:

- Er trägt denselben Namen wie die Klasse.
- Er besitzt keinen Rückgabetyp.
- Er kann Parameter entgegennehmen.
- Er wird bei der Objekterstellung ausgeführt.
- Eine Klasse kann mehrere Konstruktoren besitzen.

## Objekterstellung mit new

```csharp
Teilnehmer mario = new Teilnehmer("Mario");
```

Bei dieser Anweisung wird ein neues Objekt
der Klasse Teilnehmer erstellt.

Der Konstruktor erhält den Namen Mario
und initialisiert die Eigenschaften.

Das Objekt besitzt anschließend folgende Werte:

| Eigenschaft | Wert |
|---|---|
| Name | Mario |
| Position | 0 |

## Impliziter Standardkonstruktor

Wenn eine Klasse keinen eigenen
Instanzkonstruktor besitzt, stellt der
Compiler normalerweise einen parameterlosen
Konstruktor bereit.

```csharp
public class Artikel
{
    public string Name { get; set; } = "";
    public decimal Preis { get; set; }
}
```

Ein Objekt kann ohne Argumente erstellt werden.

```csharp
Artikel artikel = new Artikel();

artikel.Name = "Jasminreis";
artikel.Preis = 4.99m;
```

Sobald ein eigener Instanzkonstruktor
definiert wird, stellt der Compiler nicht
mehr automatisch einen parameterlosen
Konstruktor bereit.

## Eigener parameterloser Konstruktor

Ein parameterloser Konstruktor kann
auch ausdrücklich definiert werden.

```csharp
public class Teilnehmer
{
    public string Name { get; private set; }
    public int Position { get; private set; }

    public Teilnehmer()
    {
        Name = "Unbekannt";
        Position = 0;
    }
}
```

Aufruf:

```csharp
Teilnehmer teilnehmer = new Teilnehmer();
```

Dadurch erhält das Objekt festgelegte
Ausgangswerte.

## Parametrisierter Konstruktor

Ein parametrisierter Konstruktor benötigt
Argumente bei der Objekterstellung.

```csharp
public class Artikel
{
    public string Name { get; private set; }
    public decimal Preis { get; private set; }

    public Artikel(string name, decimal preis)
    {
        Name = name;
        Preis = preis;
    }
}
```

Aufruf:

```csharp
Artikel reis = new Artikel("Jasminreis", 4.99m);

Artikel nudeln = new Artikel("Instantnudeln", 1.49m);
```

Beide Objekte besitzen unterschiedliche
Werte, obwohl sie aus derselben Klasse
erstellt wurden.

## Das Schlüsselwort this

Mit this wird auf das aktuelle Objekt
zugegriffen.

Das ist besonders hilfreich, wenn ein
Parameter denselben Namen wie ein Feld
oder eine Eigenschaft besitzt.

```csharp
public class Rennen
{
    private int streckenlaenge;

    public Rennen(int streckenlaenge)
    {
        this.streckenlaenge = streckenlaenge;
    }
}
```

| Ausdruck | Bedeutung |
|---|---|
| this.streckenlaenge | Feld des aktuellen Objekts |
| streckenlaenge | Übergebener Konstruktorparameter |

Aufruf:

```csharp
Rennen rennen = new Rennen(100);
```

Der übergebene Wert 100 wird im
Rennobjekt gespeichert.

Dieses Prinzip verwende ich in meiner
Rennsimulation.

## Konstruktorüberladung

Eine Klasse kann mehrere Konstruktoren
mit unterschiedlichen Parameterlisten
besitzen.

Dieses Prinzip ähnelt der Methodenüberladung.

```csharp
public class Teilnehmer
{
    public string Name { get; private set; }
    public int Position { get; private set; }

    public Teilnehmer()
    {
        Name = "Unbekannt";
        Position = 0;
    }

    public Teilnehmer(string name)
    {
        Name = name;
        Position = 0;
    }
}
```

Unterschiedliche Aufrufe sind möglich:

```csharp
Teilnehmer ersterTeilnehmer =
    new Teilnehmer();

Teilnehmer zweiterTeilnehmer =
    new Teilnehmer("Mario");
```

Der Compiler entscheidet anhand der
Argumente, welcher Konstruktor
aufgerufen wird.

## Konstruktorverkettung

Mit this() kann ein Konstruktor einen
anderen Konstruktor derselben Klasse
aufrufen.

Dadurch wird doppelter Quellcode vermieden.

```csharp
public class Teilnehmer
{
    public string Name { get; private set; }
    public int Position { get; private set; }

    public Teilnehmer() : this("Unbekannt")
    {
    }

    public Teilnehmer(string name)
    {
        Name = name;
        Position = 0;
    }
}
```

Bei folgendem Aufruf:

```csharp
Teilnehmer teilnehmer = new Teilnehmer();
```

wird über this("Unbekannt") der
parametrisierte Konstruktor ausgeführt.

Die Initialisierung findet dadurch
an einer zentralen Stelle statt.

## Initialisierung von Eigenschaften

Eigenschaften können bereits bei ihrer
Deklaration einen Standardwert erhalten.

```csharp
public class Artikel
{
    public string Name { get; set; } = "";
    public int Bestand { get; set; } = 0;
}
```

Alternativ können die Werte innerhalb
eines Konstruktors gesetzt werden.

```csharp
public class Artikel
{
    public string Name { get; private set; }
    public int Bestand { get; private set; }

    public Artikel(string name)
    {
        Name = name;
        Bestand = 0;
    }
}
```

Ein Konstruktor ist besonders sinnvoll,
wenn die Initialisierung von übergebenen
Argumenten abhängig ist.

## Objektinitialisierer

Mit einem Objektinitialisierer können
zugängliche Eigenschaften direkt bei
der Objekterstellung gesetzt werden.

```csharp
public class Artikel
{
    public string Name { get; set; } = "";
    public decimal Preis { get; set; }
    public int Bestand { get; set; }
}
```

Objekterstellung:

```csharp
Artikel artikel = new Artikel
{
    Name = "Jasminreis",
    Preis = 4.99m,
    Bestand = 10
};
```

Zuerst wird der Konstruktor ausgeführt.

Anschließend werden die angegebenen
Eigenschaften gesetzt.

Ein Objektinitialisierer ersetzt
nicht grundsätzlich einen Konstruktor.

Bei Eigenschaften mit private set
ist eine externe Zuweisung über
einen Objektinitialisierer nicht möglich.

## Datenvalidierung im Konstruktor

Konstruktoren können verhindern,
dass Objekte mit ungültigen Daten
erstellt werden.

```csharp
public class Teilnehmer
{
    public string Name { get; private set; }
    public int Position { get; private set; }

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
}
```

Folgende Objekterstellung ist gültig:

```csharp
Teilnehmer mario = new Teilnehmer("Mario");
```

Folgende Objekterstellung löst eine
Exception aus:

```csharp
Teilnehmer teilnehmer = new Teilnehmer("");
```

Dadurch kann kein erfolgreich erstelltes
Teilnehmerobjekt einen leeren Namen besitzen.

## Praktisches Beispiel: Kategorie

In meiner Shop-Anwendung wird eine
Kategorie mit einem Namen und einem
Mehrwertsteuersatz erstellt.

```csharp
public class Kategorie
{
    public string Name { get; private set; }

    public decimal Mehrwertsteuersatz
    {
        get;
        private set;
    }

    public Kategorie(
        string name,
        decimal mehrwertsteuersatz)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Kategoriename darf nicht leer sein.");
        }

        if (mehrwertsteuersatz < 0 ||
            mehrwertsteuersatz > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(mehrwertsteuersatz));
        }

        Name = name;
        Mehrwertsteuersatz = mehrwertsteuersatz;
    }
}
```

Objekterstellung:

```csharp
Kategorie lebensmittel =
    new Kategorie("Lebensmittel", 7m);

Kategorie haushaltswaren =
    new Kategorie("Haushaltswaren", 19m);
```

Durch die Validierung werden leere
Kategorienamen und Mehrwertsteuersätze
außerhalb des festgelegten Wertebereichs
verhindert.

Der Bereich von 0 bis 100 Prozent
ist eine Validierungsregel meiner
Übungsanwendung.

## Praktisches Beispiel: Artikel

Die Artikelklasse meiner Shop-Anwendung
benötigt mehrere Informationen bei
der Objekterstellung.

```csharp
public class Artikel
{
    public string Produktname { get; private set; }
    public decimal Preis { get; private set; }
    public string Artikelnummer { get; private set; }
    public Kategorie Kategorie { get; private set; }
    public int Lagerbestand { get; private set; }

    public Artikel(
        string produktname,
        decimal preis,
        string artikelnummer,
        Kategorie kategorie,
        int lagerbestand)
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

        if (string.IsNullOrWhiteSpace(artikelnummer))
        {
            throw new ArgumentException(
                "Artikelnummer darf nicht leer sein.");
        }

        if (kategorie == null)
        {
            throw new ArgumentNullException(
                nameof(kategorie));
        }

        if (lagerbestand < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(lagerbestand));
        }

        Produktname = produktname;
        Preis = preis;
        Artikelnummer = artikelnummer;
        Kategorie = kategorie;
        Lagerbestand = lagerbestand;
    }
}
```

### Objekterstellung

```csharp
Kategorie lebensmittel =
    new Kategorie("Lebensmittel", 7m);

Artikel reis = new Artikel(
    "Jasminreis",
    4.99m,
    "A001",
    lebensmittel,
    10);
```

### Übergebene Konstruktorargumente

| Parameter | Wert |
|---|---|
| produktname | Jasminreis |
| preis | 4,99 Euro |
| artikelnummer | A001 |
| kategorie | Lebensmittel |
| lagerbestand | 10 |

Der Konstruktor überprüft sämtliche
übergebenen Daten, bevor die Werte
den Eigenschaften zugewiesen werden.

Dabei wird auch ein Objekt der Klasse
Kategorie als Argument übergeben.

Dadurch entsteht eine Beziehung
zwischen Artikel und Kategorie.

## Praktisches Beispiel: Warenkorbposition

Eine Warenkorbposition verbindet
einen Artikel mit einer bestimmten Menge.

```csharp
public class WarenkorbPosition
{
    public Artikel Artikel { get; private set; }
    public int Menge { get; private set; }

    public WarenkorbPosition(
        Artikel artikel,
        int menge)
    {
        if (artikel == null)
        {
            throw new ArgumentNullException(
                nameof(artikel));
        }

        if (menge <= 0)
        {
            throw new ArgumentException(
                "Ungültige Menge.");
        }

        Artikel = artikel;
        Menge = menge;
    }

    public decimal BerechnePositionspreis()
    {
        return Artikel.Preis * Menge;
    }
}
```

Aufruf:

```csharp
WarenkorbPosition position =
    new WarenkorbPosition(reis, 3);

Console.WriteLine(
    position.BerechnePositionspreis());
```

Ergebnis:

```text
14,97
```

Der Konstruktor stellt sicher, dass eine
neu erstellte Warenkorbposition einen
Artikel und eine positive Menge besitzt.

Die Bestandsprüfung erfolgt separat
innerhalb der Einkaufswagenverwaltung.

## Praktisches Beispiel: Wettrennen

In meiner Rennsimulation werden
Konstruktoren für die Initialisierung
des Rennens und seiner Teilnehmer verwendet.

### Rennen.cs

```csharp
public class Rennen
{
    private int streckenlaenge;

    private readonly List<Teilnehmer> teilnehmerListe =
        new List<Teilnehmer>();

    private readonly Random zufall = new Random();

    public Rennen(int streckenlaenge)
    {
        if (streckenlaenge <= 0)
        {
            throw new ArgumentException(
                "Ungültige Streckenlänge.");
        }

        this.streckenlaenge = streckenlaenge;
    }
}
```

Aufruf:

```csharp
Rennen rennen = new Rennen(100);
```

Bei der Erstellung des Rennobjekts
werden folgende Daten initialisiert:

- Eine leere Teilnehmerliste.
- Ein Zufallsgenerator.
- Eine Streckenlänge von 100 Metern.

### Teilnehmer.cs

```csharp
public class Teilnehmer
{
    public string Name { get; private set; }
    public int Position { get; private set; }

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

    public void Bewegen(Random zufall)
    {
        Position += zufall.Next(1, 11);
    }
}
```

Aufruf:

```csharp
Teilnehmer mario = new Teilnehmer("Mario");

Teilnehmer luigi = new Teilnehmer("Luigi");
```

Beide Teilnehmer erhalten unterschiedliche
Namen, starten jedoch bei derselben Position.

Die Position 0 wird bewusst innerhalb
des Konstruktors festgelegt und nicht
als Argument übergeben.

Dadurch beginnen alle Teilnehmer unter
denselben Startbedingungen.

## Ablauf einer Objekterstellung

```mermaid
flowchart TD
    A["Objekt mit new erstellen"] --> B["Feldinitialisierung"]
    B --> C["Konstruktor ausführen"]
    C --> D{"Argumente gültig?"}
    D -->|Ja| E["Eigenschaften zuweisen"]
    D -->|Nein| F["Exception auslösen"]
    E --> G["Objekt steht zur Verfügung"]
    F --> H["Objekterstellung fehlgeschlagen"]
```

Das Diagramm zeigt vereinfacht die
Objekterstellung in meinen bisherigen
Klassen ohne eigene Vererbungshierarchie.

## Konstruktoren und readonly

Readonly-Felder können bei ihrer
Deklaration oder innerhalb eines
passenden Konstruktors initialisiert werden.

```csharp
public class Rennen
{
    private readonly int streckenlaenge;

    public Rennen(int streckenlaenge)
    {
        this.streckenlaenge = streckenlaenge;
    }
}
```

Nach der Initialisierung kann dem Feld
innerhalb gewöhnlicher Methoden kein
neuer Wert mehr zugewiesen werden.

Für eine Rennstrecke, die nach der
Objekterstellung unverändert bleiben soll,
wäre readonly eine sinnvolle Erweiterung.

## Konstruktoren automatisiert testen

Auch die Initialisierung und Validierung
von Objekten kann mit xUnit getestet werden.

```csharp
using Xunit;

public class TeilnehmerTests
{
    [Fact]
    public void Konstruktor_GueltigerName_InitialisiertObjekt()
    {
        Teilnehmer teilnehmer =
            new Teilnehmer("Mario");

        Assert.Equal("Mario", teilnehmer.Name);
        Assert.Equal(0, teilnehmer.Position);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Konstruktor_UngueltigerName_WirftException(
        string name)
    {
        Assert.Throws<ArgumentException>(
            () => new Teilnehmer(name));
    }
}
```

Diese Tests überprüfen sowohl die
erfolgreiche Objekterstellung als auch
die Behandlung ungültiger Argumente.

Sie stellen eine mögliche Erweiterung
meiner bisherigen Rennsimulation dar.

## Testfälle für Konstruktoren

| Testfall | Erwartetes Verhalten |
|---|---|
| Gültiger Teilnehmername | Objekt wird erstellt |
| Leerer Teilnehmername | Exception |
| Teilnehmername nur mit Leerzeichen | Exception |
| Neuer Teilnehmer | Position beträgt 0 |
| Streckenlänge 100 | Rennen wird erstellt |
| Streckenlänge 0 | Exception |
| Negativer Artikelpreis | Exception |
| Lagerbestand 0 | Erlaubt |
| Negativer Lagerbestand | Exception |
| Kategorie fehlt | Exception |
| Warenkorbmenge 0 | Exception |

## Konstruktor und Methode im Vergleich

| Eigenschaft | Konstruktor | Methode |
|---|---|---|
| Name | Entspricht dem Klassennamen | Frei wählbar |
| Rückgabetyp | Keiner | void oder Datentyp |
| Aufruf | Bei der Objekterstellung | Bei Bedarf |
| Parameter | Möglich | Möglich |
| Überladung | Möglich | Möglich |
| Hauptaufgabe | Initialisierung | Verhalten und Verarbeitung |

## Häufige Fehler

- Einen Rückgabetyp beim Konstruktor angeben.
- Konstruktor und Klassenname unterschiedlich benennen.
- Benötigte Argumente bei new vergessen.
- Parameter in falscher Reihenfolge übergeben.
- Eigenschaften nicht initialisieren.
- Ungültige Daten ohne Prüfung übernehmen.
- this bei gleichnamigen Feldern vergessen.
- Doppelten Initialisierungscode in mehreren
  Konstruktoren verwenden.
- Einen automatisch verfügbaren parameterlosen
  Konstruktor trotz eigener Konstruktoren erwarten.

## Merksätze

- Konstruktoren initialisieren neue Objekte.
- Ein Konstruktor trägt den Namen seiner Klasse.
- Konstruktoren besitzen keinen Rückgabetyp.
- Parameter ermöglichen individuelle Objektwerte.
- this verweist auf das aktuelle Objekt.
- this() ermöglicht die Konstruktorverkettung.
- Konstruktoren können überladen werden.
- Datenvalidierung verhindert ungültige Objektzustände.
- Konstruktoren können andere Objekte als
  Argumente entgegennehmen.
- Unit-Tests können die Initialisierung und
  Validierung von Objekten überprüfen.

---

[Zurück zur Übersicht](../README.md)
