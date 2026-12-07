
# Schleifen in C#

Schleifen ermöglichen es, Anweisungen mehrfach
auszuführen, ohne denselben Code wiederholt
schreiben zu müssen.

## for-Schleife

Die for-Schleife eignet sich besonders, wenn die
Anzahl der Wiederholungen bereits bekannt ist.

```csharp
for (int i = 0; i < 5; i++)
{
    Console.WriteLine(i);
}
```

Ausgabe:

```text
0
1
2
3
4
```

### Aufbau

- int i = 0: Initialisierung
- i < 5: Schleifenbedingung
- i++: Erhöhung des Schleifenzählers

## while-Schleife

Die while-Schleife wird ausgeführt, solange
eine bestimmte Bedingung erfüllt ist.

```csharp
int zaehler = 1;

while (zaehler <= 5)
{
    Console.WriteLine(zaehler);
    zaehler++;
}
```

Die Bedingung wird vor jedem Schleifendurchlauf
überprüft.

Ist die Bedingung von Anfang an falsch, wird
der Schleifeninhalt nicht ausgeführt.

## do-while-Schleife

Bei einer do-while-Schleife wird der Schleifeninhalt
mindestens einmal ausgeführt.

```csharp
string antwort;

do
{
    Console.Write("Premiumkunde? (j/n): ");

    antwort = (Console.ReadLine() ?? "")
        .Trim().ToLowerInvariant();
}
while (antwort != "j" && antwort != "n");
```

Dieses Beispiel stammt aus meiner Shop-Anwendung.

Die Eingabe wird wiederholt, bis der Benutzer
eine gültige Antwort eingegeben hat.

## foreach-Schleife

Die foreach-Schleife eignet sich zum Durchlaufen
von Arrays und Collections.

```csharp
string[] teilnehmer =
{
    "Mario",
    "Luigi",
    "Yoshi",
    "Bowser"
};

foreach (string name in teilnehmer)
{
    Console.WriteLine(name);
}
```

Im Gegensatz zur for-Schleife wird kein eigener
Schleifenzähler benötigt.

## Verschachtelte Schleifen

Schleifen können innerhalb anderer Schleifen
verwendet werden.

```csharp
for (int runde = 1; runde <= 3; runde++)
{
    Console.WriteLine($"Runde {runde}");

    foreach (string name in teilnehmer)
    {
        Console.WriteLine($"{name} bewegt sich.");
    }
}
```

Die innere Schleife wird bei jedem Durchlauf
der äußeren Schleife vollständig ausgeführt.

## break

Mit break kann eine Schleife vorzeitig
beendet werden.

```csharp
for (int i = 1; i <= 10; i++)
{
    if (i == 5)
    {
        break;
    }

    Console.WriteLine(i);
}
```

Ausgabe:

```text
1
2
3
4
```

## continue

Mit continue wird der aktuelle Schleifendurchlauf
übersprungen.

Die Schleife wird anschließend mit dem nächsten
Durchlauf fortgesetzt.

```csharp
for (int i = 1; i <= 5; i++)
{
    if (i == 3)
    {
        continue;
    }

    Console.WriteLine(i);
}
```

Ausgabe:

```text
1
2
4
5
```

## Endlosschleifen

Eine Endlosschleife entsteht, wenn die
Schleifenbedingung dauerhaft wahr bleibt.

```csharp
while (true)
{
    Console.Write("0 zum Beenden: ");

    string eingabe = Console.ReadLine() ?? "";

    if (eingabe == "0")
    {
        break;
    }
}
```

Endlosschleifen können beispielsweise für
interaktive Konsolenmenüs verwendet werden,
wenn eine Abbruchmöglichkeit vorhanden ist.

## Praktisches Beispiel: Temperaturüberwachung

In einer meiner Unterrichtsaufgaben wurden
Temperaturmesswerte mithilfe einer Schleife
ausgewertet.

```csharp
double[] temperaturen =
{
    21.5, 23.8, 24.1, 28.5, 31.2
};

double summe = 0;
double maximum = temperaturen[0];
double minimum = temperaturen[0];

foreach (double temperatur in temperaturen)
{
    summe += temperatur;

    if (temperatur > maximum)
    {
        maximum = temperatur;
    }

    if (temperatur < minimum)
    {
        minimum = temperatur;
    }
}

double durchschnitt =
    summe / temperaturen.Length;

Console.WriteLine($"Minimum: {minimum:F2}");
Console.WriteLine($"Maximum: {maximum:F2}");
Console.WriteLine($"Durchschnitt: {durchschnitt:F2}");
```

Dieses vereinfachte Beispiel zeigt, wie Schleifen
mit Bedingungen und Berechnungen kombiniert
werden können.

## Praktisches Beispiel: Wettrennen

In meinem objektorientierten Wettrennen werden
eine while- und eine foreach-Schleife kombiniert.

```csharp
Teilnehmer? gewinner = null;

while (gewinner == null)
{
    foreach (Teilnehmer teilnehmer in teilnehmerListe)
    {
        teilnehmer.Bewegen(zufall);
    }

    // Führende Teilnehmer bestimmen
    // Zielposition überprüfen
    // Gegebenenfalls Gewinner zuweisen
}
```

Dieser Ausschnitt zeigt die grundlegende
Schleifenstruktur des Projekts.

Die while-Schleife steuert die Rennrunden.
Die foreach-Schleife bewegt jeden Teilnehmer
innerhalb einer Runde.

Die vollständige Gewinnerermittlung erfolgt
in der Klasse Rennen.

## Vergleich der Schleifenarten

| Schleife | Verwendung |
|---|---|
| for | Bekannte Anzahl an Wiederholungen |
| while | Wiederholung abhängig von einer Bedingung |
| do-while | Mindestens ein Schleifendurchlauf |
| foreach | Durchlaufen von Arrays und Collections |

## Häufige Fehler

- Vergessen, den Schleifenzähler zu erhöhen.
- Falsche Schleifenbedingungen verwenden.
- Arraygrenzen überschreiten.
- break und continue verwechseln.
- Endlosschleifen ohne Abbruchmöglichkeit.
- Schleifen zu früh beenden.

## Merksätze

- Schleifen vermeiden wiederholten Quellcode.
- while überprüft die Bedingung vor dem Durchlauf.
- do-while überprüft die Bedingung danach.
- foreach vereinfacht das Durchlaufen von Collections.
- break beendet eine Schleife.
- continue überspringt einen Schleifendurchlauf.
- Verschachtelte Schleifen ermöglichen komplexere Abläufe.

---

[Zurück zur Übersicht](../README.md)
