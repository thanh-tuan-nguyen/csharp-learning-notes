
# Unit-Testing mit xUnit in C#

Automatisierte Softwaretests dienen dazu,
die Funktionsfähigkeit einzelner Bestandteile
eines Programms zu überprüfen.

Dadurch können Fehler frühzeitig erkannt
und Änderungen am Quellcode überprüft werden.

## Was ist ein Unit-Test?

Ein Unit-Test überprüft eine einzelne,
möglichst unabhängige Einheit eines Programms.

Dabei kann es sich beispielsweise um eine
Methode oder eine Klasse handeln.

Ein Unit-Test vergleicht das erwartete
Ergebnis mit dem tatsächlichen Ergebnis.

## Vorteile automatisierter Tests

- Frühzeitige Fehlererkennung
- Wiederholbare Überprüfung
- Verbesserung der Softwarequalität
- Einfachere Wartung
- Erkennung von Fehlern nach Codeänderungen
- Überprüfung von Grenzwerten
- Unterstützung beim Refactoring

## Testarten

| Testart | Beschreibung |
|---|---|
| Unit-Test | Überprüfung einzelner Programmeinheiten |
| Integrationstest | Zusammenspiel mehrerer Komponenten |
| Systemtest | Überprüfung des gesamten Systems |
| Abnahmetest | Überprüfung der fachlichen Anforderungen |
| Regressionstest | Überprüfung bestehender Funktionen nach Änderungen |

## Testframeworks für C#

Für C# stehen verschiedene Testframeworks
zur Verfügung.

- xUnit
- NUnit
- MSTest

Im Rahmen meiner bisherigen C#-Übungen
habe ich mich insbesondere mit xUnit beschäftigt.

## xUnit-Testprojekt erstellen

Ein neues Konsolenprojekt kann mit folgendem
Befehl erstellt werden:

```bash
dotnet new console -n Methoden
```

Anschließend wird ein separates Testprojekt
erstellt:

```bash
dotnet new xunit -n Methoden.Tests
```

Damit das Testprojekt auf die zu testenden
Klassen zugreifen kann, wird eine Projektreferenz
hinzugefügt.

```bash
dotnet add Methoden.Tests/Methoden.Tests.csproj reference Methoden/Methoden.csproj
```

Die Befehle werden aus dem gemeinsamen
übergeordneten Verzeichnis ausgeführt.

## Projektstruktur

```text
Methoden/
    Methoden.csproj
    Program.cs
    Rechner.cs

Methoden.Tests/
    Methoden.Tests.csproj
    RechnerTests.cs
```

Der eigentliche Programmcode und die Tests
werden voneinander getrennt.

## Zu testende Klasse

### Rechner.cs

```csharp
public static class Rechner
{
    public static int Addieren(int a, int b)
    {
        return a + b;
    }

    public static int Multiplizieren(int a, int b)
    {
        return a * b;
    }

    public static bool IstGerade(int zahl)
    {
        return zahl % 2 == 0;
    }
}
```

Die Klasse enthält verschiedene Methoden,
deren Ergebnisse automatisiert überprüft
werden können.

## Erster Unit-Test mit Fact

Das Attribut Fact kennzeichnet einen Test
ohne zusätzliche Testparameter.

### RechnerTests.cs

```csharp
using Xunit;

public class RechnerTests
{
    [Fact]
    public void Addieren_ZweiPositiveZahlen_GibtSummeZurueck()
    {
        int ergebnis = Rechner.Addieren(5, 3);

        Assert.Equal(8, ergebnis);
    }
}
```

Der Test überprüft, ob die Addition
von 5 und 3 tatsächlich 8 ergibt.

## Assert.Equal

Mit Assert.Equal wird das erwartete
Ergebnis mit dem tatsächlichen Ergebnis
verglichen.

```csharp
Assert.Equal(erwartet, tatsaechlich);
```

Beispiel:

```csharp
Assert.Equal(8, Rechner.Addieren(5, 3));
```

Stimmen beide Werte überein,
ist der Test erfolgreich.

Andernfalls schlägt der Test fehl.

## AAA-Prinzip

Unit-Tests können nach dem AAA-Prinzip
strukturiert werden.

AAA steht für:

- Arrange
- Act
- Assert

### Arrange

Testdaten und Ausgangsbedingungen vorbereiten.

### Act

Die zu testende Methode ausführen.

### Assert

Das tatsächliche Ergebnis überprüfen.

```csharp
[Fact]
public void Addieren_ZweiZahlen_GibtSummeZurueck()
{
    // Arrange
    int a = 5;
    int b = 3;
    int erwartet = 8;

    // Act
    int ergebnis = Rechner.Addieren(a, b);

    // Assert
    Assert.Equal(erwartet, ergebnis);
}
```

Diese Struktur verbessert die Lesbarkeit
und Nachvollziehbarkeit eines Tests.

## Theory und InlineData

Mit Theory kann dieselbe Testmethode
mit unterschiedlichen Testdaten ausgeführt
werden.

InlineData definiert die jeweiligen
Eingabewerte.

```csharp
[Theory]
[InlineData(5, 3, 8)]
[InlineData(0, 0, 0)]
[InlineData(-5, 3, -2)]
[InlineData(-5, -3, -8)]
public void Addieren_VerschiedeneZahlen_GibtSummeZurueck(
    int a, int b, int erwartet)
{
    int ergebnis = Rechner.Addieren(a, b);

    Assert.Equal(erwartet, ergebnis);
}
```

Jeder InlineData-Eintrag stellt
einen eigenen Testfall dar.

Dadurch wird vermieden, für jede
Wertekombination eine separate Testmethode
schreiben zu müssen.

## Fact und Theory im Vergleich

| Attribut | Verwendung |
|---|---|
| Fact | Einzelner Test ohne Testparameter |
| Theory | Parametrisierter Test |
| InlineData | Übergabe konkreter Testdaten |

## Wichtige Assert-Methoden

| Methode | Beschreibung |
|---|---|
| Assert.Equal() | Gleichheit überprüfen |
| Assert.NotEqual() | Ungleichheit überprüfen |
| Assert.True() | Wahrheitswert true erwarten |
| Assert.False() | Wahrheitswert false erwarten |
| Assert.Null() | Nullwert erwarten |
| Assert.NotNull() | Vorhandenen Wert erwarten |
| Assert.Empty() | Leere Collection erwarten |
| Assert.Contains() | Enthaltenes Element überprüfen |
| Assert.Single() | Genau ein Element erwarten |
| Assert.Throws() | Bestimmte Exception erwarten |

## Boolesche Ergebnisse überprüfen

```csharp
[Fact]
public void IstGerade_GeradeZahl_GibtTrueZurueck()
{
    Assert.True(Rechner.IstGerade(8));
}
```

```csharp
[Fact]
public void IstGerade_UngeradeZahl_GibtFalseZurueck()
{
    Assert.False(Rechner.IstGerade(7));
}
```

Alternativ können mehrere Testfälle
mit Theory kombiniert werden.

```csharp
[Theory]
[InlineData(0, true)]
[InlineData(2, true)]
[InlineData(7, false)]
[InlineData(-4, true)]
[InlineData(-3, false)]
public void IstGerade_PrueftTeilbarkeit(
    int zahl, bool erwartet)
{
    Assert.Equal(
        erwartet,
        Rechner.IstGerade(zahl));
}
```

## Exceptions testen

Auch das Verhalten bei ungültigen
Daten kann automatisiert überprüft werden.

### Zu testende Methode

```csharp
public static decimal BerechnePreis(
    decimal preis, int menge)
{
    if (preis < 0)
    {
        throw new ArgumentOutOfRangeException(
            nameof(preis));
    }

    if (menge <= 0)
    {
        throw new ArgumentOutOfRangeException(
            nameof(menge));
    }

    return preis * menge;
}
```

### Unit-Test

```csharp
[Fact]
public void BerechnePreis_NegativerPreis_WirftException()
{
    Assert.Throws<ArgumentOutOfRangeException>(
        () => Rechner.BerechnePreis(-5m, 2));
}
```

Der Test ist erfolgreich, wenn die
erwartete Exception ausgelöst wird.

## Lambda-Ausdrücke

Im vorherigen Beispiel wird ein
Lambda-Ausdruck verwendet.

```csharp
() => Rechner.BerechnePreis(-5m, 2)
```

Dadurch wird die Methodenausführung
an Assert.Throws übergeben.

Das Testframework kann überprüfen,
welche Exception bei der Ausführung entsteht.

## Praktisches Beispiel: Primzahlen

Die Primzahlberechnung wurde bereits
in meinen bisherigen Methodenübungen
behandelt.

### Implementierung

```csharp
public static bool IstPrimzahl(int zahl)
{
    if (zahl < 2)
    {
        return false;
    }

    for (int i = 2; i <= zahl / i; i++)
    {
        if (zahl % i == 0)
        {
            return false;
        }
    }

    return true;
}
```

### Unit-Tests

```csharp
[Theory]
[InlineData(-5, false)]
[InlineData(0, false)]
[InlineData(1, false)]
[InlineData(2, true)]
[InlineData(3, true)]
[InlineData(4, false)]
[InlineData(7, true)]
[InlineData(9, false)]
[InlineData(17, true)]
[InlineData(25, false)]
public void IstPrimzahl_PrueftVerschiedeneZahlen(
    int zahl, bool erwartet)
{
    Assert.Equal(
        erwartet,
        Rechner.IstPrimzahl(zahl));
}
```

Hier werden sowohl gültige Primzahlen
als auch negative Zahlen und Grenzfälle
überprüft.

## Praktisches Beispiel: Schaltjahr

### Implementierung

```csharp
public static bool IstSchaltjahr(int jahr)
{
    return jahr % 400 == 0 ||
        (jahr % 4 == 0 && jahr % 100 != 0);
}
```

### Unit-Tests

```csharp
[Theory]
[InlineData(2024, true)]
[InlineData(2026, false)]
[InlineData(1900, false)]
[InlineData(2000, true)]
[InlineData(2100, false)]
[InlineData(2400, true)]
public void IstSchaltjahr_PrueftJahreszahl(
    int jahr, bool erwartet)
{
    Assert.Equal(
        erwartet,
        Rechner.IstSchaltjahr(jahr));
}
```

Besonders wichtig sind Jahrhundertjahre,
da für diese eine zusätzliche Regel gilt.

## Grenzwertanalyse

Bei einer Grenzwertanalyse werden Werte
direkt unterhalb, auf und oberhalb
einer festgelegten Grenze überprüft.

In meiner Shop-Anwendung gelten
folgende Rabattgrenzen:

| Warenwert | Grundrabatt |
|---|---:|
| Unter 50 Euro | 0 % |
| Ab 50 Euro | 5 % |
| Ab 100 Euro | 10 % |
| Ab 250 Euro | 15 % |
| Ab 500 Euro | 20 % |

Eine Grenzwertanalyse für die erste
Rabattstufe umfasst beispielsweise:

| Warenwert | Erwarteter Rabatt |
|---|---:|
| 49,99 Euro | 0 % |
| 50,00 Euro | 5 % |
| 50,01 Euro | 5 % |

Dadurch lassen sich Fehler wie die
Verwendung von > statt >= erkennen.

## Praktisches Beispiel: Rabattberechnung

Folgende Tests stellen eine mögliche
Erweiterung meiner Shop-Anwendung dar.

Da decimal-Werte nicht direkt als
InlineData-Attributargumente verwendet
werden können, werden die Testwerte
hier in Cent angegeben.

```csharp
[Theory]
[InlineData(4999, false, 4999)]
[InlineData(5000, false, 4750)]
[InlineData(5001, false, 4751)]
[InlineData(10000, false, 9000)]
[InlineData(25000, false, 21250)]
[InlineData(50000, false, 40000)]
[InlineData(50000, true, 40000)]
[InlineData(25000, true, 20000)]
[InlineData(4000, true, 3800)]
public void BerechneEndpreis_PrueftRabatt(
    int warenwertCent,
    bool premiumkunde,
    int erwartetCent)
{
    // Arrange
    decimal warenwert = warenwertCent / 100m;
    decimal erwartet = erwartetCent / 100m;

    // Act
    decimal ergebnis =
        Rabattberechnung.BerechneEndpreis(
            warenwert, premiumkunde);

    // Assert
    Assert.Equal(erwartet, ergebnis);
}
```

Diese Tests überprüfen die Rabattstaffelung,
den Premiumrabatt und die Begrenzung
des Gesamtrabatts auf 20 Prozent.

## Praktisches Beispiel: Objektorientierte Tests

Auch Eigenschaften und Methoden eigener
Klassen können getestet werden.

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

### TeilnehmerTests.cs

```csharp
using Xunit;

public class TeilnehmerTests
{
    [Fact]
    public void Konstruktor_GueltigerName_StartpositionNull()
    {
        // Arrange und Act
        Teilnehmer mario = new Teilnehmer("Mario");

        // Assert
        Assert.Equal("Mario", mario.Name);
        Assert.Equal(0, mario.Position);
    }

    [Fact]
    public void Konstruktor_LeererName_WirftException()
    {
        Assert.Throws<ArgumentException>(
            () => new Teilnehmer(""));
    }

    [Fact]
    public void Bewegen_EinAufruf_PositionImGueltigenBereich()
    {
        // Arrange
        Teilnehmer mario = new Teilnehmer("Mario");
        Random zufall = new Random();

        // Act
        mario.Bewegen(zufall);

        // Assert
        Assert.InRange(mario.Position, 1, 10);
    }
}
```

Bei zufallsbasierten Methoden kann
beispielsweise überprüft werden, ob
das Ergebnis innerhalb des erlaubten
Wertebereichs liegt.

## Deterministische Tests

Ein automatisierter Test sollte möglichst
zuverlässig und wiederholbar sein.

Bei zufallsbasierten Programmen kann
ein fester Seed verwendet werden.

```csharp
Random zufall = new Random(42);
```

Dadurch kann innerhalb derselben
Implementierung eine reproduzierbare
Zufallsfolge erzeugt werden.

Für umfangreichere Tests kann der
Zufallsgenerator auch durch eine
kontrollierbare Abhängigkeit ersetzt werden.

## Mutationstests

Mutationstests überprüfen, wie gut
vorhandene Tests Fehler im Quellcode
erkennen können.

Dafür werden gezielt kleine Änderungen
am Programmcode vorgenommen.

### Ursprünglicher Code

```csharp
public static int Addieren(int a, int b)
{
    return a + b;
}
```

### Mutierter Code

```csharp
public static int Addieren(int a, int b)
{
    return a - b;
}
```

Ein geeigneter Unit-Test sollte
diesen Fehler erkennen.

```csharp
[Fact]
public void Addieren_PrueftErgebnis()
{
    Assert.Equal(8, Rechner.Addieren(5, 3));
}
```

Der Test würde nach der Mutation
fehlschlagen, da das tatsächliche
Ergebnis nun 2 statt 8 beträgt.

## Typische Mutationen

| Original | Mutation |
|---|---|
| a + b | a - b |
| a > b | a >= b |
| a == b | a != b |
| return true | return false |
| && | OR-Operator |
| i++ | i-- |

## Mutation erkannt oder nicht erkannt

Eine Mutation gilt als erkannt,
wenn mindestens ein Test fehlschlägt.

Bleiben trotz der Mutation alle Tests
erfolgreich, wird die Mutation als
überlebend bezeichnet.

Eine überlebende Mutation kann auf
fehlende Testfälle hinweisen.

Allerdings existieren auch äquivalente
Mutationen, die das beobachtbare
Programmverhalten nicht verändern.

## Testabdeckung

Die Testabdeckung beschreibt,
welche Teile des Quellcodes bei
der Testausführung durchlaufen werden.

Beispiele:

- Zeilenabdeckung
- Anweisungsabdeckung
- Zweigabdeckung

Eine hohe Testabdeckung bedeutet
nicht automatisch, dass ein Programm
fehlerfrei ist.

Entscheidend ist auch, ob sinnvolle
Ergebnisse und Grenzfälle geprüft werden.

## Tests ausführen

Alle Tests eines Testprojekts können
mit folgendem Befehl ausgeführt werden:

```bash
dotnet test Methoden.Tests/Methoden.Tests.csproj
```

Alternativ kann innerhalb des
Testprojektordners folgender Befehl
verwendet werden:

```bash
dotnet test
```

## Beispiel einer Testausgabe

```text
Bestanden: 10
Fehler: 0
Übersprungen: 0
Gesamt: 10
```

Diese Ausgabe dient als Beispiel.

Die tatsächliche Anzahl hängt von den
vorhandenen Testfällen ab.

## Aussagekräftige Testnamen

Ein Testname sollte verdeutlichen,
welche Methode geprüft wird, welche
Situation vorliegt und welches
Ergebnis erwartet wird.

Möglicher Aufbau:

```text
Methodenname_Situation_ErwartetesErgebnis
```

Beispiele:

```text
Addieren_ZweiZahlen_GibtSummeZurueck

IstPrimzahl_ZahlEins_GibtFalseZurueck

BerechnePreis_NegativerPreis_WirftException
```

Dadurch lässt sich bei einem
fehlgeschlagenen Test schneller
erkennen, welche Anforderung
nicht erfüllt wurde.

## Refactoring und Regressionstests

Refactoring bezeichnet die Verbesserung
der internen Codestruktur, ohne das
beabsichtigte Verhalten zu verändern.

Vorhandene Unit-Tests helfen dabei,
nach solchen Änderungen mögliche
Regressionen zu erkennen.

Beispielsweise kann eine umfangreiche
Methode in mehrere kleinere Methoden
aufgeteilt werden.

Die vorhandenen Tests sollten
anschließend weiterhin erfolgreich sein.

## Häufige Fehler

- Nur positive Standardfälle testen.
- Grenzwerte nicht berücksichtigen.
- Erwartete Ergebnisse falsch berechnen.
- Mehrere unabhängige Funktionen
  in einem einzigen Test prüfen.
- Tests voneinander abhängig machen.
- Zufallsbasierte Tests nicht kontrollieren.
- Fehlgeschlagene Tests ignorieren.
- Testabdeckung mit Fehlerfreiheit verwechseln.

## Merksätze

- Unit-Tests überprüfen einzelne Programmeinheiten.
- xUnit ist ein Testframework für .NET.
- Fact kennzeichnet einen einzelnen Test.
- Theory ermöglicht parametrisierte Tests.
- InlineData stellt Testdaten bereit.
- Assert überprüft erwartete Ergebnisse.
- Arrange, Act und Assert strukturieren Tests.
- Grenzwertanalysen helfen bei der Fehlererkennung.
- Mutationstests überprüfen die Aussagekraft von Tests.
- Automatisierte Tests unterstützen Refactoring
  und langfristige Softwarequalität.

## Lernstand

Im Rahmen meiner bisherigen C#-Übungen
habe ich Methoden implementiert und
automatisierte Testfälle vorbereitet.

Die Anwendung von Unit-Tests auf meine
objektorientierten Praxisprojekte stellt
einen weiteren Entwicklungsschritt dar.

---

[Zurück zur Übersicht](../README.md)
