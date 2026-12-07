
# Klassen und Objekte in C#

Die objektorientierte Programmierung (OOP) ist
ein Programmierparadigma, bei dem Daten und
zugehörige Funktionen in Objekten organisiert
werden.

Dadurch lassen sich komplexe Programme in
übersichtliche und wiederverwendbare
Bestandteile aufteilen.

## Grundlagen der objektorientierten Programmierung

Die vier grundlegenden Prinzipien der OOP sind:

| Prinzip | Beschreibung |
|---|---|
| Kapselung | Schutz und kontrollierter Zugriff auf Daten |
| Abstraktion | Konzentration auf wesentliche Eigenschaften und Funktionen |
| Vererbung | Übernahme von Eigenschaften und Methoden einer Basisklasse |
| Polymorphismus | Unterschiedliches Verhalten über eine gemeinsame Schnittstelle |

In meinen bisherigen Praxisprojekten habe ich
insbesondere Klassen, Objekte, Konstruktoren,
Datenkapselung und Klassenbeziehungen verwendet.

## Was ist eine Klasse?

Eine Klasse ist ein Bauplan für Objekte.

Sie definiert, welche Eigenschaften und
Methoden ein Objekt besitzt.

```csharp
public class Teilnehmer
{
    public string Name { get; set; } = "";
    public int Position { get; set; }

    public void Bewegen(int schritte)
    {
        Position += schritte;
    }
}
```

Diese Klasse beschreibt einen Teilnehmer
eines Wettrennens.

Sie besitzt zwei Eigenschaften:

- Name
- Position

Zusätzlich besitzt sie die Methode Bewegen.

## Was ist ein Objekt?

Ein Objekt ist eine konkrete Instanz
einer Klasse.

Mit dem Schlüsselwort new wird ein
neues Objekt erstellt.

```csharp
Teilnehmer mario = new Teilnehmer();

mario.Name = "Mario";
mario.Position = 0;
```

Die Klasse beschreibt den allgemeinen Aufbau.

Das Objekt enthält die konkreten Daten.

## Mehrere Objekte einer Klasse

Aus einer Klasse können mehrere
unabhängige Objekte erstellt werden.

```csharp
Teilnehmer mario = new Teilnehmer();
mario.Name = "Mario";

Teilnehmer luigi = new Teilnehmer();
luigi.Name = "Luigi";

mario.Bewegen(10);
luigi.Bewegen(5);

Console.WriteLine(mario.Position);
Console.WriteLine(luigi.Position);
```

Ausgabe:

```text
10
5
```

Beide Objekte basieren auf derselben Klasse,
besitzen jedoch einen eigenen Zustand.

## Klasse und Objekt im Vergleich

| Klasse | Objekt |
|---|---|
| Bauplan | Konkrete Instanz |
| Definiert Eigenschaften | Enthält konkrete Werte |
| Definiert Methoden | Kann Methoden ausführen |
| Teilnehmer | Mario oder Luigi |
| Artikel | Jasminreis oder Sojasauce |

## Eigenschaften (Properties)

Eigenschaften ermöglichen den Zugriff
auf Informationen eines Objekts.

```csharp
public string Name { get; set; } = "";
public int Position { get; private set; }
```

get ermöglicht das Auslesen einer Eigenschaft.

set ermöglicht das Verändern einer Eigenschaft.

Mit private set kann eine Eigenschaft nur
innerhalb der eigenen Klasse verändert werden.

Dieses Prinzip wird als Datenkapselung
bezeichnet.

## Felder (Fields)

Felder speichern Daten innerhalb
einer Klasse.

```csharp
public class Rennen
{
    private int streckenlaenge = 100;

    private readonly List<Teilnehmer> teilnehmerListe =
        new List<Teilnehmer>();
}
```

Die Felder gehören zum jeweiligen Rennobjekt.

Durch private können sie nur innerhalb
der Klasse direkt verwendet werden.

readonly verhindert, dass der Listenreferenz
nach der Initialisierung und Konstruktion
eine andere Liste zugewiesen wird.

Die enthaltenen Listenelemente können
weiterhin hinzugefügt oder entfernt werden.

## Methoden innerhalb einer Klasse

Methoden beschreiben das Verhalten
eines Objekts.

```csharp
public class Teilnehmer
{
    public int Position { get; private set; }

    public void Bewegen(int schritte)
    {
        Position += schritte;
    }
}
```

Aufruf:

```csharp
Teilnehmer mario = new Teilnehmer();

mario.Bewegen(5);
mario.Bewegen(8);

Console.WriteLine(mario.Position);
```

Ausgabe:

```text
13
```

Die Methode verändert den Zustand
des jeweiligen Objekts.

## Konstruktoren

Ein Konstruktor wird bei der Erstellung
eines Objekts ausgeführt.

Er dient zur Initialisierung der
Objekteigenschaften.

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

Objekterstellung:

```csharp
Teilnehmer mario = new Teilnehmer("Mario");
Teilnehmer luigi = new Teilnehmer("Luigi");
```

Durch den Konstruktor erhalten beide
Objekte direkt einen Namen und eine
festgelegte Startposition.

## Objektreferenzen

Klassen sind in C# Referenztypen.

Eine Variable vom Typ einer Klasse
enthält eine Referenz auf ein Objekt.

```csharp
Teilnehmer mario = new Teilnehmer("Mario");

Teilnehmer andererTeilnehmer = mario;
```

Hier wird kein neues Teilnehmerobjekt
erstellt.

Beide Variablen verweisen auf dasselbe
Objekt.

Bei veränderbaren Objekten können sich
Änderungen deshalb über beide Referenzen
bemerkbar machen.

## Objekte in Collections speichern

Eigene Klassen können innerhalb von
Listen gespeichert werden.

```csharp
List<Teilnehmer> teilnehmerListe =
    new List<Teilnehmer>();

teilnehmerListe.Add(new Teilnehmer("Mario"));
teilnehmerListe.Add(new Teilnehmer("Luigi"));
teilnehmerListe.Add(new Teilnehmer("Yoshi"));
teilnehmerListe.Add(new Teilnehmer("Bowser"));

foreach (Teilnehmer teilnehmer in teilnehmerListe)
{
    Console.WriteLine(teilnehmer.Name);
}
```

Dieses Prinzip verwende ich in meiner
Rennsimulation zur Teilnehmerverwaltung.

## Klassenbeziehungen

Objekte können miteinander verbunden werden.

Eine Klasse kann beispielsweise ein Objekt
einer anderen Klasse als Eigenschaft besitzen.

### Beispiel: Kategorie und Artikel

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
        Name = name;
        Mehrwertsteuersatz = mehrwertsteuersatz;
    }
}
```

```csharp
public class Artikel
{
    public string Produktname { get; private set; }
    public decimal Preis { get; private set; }
    public Kategorie Kategorie { get; private set; }

    public Artikel(
        string produktname,
        decimal preis,
        Kategorie kategorie)
    {
        Produktname = produktname;
        Preis = preis;
        Kategorie = kategorie;
    }

    public decimal BerechneNettopreis()
    {
        return Preis /
            (1 + Kategorie.Mehrwertsteuersatz / 100);
    }
}
```

### Objekte miteinander verbinden

```csharp
Kategorie lebensmittel =
    new Kategorie("Lebensmittel", 7m);

Artikel reis =
    new Artikel("Jasminreis", 4.99m, lebensmittel);

Artikel nudeln =
    new Artikel("Instantnudeln", 1.49m, lebensmittel);
```

Beide Artikel verwenden dasselbe
Kategorieobjekt.

Dadurch müssen die Kategorieinformationen
nicht für jeden Artikel erneut erstellt
werden.

## Assoziation

Eine Assoziation beschreibt eine Beziehung
zwischen zwei Klassen beziehungsweise
ihren Objekten.

Beispiel:

Ein Artikel gehört zu einer Kategorie.

```mermaid
classDiagram
    Artikel --> Kategorie
```

Der Artikel kann über seine Kategorie
auf den zugehörigen Mehrwertsteuersatz
zugreifen.

## Aggregation

Eine Aggregation beschreibt eine
Ganzes-Teil-Beziehung, bei der die
enthaltenen Objekte auch unabhängig
existieren können.

Beispiel:

Ein Rennen verwaltet mehrere Teilnehmer.

```mermaid
classDiagram
    Rennen o-- Teilnehmer
```

Die Teilnehmer können unabhängig vom
Rennen erstellt werden.

Anschließend werden ihre Referenzen
in der Teilnehmerliste gespeichert.

## Komposition

Eine Komposition beschreibt eine
stärkere Ganzes-Teil-Beziehung.

Die enthaltenen Bestandteile gehören
fachlich zum übergeordneten Objekt und
sind in ihrem Lebenszyklus davon abhängig.

Ein Beispiel aus meiner Shop-Anwendung
ist die Beziehung zwischen Einkaufswagen
und Warenkorbposition.

```mermaid
classDiagram
    Einkaufswagen *-- WarenkorbPosition
    WarenkorbPosition --> Artikel
```

Die Warenkorbposition entsteht innerhalb
der Einkaufswagenverwaltung.

Der eigentliche Artikel existiert
unabhängig davon weiterhin im Warenangebot.

## Praktisches Projekt: Shop-Anwendung

Meine Shop-Anwendung besteht aus
mehreren miteinander verbundenen Klassen.

| Klasse | Verantwortung |
|---|---|
| Artikel | Produktinformationen und Lagerbestand |
| Kategorie | Kategorien und Mehrwertsteuersätze |
| Warenangebot | Verwaltung angebotener Artikel |
| WarenkorbPosition | Artikel und ausgewählte Menge |
| Einkaufswagen | Verwaltung des Einkaufs |
| Rabattberechnung | Berechnung des rabattierten Endpreises |

### Vereinfachtes Klassendiagramm

```mermaid
classDiagram
    class Artikel {
        +string Produktname
        +decimal Preis
        +string Artikelnummer
        +int Lagerbestand
        +BestandReduzieren()
        +BestandErhoehen()
        +BerechneNettopreis()
    }

    class Kategorie {
        +string Name
        +decimal Mehrwertsteuersatz
    }

    class Warenangebot {
        -List~Artikel~ sortiment
        +ArtikelHinzufuegen()
        +ArtikelSuchen()
        +SortimentAnzeigen()
    }

    class WarenkorbPosition {
        +Artikel Artikel
        +int Menge
        +MengeErhoehen()
        +MengeReduzieren()
        +BerechnePositionspreis()
    }

    class Einkaufswagen {
        -List~WarenkorbPosition~ positionen
        +ArtikelHinzufuegen()
        +ArtikelEntfernen()
        +BerechneGesamtpreis()
    }

    class Rabattberechnung {
        +BerechneEndpreis()
    }

    Artikel --> Kategorie
    Warenangebot o-- Artikel
    Einkaufswagen *-- WarenkorbPosition
    WarenkorbPosition --> Artikel
```

Die Rabattberechnung ist eine eigenständige
statische Hilfsklasse und wird beim
Kaufabschluss im Hauptprogramm aufgerufen.

## Ablauf beim Hinzufügen eines Artikels

1. Der Benutzer gibt eine Artikelnummer ein.
2. Das Warenangebot sucht den Artikel.
3. Der Einkaufswagen überprüft die gewünschte Menge.
4. Der Artikel überprüft seinen Lagerbestand.
5. Der verfügbare Bestand wird reduziert.
6. Eine Warenkorbposition wird erstellt
   oder eine vorhandene Menge erhöht.
7. Das Hauptprogramm gibt eine Bestätigung aus.

Dadurch werden unterschiedliche Aufgaben
auf die zuständigen Klassen verteilt.

## Praktisches Projekt: Wettrennen

Meine Rennsimulation verwendet zwei
zentrale Klassen.

| Klasse | Verantwortung |
|---|---|
| Teilnehmer | Name, Position und Bewegung |
| Rennen | Teilnehmerverwaltung und Gewinnerermittlung |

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
        int schritte = zufall.Next(1, 11);

        Position += schritte;
    }
}
```

Jeder Teilnehmer besitzt einen eigenen
Namen und eine eigene Position.

Die Bewegungsmethode erhöht die Position
um eine zufällige Anzahl an Metern.

### Klassendiagramm

```mermaid
classDiagram
    class Teilnehmer {
        +string Name
        +int Position
        +Bewegen(Random zufall)
    }

    class Rennen {
        -List~Teilnehmer~ teilnehmerListe
        -Random zufall
        -int streckenlaenge
        +TeilnehmerHinzufuegen()
        +Starten()
    }

    Rennen "1" o-- "0..*" Teilnehmer
```

### Program.cs

```csharp
Rennen rennen = new Rennen(100);

Teilnehmer mario = new Teilnehmer("Mario");
Teilnehmer luigi = new Teilnehmer("Luigi");
Teilnehmer yoshi = new Teilnehmer("Yoshi");
Teilnehmer bowser = new Teilnehmer("Bowser");

rennen.TeilnehmerHinzufuegen(mario);
rennen.TeilnehmerHinzufuegen(luigi);
rennen.TeilnehmerHinzufuegen(yoshi);
rennen.TeilnehmerHinzufuegen(bowser);

rennen.Starten();
```

Das Hauptprogramm erstellt die notwendigen
Objekte und startet das Rennen.

Die eigentliche Rennlogik befindet sich
in der Klasse Rennen.

## Statische Klassen

Eine statische Klasse kann nicht
instanziiert werden.

Sie eignet sich beispielsweise für
zustandslose Hilfsfunktionen.

```csharp
public static class Rechner
{
    public static int Addieren(int a, int b)
    {
        return a + b;
    }
}
```

Aufruf:

```csharp
int ergebnis = Rechner.Addieren(5, 3);
```

In meiner Shop-Anwendung verwende ich
eine statische Klasse für die Rabattberechnung.

```csharp
decimal endpreis =
    Rabattberechnung.BerechneEndpreis(250m, true);
```

Für diese Berechnung wird kein eigenes
Rabattobjekt benötigt.

## Klassen sinnvoll planen

Vor der Implementierung einer Anwendung
können folgende Fragen helfen:

1. Welche Objekte existieren?
2. Welche Eigenschaften besitzen diese?
3. Welche Aufgaben müssen sie übernehmen?
4. Welche Methoden werden benötigt?
5. Welche Klassen müssen zusammenarbeiten?
6. Welche Daten müssen geschützt werden?
7. Welche Eingaben müssen validiert werden?

Bei meiner Rennsimulation ergaben sich
dadurch die Klassen Teilnehmer und Rennen.

Bei der Shop-Anwendung wurden aufgrund
der umfangreicheren Anforderungen
weitere Klassen benötigt.

## Verantwortlichkeiten einer Klasse

Eine Klasse sollte möglichst eine
klar definierte Verantwortung besitzen.

Beispielsweise sollte ein Artikel
seinen eigenen Lagerbestand verwalten.

Der Einkaufswagen sollte dagegen
die ausgewählten Artikel und Mengen
verwalten.

Durch diese Trennung bleibt das
Hauptprogramm übersichtlicher.

Dieses Vorgehen orientiert sich am
Single Responsibility Principle.

## Vorteile objektorientierter Programmierung

- Übersichtliche Programmstruktur
- Wiederverwendbare Klassen
- Trennung unterschiedlicher Aufgaben
- Kontrollierter Datenzugriff
- Einfachere Erweiterbarkeit
- Einfachere Wartung
- Gezieltes Testen einzelner Komponenten
- Modellierung realer Zusammenhänge

## Häufige Fehler

- Klassen und Objekte verwechseln.
- Sämtliche Programmlogik in einer Klasse
  implementieren.
- Alle Eigenschaften öffentlich veränderbar
  machen.
- Objektreferenzen mit Objektkopien verwechseln.
- Ungültige Objekte ohne Validierung erstellen.
- Statische Methoden und Instanzmethoden
  verwechseln.
- Unnötig viele Klassen ohne klare
  Verantwortlichkeiten erstellen.

## Merksätze

- Eine Klasse ist ein Bauplan für Objekte.
- Ein Objekt ist eine Instanz einer Klasse.
- Eigenschaften beschreiben den Objektzustand.
- Methoden beschreiben das Objektverhalten.
- Konstruktoren initialisieren neue Objekte.
- new erzeugt bei Klassen eine neue Instanz.
- Klassen sind Referenztypen.
- Objekte können andere Objekte referenzieren.
- Collections können eigene Objekte speichern.
- Klassen sollten klare Verantwortlichkeiten besitzen.

## Weiterführende Lernziele

- Vererbung
- Abstrakte Klassen
- Interfaces
- Polymorphismus
- Methodenüberschreibung
- SOLID-Prinzipien
- Erweiterte objektorientierte Unit-Tests

Diese Themen bilden mögliche nächste
Entwicklungsschritte für meine bisherigen
objektorientierten Praxisprojekte.

---

[Zurück zur Übersicht](../README.md)
