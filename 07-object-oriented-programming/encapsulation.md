
# Datenkapselung in C#

Die Datenkapselung (Encapsulation) ist eines
der grundlegenden Prinzipien der
objektorientierten Programmierung.

Sie dient dazu, den internen Zustand eines
Objekts vor unkontrollierten Zugriffen und
Veränderungen zu schützen.

Statt Daten direkt zu verändern, erfolgt
der Zugriff über definierte Eigenschaften
und Methoden.

## Warum ist Datenkapselung wichtig?

Ohne Datenkapselung könnten Eigenschaften
eines Objekts beliebig verändert werden.

```csharp
public class Artikel
{
    public int Lagerbestand;
}
```

Folgende Änderung wäre möglich:

```csharp
Artikel artikel = new Artikel();

artikel.Lagerbestand = -100;
```

Ein negativer Lagerbestand ist in meiner
Shop-Anwendung jedoch nicht zulässig.

Durch Datenkapselung können solche
ungültigen Zustände verhindert werden.

## Zugriffsmodifizierer

C# bietet verschiedene Zugriffsmodifizierer,
mit denen die Sichtbarkeit von Klassen
und ihren Bestandteilen gesteuert wird.

| Modifizierer | Bedeutung |
|---|---|
| public | Öffentlich zugänglich |
| private | Nur innerhalb des enthaltenden Typs zugänglich |
| protected | Innerhalb der Klasse und abgeleiteter Klassen zugänglich |
| internal | Innerhalb derselben Assembly zugänglich |
| protected internal | Dieselbe Assembly oder abgeleitete Klassen |
| private protected | Abgeleitete Klassen innerhalb derselben Assembly |

In meinen bisherigen Praxisprojekten
verwende ich hauptsächlich public und private.

## Private Felder

Ein privates Feld kann von außerhalb
der Klasse nicht direkt verändert werden.

```csharp
public class Artikel
{
    private int lagerbestand = 10;
}
```

Folgender Zugriff wäre nicht erlaubt:

```csharp
Artikel artikel = new Artikel();

artikel.lagerbestand = -100;
```

Der Compiler verhindert diesen Zugriff.

## Getter und Setter

Getter und Setter ermöglichen einen
kontrollierten Zugriff auf Eigenschaften.

- Getter: Wert auslesen.
- Setter: Wert verändern.

```csharp
public class Artikel
{
    private int lagerbestand;

    public int Lagerbestand
    {
        get
        {
            return lagerbestand;
        }

        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value));
            }

            lagerbestand = value;
        }
    }
}
```

Das Schlüsselwort value enthält den
Wert, der der Eigenschaft zugewiesen wird.

```csharp
Artikel artikel = new Artikel();

artikel.Lagerbestand = 10;

Console.WriteLine(artikel.Lagerbestand);
```

Eine negative Zuweisung löst eine
Exception aus.

## Automatisch implementierte Properties

Eigenschaften können auch in einer
verkürzten Schreibweise definiert werden.

```csharp
public string Produktname { get; set; }
```

Der Compiler übernimmt dabei die
Erstellung des internen Feldes.

Diese Schreibweise wird als
Auto-Implemented Property bezeichnet.

## Eigenschaften mit private set

Mit private set kann eine Eigenschaft
von außen gelesen, aber nur innerhalb
der eigenen Klasse verändert werden.

```csharp
public class Artikel
{
    public int Lagerbestand { get; private set; }

    public Artikel(int lagerbestand)
    {
        if (lagerbestand < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(lagerbestand));
        }

        Lagerbestand = lagerbestand;
    }
}
```

Das Auslesen ist erlaubt:

```csharp
Artikel artikel = new Artikel(10);

Console.WriteLine(artikel.Lagerbestand);
```

Eine direkte Veränderung von außen
ist dagegen nicht erlaubt:

```csharp
artikel.Lagerbestand = -100;
```

Der Compiler erkennt den unzulässigen Zugriff.

Dieses Prinzip verwende ich in meiner
Shop-Anwendung.

## Eigenschaften mit ausschließlich get

Eine automatisch implementierte Eigenschaft
kann auch ohne Setter definiert werden.

```csharp
public class Artikel
{
    public string Artikelnummer { get; }

    public Artikel(string artikelnummer)
    {
        Artikelnummer = artikelnummer;
    }
}
```

Die Artikelnummer wird bei der Erstellung
des Objekts festgelegt.

Anschließend kann ihr kein neuer Wert
zugewiesen werden.

Dies eignet sich für Informationen,
die nach der Initialisierung unverändert
bleiben sollen.

## Eigenschaften mit init

Mit init kann eine Eigenschaft während
der Objektinitialisierung gesetzt werden.

```csharp
public class Artikel
{
    public string Artikelnummer { get; init; } = "";
}
```

Objekterstellung:

```csharp
Artikel artikel = new Artikel
{
    Artikelnummer = "A001"
};
```

Nach der Initialisierung ist eine
erneute Zuweisung nicht mehr erlaubt.

init stellt eine weitere Möglichkeit
dar, unveränderbare Eigenschaften
zu modellieren.

Eine fachliche Validierung muss
bei Bedarf zusätzlich erfolgen.

## Vergleich der Eigenschaften

| Eigenschaft | Extern lesbar | Extern veränderbar |
|---|---|---|
| public get; set; | Ja | Ja |
| public get; private set; | Ja | Nein |
| public get; | Ja | Nein |
| public get; init; | Ja | Nur bei Initialisierung |

## Kontrollierte Veränderungen durch Methoden

Anstatt Eigenschaften direkt zu verändern,
können dafür eigene Methoden bereitgestellt
werden.

Dadurch lassen sich fachliche Regeln
zentral innerhalb einer Klasse umsetzen.

```csharp
public class Artikel
{
    public int Lagerbestand { get; private set; }

    public Artikel(int lagerbestand)
    {
        if (lagerbestand < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(lagerbestand));
        }

        Lagerbestand = lagerbestand;
    }

    public bool BestandReduzieren(int menge)
    {
        if (menge <= 0 || menge > Lagerbestand)
        {
            return false;
        }

        Lagerbestand -= menge;

        return true;
    }
}
```

Die Methode überprüft zunächst,
ob die gewünschte Menge gültig ist.

Nur bei ausreichendem Lagerbestand
wird die Änderung durchgeführt.

## Praktisches Beispiel: Lagerbestand reduzieren

```csharp
Artikel artikel = new Artikel(10);

bool erfolgreich =
    artikel.BestandReduzieren(3);

Console.WriteLine(erfolgreich);
Console.WriteLine(artikel.Lagerbestand);
```

Ausgabe:

```text
True
7
```

Bei einer zu großen Menge:

```csharp
bool erfolgreich =
    artikel.BestandReduzieren(20);

Console.WriteLine(erfolgreich);
Console.WriteLine(artikel.Lagerbestand);
```

Ausgabe:

```text
False
7
```

Der Lagerbestand bleibt unverändert,
da die gewünschte Menge nicht
verfügbar ist.

## Praktisches Beispiel: Lagerbestand erhöhen

In meiner Shop-Anwendung wird der
Lagerbestand wieder erhöht, wenn
Artikel aus dem Einkaufswagen
entfernt werden.

```csharp
public void BestandErhoehen(int menge)
{
    if (menge <= 0)
    {
        throw new ArgumentException(
            "Ungültige Menge.");
    }

    Lagerbestand += menge;
}
```

Beispiel:

```csharp
artikel.BestandErhoehen(5);

Console.WriteLine(artikel.Lagerbestand);
```

Ausgehend von einem Lagerbestand
von 7 beträgt der neue Bestand 12.

Die direkte Veränderung der Eigenschaft
bleibt außerhalb der Klasse gesperrt.

## Invarianten

Eine Invariante ist eine Bedingung,
die für den gültigen Zustand eines
Objekts dauerhaft erfüllt sein soll.

Beispiele aus meiner Shop-Anwendung:

- Der Lagerbestand darf nicht negativ sein.
- Der Artikelpreis darf nicht negativ sein.
- Der Produktname darf nicht leer sein.
- Eine Warenkorbposition muss einen Artikel besitzen.
- Die Menge einer gespeicherten Warenkorbposition
  muss größer als 0 sein.

Konstruktoren, Eigenschaften und Methoden
sollen gemeinsam sicherstellen, dass
diese Regeln eingehalten werden.

Bei der ursprünglichen Warenkorbverwaltung
kann eine Position beim Entfernen kurzfristig
die Menge 0 erreichen, bevor sie aus der
Liste entfernt wird.

## readonly

Mit readonly kann verhindert werden,
dass einem Feld nach seiner Initialisierung
und Konstruktion ein neuer Wert
zugewiesen wird.

```csharp
public class Rennen
{
    private readonly int streckenlaenge;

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

Die Streckenlänge wird bei der Erstellung
des Rennobjekts festgelegt.

Eine spätere Zuweisung innerhalb einer
gewöhnlichen Methode ist nicht möglich.

## readonly bei Collections

In meinen objektorientierten Projekten
verwende ich private readonly-Listen.

```csharp
private readonly List<Teilnehmer> teilnehmerListe =
    new List<Teilnehmer>();
```

Die Listenreferenz kann nach der
Initialisierung und Konstruktion
nicht durch eine andere Liste
ersetzt werden.

Die Inhalte der Liste können
jedoch weiterhin verändert werden.

```csharp
teilnehmerListe.Add(new Teilnehmer("Mario"));

teilnehmerListe.Clear();
```

readonly macht eine Collection
also nicht automatisch unveränderbar.

## readonly und const

| Eigenschaft | readonly | const |
|---|---|---|
| Wert bei Kompilierung erforderlich | Nein | Ja |
| Initialisierung im Konstruktor | Ja | Nein |
| Unterschiedlicher Wert pro Objekt | Möglich | Nein |
| Unterstützt Laufzeitwerte | Ja | Nein |
| Nachträglich neu zuweisbar | Nein | Nein |

Beispiel:

```csharp
private const decimal Maximalrabatt = 0.20m;

private readonly int streckenlaenge;
```

const eignet sich für feststehende
Konstanten zur Kompilierzeit.

readonly eignet sich für Werte,
die beispielsweise erst bei der
Objekterstellung bekannt werden.

## Collections vor externen Zugriffen schützen

Auch Listen sollten nicht grundsätzlich
öffentlich veränderbar sein.

Eine ungünstige Umsetzung wäre:

```csharp
public List<Teilnehmer> TeilnehmerListe =
    new List<Teilnehmer>();
```

Andere Klassen könnten dadurch
Teilnehmer beliebig hinzufügen,
entfernen oder die gesamte Liste ersetzen.

Eine bessere Trennung ist:

```csharp
private readonly List<Teilnehmer> teilnehmerListe =
    new List<Teilnehmer>();

public void TeilnehmerHinzufuegen(
    Teilnehmer teilnehmer)
{
    if (teilnehmer == null)
    {
        throw new ArgumentNullException(
            nameof(teilnehmer));
    }

    teilnehmerListe.Add(teilnehmer);
}
```

Damit erfolgt der Zugriff über eine
definierte Methode.

Diese Methode könnte später um weitere
Prüfungen erweitert werden, beispielsweise
zur Vermeidung doppelter Teilnehmer.

## Schreibgeschützte Collections

Wenn andere Klassen eine Liste lesen,
aber nicht direkt verändern sollen,
kann eine schreibgeschützte Ansicht
bereitgestellt werden.

```csharp
public IReadOnlyList<Teilnehmer> Teilnehmer =>
    teilnehmerListe.AsReadOnly();
```

Dadurch können andere Klassen
Teilnehmerinformationen auslesen,
aber nicht direkt Elemente über
diese Ansicht hinzufügen oder entfernen.

Die enthaltenen Objekte sind dadurch
nicht automatisch unveränderbar.

Diese Eigenschaft stellt eine mögliche
Erweiterung meiner Rennsimulation dar.

## Praktisches Projekt: Artikelklasse

Die Artikelklasse meiner Shop-Anwendung
verwendet mehrere Eigenschaften mit
private set.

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

    public bool BestandReduzieren(int menge)
    {
        if (menge <= 0 || menge > Lagerbestand)
        {
            return false;
        }

        Lagerbestand -= menge;

        return true;
    }

    public void BestandErhoehen(int menge)
    {
        if (menge <= 0)
        {
            throw new ArgumentException(
                "Ungültige Menge.");
        }

        Lagerbestand += menge;
    }

    public decimal BerechneNettopreis()
    {
        return Preis /
            (1 + Kategorie.Mehrwertsteuersatz / 100);
    }

    public decimal BerechneMehrwertsteuer()
    {
        return Preis - BerechneNettopreis();
    }
}
```

Die Artikelklasse verwaltet ihre
Daten und Bestandsänderungen selbst.

Andere Klassen müssen die bereitgestellten
Methoden verwenden, um den Lagerbestand
zu verändern.

## Praktisches Projekt: Einkaufswagen

Die Einkaufswagenklasse besitzt eine
private Liste mit Warenkorbpositionen.

```csharp
private readonly List<WarenkorbPosition> positionen =
    new List<WarenkorbPosition>();
```

Der Zugriff auf diese Liste erfolgt
über öffentliche Methoden.

Beispiele:

- ArtikelHinzufuegen()
- ArtikelEntfernen()
- ArtikelSuchen()
- ArtikelAnzeigen()
- BerechneGesamtpreis()
- EinkaufswagenLeeren()
- EinkaufAbschliessen()

Dadurch kann die interne Verwaltung
der Warenkorbpositionen innerhalb
der Klasse bleiben.

## Kontrollierter Zugriff auf Lagerbestände

Beim Hinzufügen eines Artikels zum
Einkaufswagen arbeiten mehrere
Klassen zusammen.

```mermaid
flowchart TD
    A["Artikel hinzufügen"] --> B{"Menge gültig?"}
    B -->|Nein| C["Vorgang ablehnen"]
    B -->|Ja| D{"Bestand ausreichend?"}
    D -->|Nein| C
    D -->|Ja| E["Artikel reduziert eigenen Bestand"]
    E --> F{"Warenkorbposition vorhanden?"}
    F -->|Ja| G["Menge erhöhen"]
    F -->|Nein| H["Position erstellen"]
    G --> I["Vorgang erfolgreich"]
    H --> I
```

Der Einkaufswagen verändert den
Lagerbestand nicht unmittelbar über
eine Eigenschaft.

Stattdessen ruft er die Methode
BestandReduzieren des Artikels auf.

Dadurch bleibt die Verantwortung
für den Lagerbestand innerhalb
der Artikelklasse.

## Praktisches Projekt: Wettrennen

Auch meine Rennsimulation verwendet
Datenkapselung.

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
        int schritte = zufall.Next(1, 11);

        Position += schritte;
    }
}
```

Die Position eines Teilnehmers kann
nicht direkt von außen verändert werden.

```csharp
Teilnehmer mario = new Teilnehmer("Mario");

Random zufall = new Random();

mario.Bewegen(zufall);

Console.WriteLine(mario.Position);
```

Die Veränderung der Position erfolgt
über die Methode Bewegen.

Der Zufallsgenerator bestimmt dabei
eine Schrittweite zwischen 1 und 10.

Ein direkter Zugriff wie:

```csharp
mario.Position = 100;
```

ist außerhalb der Teilnehmerklasse
nicht erlaubt.

## Klassendiagramm mit Sichtbarkeiten

In UML-Klassendiagrammen können
Zugriffsmodifizierer durch Symbole
dargestellt werden.

| Symbol | Sichtbarkeit |
|---|---|
| + | public |
| - | private |
| # | protected |
| ~ | package |

Die UML-Paketsichtbarkeit entspricht
nicht exakt dem C#-Modifizierer internal.

### Vereinfachtes Klassendiagramm

```mermaid
classDiagram
    class Artikel {
        +string Produktname
        +decimal Preis
        +int Lagerbestand
        +BestandReduzieren(int menge) bool
        +BestandErhoehen(int menge) void
        +BerechneNettopreis() decimal
    }

    class Einkaufswagen {
        -List~WarenkorbPosition~ positionen
        +ArtikelHinzufuegen()
        +ArtikelEntfernen()
        +BerechneGesamtpreis()
    }

    class WarenkorbPosition {
        +Artikel Artikel
        +int Menge
        +MengeErhoehen()
        +MengeReduzieren()
    }

    Einkaufswagen *-- WarenkorbPosition
    WarenkorbPosition --> Artikel
```

Die öffentlich lesbaren Eigenschaften
besitzen in der Implementierung
private Setter.

Das Diagramm stellt die Sichtbarkeiten
und Klassenbeziehungen vereinfacht dar.

## Datenkapselung automatisiert testen

Auch die Einhaltung fachlicher Regeln
kann mit xUnit überprüft werden.

```csharp
using Xunit;

public class ArtikelTests
{
    private Artikel ErstelleArtikel()
    {
        Kategorie lebensmittel =
            new Kategorie("Lebensmittel", 7m);

        return new Artikel(
            "Jasminreis",
            4.99m,
            "A001",
            lebensmittel,
            10);
    }

    [Fact]
    public void BestandReduzieren_GueltigeMenge_ReduziertBestand()
    {
        // Arrange
        Artikel artikel = ErstelleArtikel();

        // Act
        bool erfolgreich =
            artikel.BestandReduzieren(3);

        // Assert
        Assert.True(erfolgreich);
        Assert.Equal(7, artikel.Lagerbestand);
    }

    [Fact]
    public void BestandReduzieren_ZuGrosseMenge_BestandUnveraendert()
    {
        // Arrange
        Artikel artikel = ErstelleArtikel();

        // Act
        bool erfolgreich =
            artikel.BestandReduzieren(20);

        // Assert
        Assert.False(erfolgreich);
        Assert.Equal(10, artikel.Lagerbestand);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void BestandReduzieren_UngueltigeMenge_BestandUnveraendert(
        int menge)
    {
        Artikel artikel = ErstelleArtikel();

        bool erfolgreich =
            artikel.BestandReduzieren(menge);

        Assert.False(erfolgreich);
        Assert.Equal(10, artikel.Lagerbestand);
    }

    [Fact]
    public void BestandErhoehen_GueltigeMenge_ErhoehtBestand()
    {
        Artikel artikel = ErstelleArtikel();

        artikel.BestandErhoehen(5);

        Assert.Equal(15, artikel.Lagerbestand);
    }

    [Fact]
    public void BestandErhoehen_NegativeMenge_WirftException()
    {
        Artikel artikel = ErstelleArtikel();

        Assert.Throws<ArgumentException>(
            () => artikel.BestandErhoehen(-5));

        Assert.Equal(10, artikel.Lagerbestand);
    }
}
```

Die Tests überprüfen die vorgesehenen
Zugriffsmethoden und deren Auswirkungen
auf den internen Objektzustand.

Sie stellen eine mögliche Erweiterung
meiner bisherigen Shop-Anwendung dar.

## Testfälle für Lagerbestände

Ausgangsbestand: 10 Artikel.

| Vorgang | Erwartetes Ergebnis | Neuer Bestand |
|---|---|---:|
| Bestand um 3 reduzieren | Erfolgreich | 7 |
| Bestand um 10 reduzieren | Erfolgreich | 0 |
| Bestand um 11 reduzieren | Abgelehnt | 10 |
| Bestand um 0 reduzieren | Abgelehnt | 10 |
| Bestand um -5 reduzieren | Abgelehnt | 10 |
| Bestand um 5 erhöhen | Erfolgreich | 15 |
| Bestand um -5 erhöhen | Exception | 10 |

Jeder Testfall beginnt mit einem
unveränderten Ausgangsbestand von 10.

## Vorteile der Datenkapselung

- Schutz des internen Objektzustands
- Kontrollierter Zugriff auf Eigenschaften
- Vermeidung ungültiger Daten
- Zentrale Umsetzung fachlicher Regeln
- Klar definierte Schnittstellen
- Geringere Abhängigkeiten zwischen Klassen
- Einfachere Wartung und Erweiterbarkeit
- Bessere Testbarkeit

## Häufige Fehler

- Sämtliche Felder öffentlich deklarieren.
- Eigenschaften ohne notwendige Validierung verändern.
- private set mit vollständiger Unveränderbarkeit
  verwechseln.
- readonly-Collections für unveränderbar halten.
- Interne Listen direkt öffentlich bereitstellen.
- Fachliche Regeln ausschließlich im Hauptprogramm
  überprüfen.
- Ungültige Objektzustände nach der Erstellung
  zulassen.
- Mehrere Klassen unabhängig voneinander dieselbe
  Bestandslogik implementieren.

## Merksätze

- Datenkapselung schützt den internen Objektzustand.
- private beschränkt den direkten Zugriff.
- Properties ermöglichen kontrollierten Datenzugriff.
- Getter lesen Eigenschaften aus.
- Setter verändern Eigenschaften.
- private set erlaubt Änderungen innerhalb der Klasse.
- init ermöglicht Zuweisungen bei der Initialisierung.
- readonly verhindert die spätere Neuzuweisung eines Feldes.
- Methoden können fachliche Regeln zentral umsetzen.
- Konstruktoren verhindern ungültige Ausgangszustände.
- Unit-Tests können die Einhaltung fachlicher Regeln prüfen.
- Datenkapselung verbessert die Wartbarkeit einer Anwendung.

## Lernstand

In meinen bisherigen objektorientierten
Praxisprojekten habe ich Datenkapselung
insbesondere bei folgenden Aufgaben eingesetzt:

- Verwaltung von Artikelinformationen
- Kontrolle von Lagerbeständen
- Verwaltung von Warenkorbpositionen
- Initialisierung von Teilnehmerobjekten
- Kontrolle der Teilnehmerpositionen
- Verwaltung interner Collections
- Validierung von Konstruktorargumenten

Weiterführende Konzepte wie init,
schreibgeschützte Collections und zusätzliche
objektorientierte Unit-Tests bilden mögliche
Erweiterungen meiner bisherigen Projekte.

---

[Zurück zur Übersicht](../README.md)
