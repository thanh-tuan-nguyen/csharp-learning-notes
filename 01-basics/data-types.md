
# Variablen und Datentypen in C#

## Was ist eine Variable?

Eine Variable ist ein benannter Speicherbereich, in dem ein Wert gespeichert und während der Programmausführung verarbeitet werden kann.

In C# besitzt jede Variable einen festgelegten Datentyp.

## Deklaration und Initialisierung

```csharp
int alter;
alter = 34;
```

Bei der Deklaration wird eine Variable angelegt.
Bei der Initialisierung erhält sie ihren ersten Wert.

Beide Schritte können miteinander verbunden werden:

```csharp
int alter = 34;
```

## Grundlegende Datentypen

| Datentyp | Beschreibung | Beispiel |
|---|---|---|
| int | Ganzzahl | 42 |
| long | Große Ganzzahl | 5000000000L |
| float | Gleitkommazahl | 3.14f |
| double | Gleitkommazahl mit höherer Genauigkeit als float | 3.14159 |
| decimal | Dezimalzahl, geeignet für Geldbeträge | 19.99m |
| bool | Wahrheitswert | true |
| char | Einzelnes Zeichen | 'A' |
| string | Zeichenkette | "Hallo" |

## Praktisches Beispiel

```csharp
string produktname = "Jasminreis";
int lagerbestand = 10;
decimal preis = 4.99m;
bool verfuegbar = lagerbestand > 0;
char kategorie = 'A';

Console.WriteLine($"Produkt: {produktname}");
Console.WriteLine($"Bestand: {lagerbestand}");
Console.WriteLine($"Preis: {preis:F2} Euro");
Console.WriteLine($"Verfügbar: {verfuegbar}");
Console.WriteLine($"Kategorie: {kategorie}");
```

## Statische Typisierung

C# ist eine statisch typisierte Programmiersprache.

Der Datentyp einer Variable steht bereits zur
Kompilierzeit fest.

```csharp
int zahl = 10;
zahl = 20;
```

Die Zuweisung eines inkompatiblen Datentyps führt
zu einem Compilerfehler:

```csharp
int zahl = 10;
zahl = "Hallo"; // Compilerfehler
```

## Automatische Typbestimmung mit var

Mit var kann der Compiler den Datentyp anhand
des zugewiesenen Werts bestimmen.

```csharp
var name = "Mario";
var position = 0;
var preis = 4.99m;
```

Die Variablen besitzen trotzdem einen festen Datentyp.

## Dynamische Typisierung mit dynamic

Mit dynamic erfolgt die Typprüfung zur Laufzeit.

```csharp
dynamic wert = 10;
wert = "Hallo";
```

Dadurch können Typfehler erst während der
Programmausführung auftreten.

## Konstanten

Konstanten können nach ihrer Deklaration
nicht mehr verändert werden.

```csharp
const int STRECKENLAENGE = 100;
const decimal MEHRWERTSTEUER = 0.19m;
```

## String-Interpolation

Mit dem Dollarzeichen können Variablen direkt
in eine Zeichenkette eingefügt werden.

```csharp
string name = "Mario";
int position = 25;

Console.WriteLine($"{name}: {position} Meter");
```

Ausgabe:

```text
Mario: 25 Meter
```

## Warum decimal für Geldbeträge?

Bei finanziellen Berechnungen eignet sich decimal
besonders gut, da viele Dezimalbrüche exakt
dargestellt werden können.

```csharp
decimal preis = 4.99m;
int menge = 3;

decimal gesamtpreis = preis * menge;

Console.WriteLine($"{gesamtpreis:F2} Euro");
```

## Merksätze

- Jede Variable besitzt einen Datentyp.
- int wird für ganze Zahlen verwendet.
- decimal eignet sich für Geldbeträge.
- bool speichert true oder false.
- var bedeutet nicht dynamische Typisierung.
- const verhindert spätere Wertänderungen.
- C# unterscheidet Groß- und Kleinschreibung.

## Praktische Anwendung

Diese Grundlagen werden unter anderem in meinen
Praxisprojekten zur Lagerverwaltung, Shop-Anwendung,
Parkhausabrechnung und Rennsimulation verwendet.

---

[Zurück zur Übersicht](../README.md)
