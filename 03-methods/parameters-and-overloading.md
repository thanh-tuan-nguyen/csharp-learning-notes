
# Parameterübergabe und Methodenüberladung in C#

Methoden können unterschiedliche Daten entgegennehmen,
verarbeiten und Ergebnisse zurückgeben.

C# bietet dafür verschiedene Möglichkeiten der
Parameterübergabe und Methodenüberladung.

## Parameterübergabe als Wert (Call by Value)

Standardmäßig werden Argumente in C# als Wert
übergeben.

Bei einem Werttyp wie int erhält die Methode
eine Kopie des ursprünglichen Werts.

```csharp
static void Erhoehen(int zahl)
{
    zahl += 10;
}

int wert = 5;

Erhoehen(wert);

Console.WriteLine(wert);
```

Ausgabe:

```text
5
```

Die Methode verändert nur ihre lokale Kopie.
Die ursprüngliche Variable bleibt unverändert.

## Parameterübergabe mit ref

Mit ref kann eine Methode direkt auf die
übergebene Variable zugreifen und diese verändern.

```csharp
static void Erhoehen(ref int zahl)
{
    zahl += 10;
}

int wert = 5;

Erhoehen(ref wert);

Console.WriteLine(wert);
```

Ausgabe:

```text
15
```

Die Variable muss vor der Übergabe mit ref
bereits initialisiert worden sein.

Das Schlüsselwort ref muss sowohl in der
Methodendeklaration als auch beim Methodenaufruf
angegeben werden.

## Parameterübergabe mit out

Mit out kann eine Methode einen zusätzlichen
Wert an den Aufrufer übergeben.

```csharp
static void Berechnen(int a, int b,
                      out int summe,
                      out int produkt)
{
    summe = a + b;
    produkt = a * b;
}

Berechnen(5, 3, out int summe, out int produkt);

Console.WriteLine(summe);
Console.WriteLine(produkt);
```

Ausgabe:

```text
8
15
```

Im Gegensatz zu ref muss eine Variable vor
der Übergabe mit out nicht initialisiert werden.

Die Methode muss dem out-Parameter jedoch
vor ihrer regulären Beendigung einen Wert zuweisen.

## Praktisches Beispiel: TryParse

In meiner Shop-Anwendung wird out zusammen
mit TryParse verwendet.

```csharp
Console.Write("Gewünschte Menge: ");

if (int.TryParse(Console.ReadLine(), out int menge))
{
    Console.WriteLine($"Menge: {menge}");
}
else
{
    Console.WriteLine("Ungültige Eingabe.");
}
```

TryParse liefert zwei Informationen:

- Den booleschen Rückgabewert für den Erfolg.
- Die umgewandelte Zahl über den out-Parameter.

Dadurch können ungültige Benutzereingaben
kontrolliert verarbeitet werden.

## Parameterübergabe mit in

Mit in wird eine Variable per Referenz
übergeben, ohne dass die Methode den
Parameter neu zuweisen darf.

```csharp
static void Anzeigen(in int zahl)
{
    Console.WriteLine(zahl);
}

int wert = 42;

Anzeigen(in wert);
```

Eine direkte Veränderung des Parameters
innerhalb der Methode ist nicht erlaubt.

## Vergleich der Parameterübergaben

| Parameter | Vorher initialisieren | Neuzuweisung in Methode |
|---|---|---|
| Standard | Ja | Nur lokale Parameterkopie |
| ref | Ja | Ja, auch beim Aufrufer |
| out | Nein | Wertzuweisung erforderlich |
| in | Ja | Nein |

## Werttypen und Referenztypen

Bei Werttypen wird standardmäßig der
eigentliche Wert kopiert.

Beispiele für Werttypen:

- int
- double
- decimal
- bool
- char

Bei Referenztypen wird standardmäßig eine
Kopie der Referenz auf das Objekt übergeben.

Beispiele für Referenztypen:

- Klassen
- Arrays
- List
- Dictionary
- string

Dadurch kann eine Methode unter bestimmten
Voraussetzungen den Zustand eines übergebenen
Objekts verändern, ohne ref zu verwenden.

```csharp
public class Teilnehmer
{
    public int Position { get; set; }
}
```

```csharp
static void Bewegen(Teilnehmer teilnehmer)
{
    teilnehmer.Position += 10;
}

Teilnehmer mario = new Teilnehmer();

Bewegen(mario);

Console.WriteLine(mario.Position);
```

Ausgabe:

```text
10
```

Die Methode arbeitet mit demselben Objekt.

Würde die Methode ihrer lokalen Referenz
ein neues Objekt zuweisen, würde dadurch
die ursprüngliche Referenz beim Aufrufer
nicht verändert.

Dieses Prinzip wird auch in meiner
objektorientierten Shop-Anwendung verwendet.

## Optionale Parameter

Parameter können einen Standardwert besitzen.

Wird beim Methodenaufruf kein entsprechendes
Argument übergeben, verwendet C# diesen Wert.

```csharp
static void Begruessen(string name = "Gast")
{
    Console.WriteLine($"Hallo, {name}!");
}

Begruessen();
Begruessen("Mario");
```

Ausgabe:

```text
Hallo, Gast!
Hallo, Mario!
```

Optionale Parameter müssen nach den
erforderlichen Parametern definiert werden.

## Benannte Argumente

Argumente können beim Methodenaufruf
über ihren Parameternamen angegeben werden.

```csharp
static decimal BerechnePreis(decimal preis, int menge)
{
    return preis * menge;
}

decimal gesamtpreis = BerechnePreis(
    menge: 3,
    preis: 4.99m);
```

Benannte Argumente können die Lesbarkeit
verbessern und verdeutlichen, welche Bedeutung
die übergebenen Werte besitzen.

## Variable Anzahl von Argumenten mit params

Mit params kann eine Methode eine variable
Anzahl von Argumenten entgegennehmen.

```csharp
static int Addieren(params int[] zahlen)
{
    int summe = 0;

    foreach (int zahl in zahlen)
    {
        summe += zahl;
    }

    return summe;
}

Console.WriteLine(Addieren(2, 3));
Console.WriteLine(Addieren(2, 3, 4, 5));
```

Ausgabe:

```text
5
14
```

Ein params-Parameter muss an letzter Stelle
der Parameterliste stehen.

## Methodenüberladung (Method Overloading)

Bei der Methodenüberladung existieren mehrere
Methoden mit demselben Namen, aber unterschiedlichen
Parameterlisten.

Dadurch können ähnliche Aufgaben unter
demselben Methodennamen zusammengefasst werden.

## Überladung anhand der Parameteranzahl

```csharp
static int Addieren(int a, int b)
{
    return a + b;
}

static int Addieren(int a, int b, int c)
{
    return a + b + c;
}
```

Aufruf:

```csharp
Console.WriteLine(Addieren(5, 3));
Console.WriteLine(Addieren(5, 3, 2));
```

Ausgabe:

```text
8
10
```

Der Compiler entscheidet anhand der
übergebenen Argumente, welche Methode
aufgerufen wird.

## Überladung anhand der Datentypen

```csharp
static int Addieren(int a, int b)
{
    return a + b;
}

static double Addieren(double a, double b)
{
    return a + b;
}

static decimal Addieren(decimal a, decimal b)
{
    return a + b;
}
```

Aufruf:

```csharp
Console.WriteLine(Addieren(5, 3));
Console.WriteLine(Addieren(2.5, 3.7));
Console.WriteLine(Addieren(4.99m, 1.49m));
```

Ausgabe bei deutschen Spracheinstellungen:

```text
8
6,2
6,48
```

Je nach Datentyp wird die passende
Methodenüberladung ausgewählt.

## Vollständiges Beispiel: Rechner

```csharp
public static class Rechner
{
    public static int Addieren(int a, int b)
    {
        return a + b;
    }

    public static int Addieren(int a, int b, int c)
    {
        return a + b + c;
    }

    public static double Addieren(double a, double b)
    {
        return a + b;
    }

    public static decimal Addieren(decimal a, decimal b)
    {
        return a + b;
    }
}
```

Aufruf in der Program.cs:

```csharp
Console.WriteLine(Rechner.Addieren(10, 5));
Console.WriteLine(Rechner.Addieren(10, 5, 3));
Console.WriteLine(Rechner.Addieren(2.5, 4.5));
Console.WriteLine(Rechner.Addieren(4.99m, 1.49m));
```

## Methodensignatur

Für die Methodenüberladung sind insbesondere
folgende Bestandteile relevant:

- Methodenname
- Anzahl der Parameter
- Datentypen der Parameter
- Reihenfolge der Parametertypen
- Art der Parameterübergabe

Der Rückgabetyp allein reicht nicht aus,
um eine Methode zu überladen.

Folgendes Beispiel ist deshalb ungültig:

```csharp
static int Berechnen(int zahl)
{
    return zahl;
}

static double Berechnen(int zahl)
{
    return zahl;
}
```

Beide Methoden besitzen dieselbe Parameterliste.
Der unterschiedliche Rückgabetyp genügt nicht.

Auch ref, out und in dürfen nicht allein
zur Unterscheidung voneinander verwendet werden.

## Methodenüberladung und Polymorphismus

Methodenüberladung wird auch als statischer
Polymorphismus bezeichnet.

Die passende Überladung wird bei gewöhnlichen,
statisch typisierten Aufrufen bereits zur
Kompilierzeit bestimmt.

Davon zu unterscheiden ist die Methodenüberschreibung
(Method Overriding), bei der eine abgeleitete Klasse
eine geerbte virtuelle Methode neu implementiert.

## Praktisches Beispiel: Einkaufswagen

Die Methode zum Hinzufügen eines Artikels
könnte durch Methodenüberladung erweitert werden.

```csharp
public bool ArtikelHinzufuegen(Artikel artikel)
{
    return ArtikelHinzufuegen(artikel, 1);
}
```

Die vorhandene Methode übernimmt weiterhin
die eigentliche Verarbeitung:

```csharp
public bool ArtikelHinzufuegen(
    Artikel artikel, int menge)
{
    if (artikel == null || menge <= 0)
    {
        return false;
    }

    if (!artikel.BestandReduzieren(menge))
    {
        return false;
    }

    WarenkorbPosition? position =
        ArtikelSuchen(artikel.Artikelnummer);

    if (position != null)
    {
        position.MengeErhoehen(menge);
    }
    else
    {
        positionen.Add(
            new WarenkorbPosition(artikel, menge));
    }

    return true;
}
```

Damit wären unterschiedliche Aufrufe möglich:

```csharp
wagen.ArtikelHinzufuegen(reis);
wagen.ArtikelHinzufuegen(reis, 3);
```

Der erste Aufruf fügt einen Artikel hinzu.
Der zweite Aufruf fügt drei Artikel hinzu,
sofern genügend Lagerbestand vorhanden ist.

Die erste Methode verwendet intern die zweite.
Dadurch wird doppelter Quellcode vermieden.

Dieses Beispiel stellt eine mögliche Erweiterung
meiner bisherigen Shop-Anwendung dar.

## Häufige Fehler

- ref beim Methodenaufruf vergessen.
- Einen out-Parameter nicht zuweisen.
- Werttypen und Referenztypen verwechseln.
- Methoden ausschließlich anhand des
  Rückgabetyps überladen.
- Optionale Parameter falsch anordnen.
- Mehrdeutige Methodenüberladungen erstellen.
- Unnötig Programmlogik in mehreren
  Überladungen wiederholen.

## Merksätze

- Standardmäßig werden Argumente als Wert übergeben.
- ref ermöglicht den Zugriff auf die Variable
  des Aufrufers.
- out ermöglicht zusätzliche Ausgabewerte.
- in verhindert die Neuzuweisung des Parameters.
- Optionale Parameter besitzen Standardwerte.
- params ermöglicht eine variable Argumentanzahl.
- Methodenüberladung verwendet denselben
  Methodennamen mit unterschiedlichen Parameterlisten.
- Der Rückgabetyp allein genügt nicht zur Überladung.
- Methodenüberladung verbessert bei sinnvoller
  Verwendung die Lesbarkeit und Wiederverwendbarkeit.

---

[Zurück zur Übersicht](../README.md)
