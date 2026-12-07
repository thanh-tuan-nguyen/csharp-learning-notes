
# Typumwandlung und Casting in C#
 
Bei einer Typumwandlung wird ein Wert von einem
Datentyp in einen anderen Datentyp umgewandelt.

In C# unterscheidet man zwischen impliziter und
expliziter Typumwandlung.

## Implizite Typumwandlung

Eine implizite Typumwandlung erfolgt automatisch,
wenn C# die Umwandlung ohne explizites Casting erlaubt.

```csharp
int zahl = 10;
double kommazahl = zahl;

Console.WriteLine(kommazahl);
```

Der int-Wert wird automatisch in einen double-Wert
umgewandelt.

Weitere Beispiele:

```csharp
int zahl = 100;
long grosseZahl = zahl;

float wert = 3.14f;
double genauererWert = wert;
```

Bei bestimmten impliziten Umwandlungen, beispielsweise
von int zu float, kann dennoch Genauigkeit verloren gehen.

## Explizite Typumwandlung (Casting)

Bei einer expliziten Typumwandlung muss der
gewünschte Datentyp ausdrücklich angegeben werden.

```csharp
double kommazahl = 9.75;
int ganzzahl = (int)kommazahl;

Console.WriteLine(ganzzahl);
```

Ausgabe:

```text
9
```

Die Nachkommastellen werden abgeschnitten.
Es findet keine mathematische Rundung statt.

## Typumwandlung mit Convert

Die Convert-Klasse stellt verschiedene Methoden
zur Typumwandlung zur Verfügung.

```csharp
string eingabe = "42";
int zahl = Convert.ToInt32(eingabe);

Console.WriteLine(zahl);
```

Bei der Umwandlung von Gleitkommazahlen in Ganzzahlen
kann Convert im Gegensatz zum Casting runden.

```csharp
double zahl = 9.75;

int casting = (int)zahl;
int konvertiert = Convert.ToInt32(zahl);

Console.WriteLine(casting);
Console.WriteLine(konvertiert);
```

Ausgabe:

```text
9
10
```

## Umwandlung mit Parse

Parse wandelt eine Zeichenkette in den
gewünschten Datentyp um.

```csharp
string eingabe = "25";
int zahl = int.Parse(eingabe);

Console.WriteLine(zahl);
```

Bei einer ungültigen Eingabe kann eine
Exception ausgelöst werden.

```csharp
string eingabe = "Hallo";
int zahl = int.Parse(eingabe);
```

In diesem Beispiel entsteht eine FormatException.

## Sichere Umwandlung mit TryParse

TryParse überprüft, ob eine Typumwandlung
erfolgreich durchgeführt werden kann.

Die Methode gibt einen booleschen Wert zurück.

```csharp
Console.Write("Bitte eine Zahl eingeben: ");
string eingabe = Console.ReadLine() ?? "";

if (int.TryParse(eingabe, out int zahl))
{
    Console.WriteLine($"Eingegebene Zahl: {zahl}");
}
else
{
    Console.WriteLine("Ungültige Eingabe.");
}
```

### Bedeutung von out

Mit out kann eine Methode zusätzlich zu ihrem
eigentlichen Rückgabewert einen Wert übergeben.

```csharp
bool erfolgreich = int.TryParse("42", out int zahl);
```

Ergebnis:

- erfolgreich = true
- zahl = 42

Bei einer ungültigen Eingabe:

```csharp
bool erfolgreich = int.TryParse("Hallo", out int zahl);
```

Ergebnis:

- erfolgreich = false
- zahl = 0

## Zahlen in Zeichenketten umwandeln

Mit ToString() können Werte in Zeichenketten
umgewandelt werden.

```csharp
int zahl = 42;
string text = zahl.ToString();

Console.WriteLine(text);
```

Auch eine formatierte Ausgabe ist möglich:

```csharp
decimal preis = 4.99m;

string formatierterPreis = preis.ToString("F2");

Console.WriteLine(formatierterPreis);
```

F2 steht für zwei Nachkommastellen.
Das Dezimaltrennzeichen hängt von den
aktuellen Spracheinstellungen ab.

## Ganzzahldivision

Bei einer Division zwischen zwei int-Werten
entsteht wieder ein ganzzahliges Ergebnis.

```csharp
int a = 5;
int b = 2;

double ergebnis = a / b;

Console.WriteLine(ergebnis);
```

Ausgabe:

```text
2
```

Durch Casting eines Operanden kann die
Ganzzahldivision vermieden werden.

```csharp
double ergebnis = (double)a / b;

Console.WriteLine(ergebnis);
```

Ausgabe bei deutschen Spracheinstellungen:

```text
2,5
```

## Vergleich der Umwandlungsmöglichkeiten

| Methode | Beschreibung |
|---|---|
| Implizite Umwandlung | Automatische Typumwandlung |
| Casting | Explizite Typumwandlung |
| Convert | Umwandlung über die Convert-Klasse |
| Parse | Zeichenkette in einen Datentyp umwandeln |
| TryParse | Umwandlung mit Erfolgsprüfung |
| ToString | Wert in eine Zeichenkette umwandeln |

## Praktisches Beispiel: Shop-Anwendung

In meiner Shop-Anwendung wird TryParse verwendet,
um die gewünschte Artikelmenge zu überprüfen.

```csharp
Console.Write("Gewünschte Menge: ");

if (!int.TryParse(Console.ReadLine(), out int menge)
    || menge <= 0)
{
    Console.WriteLine("Ungültige Menge.");
}
else
{
    Console.WriteLine($"Gewünschte Menge: {menge}");
}
```

Dadurch werden Buchstaben, ungültige Zahlen,
negative Mengen und die Menge 0 abgefangen.

Das Programm kann anschließend weiterlaufen,
ohne aufgrund einer ungültigen Eingabe abzustürzen.

## Merksätze

- Implizite Typumwandlungen erfolgen automatisch.
- Explizites Casting kann zu Informationsverlust führen.
- Casting von double zu int schneidet Nachkommastellen ab.
- Parse kann bei ungültigen Eingaben Exceptions auslösen.
- TryParse eignet sich besonders für Benutzereingaben.
- Convert kann bei Zahlenumwandlungen runden.
- ToString wandelt Werte in Zeichenketten um.
- Ganzzahldivision kann durch Casting vermieden werden.

---

[Zurück zur Übersicht](../README.md) 
