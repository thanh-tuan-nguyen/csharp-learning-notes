
# Methoden in C#

Methoden sind eigenständige Codeabschnitte,
die eine bestimmte Aufgabe ausführen.

Sie ermöglichen es, Programme übersichtlich
zu strukturieren und vorhandenen Code
wiederzuverwenden.

## Aufbau einer Methode

Eine Methode besteht grundsätzlich aus:

- Zugriffsmodifizierer
- Rückgabetyp
- Methodenname
- Parameterliste
- Methodenkörper

Beispiel:

```csharp
public static int Addieren(int a, int b)
{
    return a + b;
}
```

| Bestandteil | Bedeutung |
|---|---|
| public | Zugriff von außerhalb möglich |
| static | Kein Objekt zur Ausführung erforderlich |
| int | Datentyp des Rückgabewerts |
| Addieren | Name der Methode |
| int a, int b | Parameter |
| return | Gibt das Ergebnis zurück |

## Methoden ohne Rückgabewert

Eine Methode mit dem Rückgabetyp void
gibt keinen Wert zurück.

```csharp
static void Begruessen()
{
    Console.WriteLine("Hallo und willkommen!");
}
```

Aufruf:

```csharp
Begruessen();
```

Solche Methoden eignen sich beispielsweise
für Konsolenausgaben oder die Veränderung
von Objekteigenschaften.

## Methoden mit Rückgabewert

Eine Methode kann ein berechnetes Ergebnis
an den Aufrufer zurückgeben.

```csharp
static int Addieren(int a, int b)
{
    return a + b;
}
```

Aufruf:

```csharp
int ergebnis = Addieren(10, 5);

Console.WriteLine(ergebnis);
```

Ausgabe:

```text
15
```

Der Rückgabewert muss zum angegebenen
Rückgabetyp der Methode passen.

## Parameter und Argumente

Parameter werden in der Methodendeklaration
definiert.

```csharp
static int Multiplizieren(int a, int b)
{
    return a * b;
}
```

Die beim Aufruf übergebenen Werte
werden als Argumente bezeichnet.

```csharp
int ergebnis = Multiplizieren(4, 5);
```

In diesem Beispiel:

- Parameter: a und b
- Argumente: 4 und 5
- Rückgabewert: 20

## Methoden mit booleschem Rückgabewert

Methoden können auch einen Wahrheitswert
zurückgeben.

```csharp
static bool IstVolljaehrig(int alter)
{
    return alter >= 18;
}
```

Aufruf:

```csharp
if (IstVolljaehrig(20))
{
    Console.WriteLine("Volljährig");
}
else
{
    Console.WriteLine("Minderjährig");
}
```

Boolesche Rückgabewerte eignen sich besonders
für Prüfungen und Datenvalidierungen.

## Vorzeitiger Methodenabbruch

Mit return kann eine Methode vorzeitig
beendet werden.

```csharp
static bool IstPositiveZahl(int zahl)
{
    if (zahl <= 0)
    {
        return false;
    }

    return true;
}
```

Auch void-Methoden können mit return
vorzeitig beendet werden.

```csharp
static void ZahlAnzeigen(int zahl)
{
    if (zahl < 0)
    {
        Console.WriteLine("Ungültige Zahl.");
        return;
    }

    Console.WriteLine(zahl);
}
```

## Lokale Variablen und Gültigkeitsbereich

Variablen, die innerhalb einer Methode
deklariert werden, sind außerhalb dieser
Methode nicht direkt verfügbar.

```csharp
static int Berechnen()
{
    int ergebnis = 10 + 5;

    return ergebnis;
}
```

Die lokale Variable ergebnis existiert
innerhalb ihres Gültigkeitsbereichs.

Außerhalb der Methode kann der Rückgabewert
weiterverarbeitet werden.

```csharp
int wert = Berechnen();

Console.WriteLine(wert);
```

## Statische Methoden

Statische Methoden können aufgerufen werden,
ohne vorher ein Objekt der Klasse zu erstellen.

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
int ergebnis = Rechner.Addieren(10, 5);
```

Statische Methoden eignen sich beispielsweise
für mathematische Berechnungen und Hilfsfunktionen,
die keinen eigenen Objektzustand benötigen.

## Instanzmethoden

Instanzmethoden werden über ein konkretes
Objekt aufgerufen.

Sie können auf die Eigenschaften und Felder
dieses Objekts zugreifen.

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
mario.Bewegen(3);

Console.WriteLine(mario.Position);
```

Ausgabe:

```text
8
```

Die Methode verändert den Zustand
des jeweiligen Teilnehmerobjekts.

## Praktisches Beispiel: Primzahlen

Eine Primzahl ist eine natürliche Zahl größer
als 1, die ausschließlich durch 1 und sich
selbst teilbar ist.

```csharp
static bool IstPrimzahl(int zahl)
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

Der Modulo-Operator (%) ermittelt den Rest
einer Division.

Ist der Rest 0, ist die Zahl ohne Rest teilbar.

Beispiel:

```csharp
Console.WriteLine(IstPrimzahl(7));
Console.WriteLine(IstPrimzahl(10));
```

Ausgabe:

```text
True
False
```

Es genügt, mögliche Teiler bis zur
Quadratwurzel der Zahl zu überprüfen.

## Praktisches Beispiel: Durchschnitt berechnen

```csharp
static double BerechneDurchschnitt(double[] zahlen)
{
    if (zahlen.Length == 0)
    {
        throw new ArgumentException(
            "Das Array darf nicht leer sein.");
    }

    double summe = 0;

    foreach (double zahl in zahlen)
    {
        summe += zahl;
    }

    return summe / zahlen.Length;
}
```

Aufruf:

```csharp
double[] temperaturen = { 20.0, 25.0, 30.0 };

double durchschnitt =
    BerechneDurchschnitt(temperaturen);

Console.WriteLine(durchschnitt);
```

Ausgabe:

```text
25
```

Diese Methode verbindet Arrays, Schleifen,
Datenvalidierung und Rückgabewerte.

## Praktisches Beispiel: Schaltjahr

Ein Jahr ist ein Schaltjahr, wenn es durch
4 teilbar ist.

Ist es zusätzlich durch 100 teilbar,
muss es auch durch 400 teilbar sein.

```csharp
static bool IstSchaltjahr(int jahr)
{
    return jahr % 400 == 0 ||
        (jahr % 4 == 0 && jahr % 100 != 0);
}
```

Beispiel:

| Jahr | Schaltjahr |
|---|---|
| 2024 | Ja |
| 2026 | Nein |
| 1900 | Nein |
| 2000 | Ja |

## Praktisches Beispiel: Maximum bestimmen

```csharp
static int FindeMaximum(int[] zahlen)
{
    if (zahlen.Length == 0)
    {
        throw new ArgumentException(
            "Das Array darf nicht leer sein.");
    }

    int maximum = zahlen[0];

    foreach (int zahl in zahlen)
    {
        if (zahl > maximum)
        {
            maximum = zahl;
        }
    }

    return maximum;
}
```

Aufruf:

```csharp
int[] zahlen = { 12, 45, 8, 92, 31 };

Console.WriteLine(FindeMaximum(zahlen));
```

Ausgabe:

```text
92
```

Dieses Prinzip wird auch in meiner
Temperaturüberwachung und Rennsimulation
zur Ermittlung des höchsten Werts verwendet.

## Praktisches Beispiel: Shop-Anwendung

In meiner Shop-Anwendung werden Methoden
zur Verwaltung des Lagerbestands eingesetzt.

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

Die Methode übernimmt mehrere Aufgaben:

1. Überprüfung der gewünschten Menge.
2. Überprüfung des verfügbaren Lagerbestands.
3. Reduzierung des Lagerbestands.
4. Rückmeldung über den Erfolg.

Der Aufrufer kann anschließend auf das
Ergebnis reagieren.

```csharp
if (artikel.BestandReduzieren(3))
{
    Console.WriteLine("Bestand wurde reduziert.");
}
else
{
    Console.WriteLine("Nicht genügend Ware vorhanden.");
}
```

## Methoden sinnvoll strukturieren

Eine Methode sollte möglichst eine klar
definierte Aufgabe übernehmen.

In meiner Shop-Anwendung wurden deshalb
verschiedene Methoden erstellt:

- ArtikelHinzufuegen()
- ArtikelEntfernen()
- ArtikelSuchen()
- BerechneGesamtpreis()
- BerechneGesamtnettopreis()
- EinkaufswagenLeeren()

Dadurch bleibt das Hauptprogramm übersichtlich,
während die eigentliche Programmlogik
in den jeweiligen Methoden umgesetzt wird.

## Vorteile von Methoden

- Wiederverwendbarkeit
- Bessere Lesbarkeit
- Weniger doppelter Quellcode
- Einfachere Fehlersuche
- Einfachere Wartung
- Gezieltes Testen einzelner Funktionen
- Aufteilung komplexer Aufgaben

## Häufige Fehler

- Falschen Rückgabetyp verwenden.
- Einen notwendigen return-Wert vergessen.
- Parameter in falscher Reihenfolge übergeben.
- Statische Methoden und Instanzmethoden verwechseln.
- Außerhalb des Gültigkeitsbereichs auf lokale
  Variablen zugreifen.
- Zu viele Verantwortlichkeiten in einer
  einzigen Methode zusammenfassen.

## Merksätze

- Methoden kapseln wiederverwendbaren Code.
- void bedeutet, dass kein Wert zurückgegeben wird.
- Parameter ermöglichen die Übergabe von Daten.
- Argumente sind die beim Aufruf übergebenen Werte.
- return beendet eine Methode.
- Statische Methoden benötigen keine Objektinstanz.
- Instanzmethoden können den Objektzustand verändern.
- Kleine, klar definierte Methoden erleichtern
  die Wartung und das Testen eines Programms.

---

[Zurück zur Übersicht](../README.md)
