
# Temperaturüberwachung – Temperature Monitoring

![C#](https://img.shields.io/badge/C%23-Programming-512BD4)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)
![Application](https://img.shields.io/badge/Application-Console-blue)

## Projektbeschreibung

Diese Konsolenanwendung wurde im Rahmen meiner
Umschulung zum Fachinformatiker für
Anwendungsentwicklung entwickelt.

Das Programm analysiert eine Reihe vorgegebener
Temperaturmesswerte und erstellt eine statistische
Auswertung.

Neben der Berechnung von Durchschnittstemperatur,
Minimum und Maximum werden unterschiedliche
Temperaturbereiche, kritische Messwerte und
Temperaturveränderungen untersucht.

Solche Auswertungen können beispielsweise als
Grundlage für die Überwachung von Serverräumen,
Produktionsanlagen oder technischen Systemen dienen.

## Projektinformationen

| Information | Beschreibung |
|---|---|
| Programmiersprache | C# |
| Framework | .NET 10 |
| Anwendungstyp | Konsolenanwendung |
| Entwicklungsumgebung | Visual Studio Code |
| Entwicklungszeitraum | Dezember 2026 |
| Unterrichtsmodul | M3.2 – Programmierung mit C# |

## Aufgabenstellung

Ein System zur Temperaturüberwachung soll
mehrere vorgegebene Messwerte auswerten.

Folgende Anforderungen werden berücksichtigt:

- Temperaturmesswerte in einem Array speichern.
- Sämtliche Messwerte auswerten.
- Durchschnittstemperatur berechnen.
- Niedrigste Temperatur ermitteln.
- Höchste Temperatur ermitteln.
- Temperaturmesswerte kategorisieren.
- Kritische Temperaturen zählen.
- Anteil kritischer Messwerte berechnen.
- Positionen kritischer Messwerte speichern.
- Größte Temperaturveränderung ermitteln.
- Längste Folge kritischer Messwerte bestimmen.
- Ergebnisse übersichtlich ausgeben.

## Vorgegebene Messwerte

```csharp
double[] temperaturen =
{
    21.5, 23.8, 24.1, 28.5, 31.2,
    29.8, 25.1, 22.8, 19.5, 26.4,
    32.1, 34.8, 28.2, 24.7, 23.1
};
```

Das Array enthält insgesamt 15 Messwerte.

Die Messwerte werden in der vorgegebenen
Reihenfolge ausgewertet.

## Temperaturbereiche

| Temperatur | Kategorie |
|---|---|
| Bis einschließlich 20 °C | Kalt |
| Über 20 bis unter 26 °C | Normal |
| Ab 26 bis unter 30 °C | Warnung |
| Ab 30 °C | Kritisch |

Die Temperaturgrenzen sind festgelegte
Regeln dieser Übungsanwendung.

Sie stellen keine allgemeingültigen
Grenzwerte für technische Anlagen dar.

## Funktionsumfang

### Durchschnittstemperatur

Alle Temperaturmesswerte werden addiert.

Die Summe wird anschließend durch
die Anzahl der Messwerte geteilt.

```csharp
double durchschnitt =
    summe / temperaturen.Length;
```

### Niedrigste Temperatur

Während der Auswertung wird jeder Messwert
mit dem bisherigen Minimum verglichen.

```csharp
if (temperatur < minimum)
{
    minimum = temperatur;
}
```

### Höchste Temperatur

Jeder Messwert wird zusätzlich mit dem
bisherigen Maximum verglichen.

```csharp
if (temperatur > maximum)
{
    maximum = temperatur;
}
```

Minimum und Maximum werden zu Beginn
mit dem ersten Messwert initialisiert.

Dadurch funktioniert die Auswertung
auch bei ausschließlich negativen
Temperaturen.

### Temperaturklassifizierung

Die Messwerte werden anhand ihrer
Temperatur unterschiedlichen Kategorien
zugeordnet.

```csharp
if (temperatur <= 20)
{
    kalt++;
}
else if (temperatur < 26)
{
    normal++;
}
else if (temperatur < 30)
{
    warnung++;
}
else
{
    kritisch++;
}
```

Durch die Reihenfolge der Bedingungen
wird jeder Messwert genau einer
Kategorie zugeordnet.

### Kritische Messwerte

Temperaturen ab 30 Grad Celsius
werden als kritisch eingestuft.

Die zugehörigen Arrayindizes werden
in einer Liste gespeichert.

```csharp
List<int> kritischeIndizes = new List<int>();
```

Bei einer kritischen Temperatur:

```csharp
kritischeIndizes.Add(i);
```

Dadurch können die betroffenen Messwerte
anschließend gezielt ausgegeben werden.

### Prozentualer Anteil kritischer Messwerte

```csharp
double anteilKritisch =
    (double)kritisch / temperaturen.Length * 100;
```

Durch die Typumwandlung zu double
wird eine Ganzzahldivision vermieden.

### Größte Temperaturveränderung

Aufeinanderfolgende Messwerte werden
miteinander verglichen.

```csharp
double differenz = Math.Abs(
    temperaturen[i] - temperaturen[i - 1]);
```

Math.Abs liefert den absoluten Betrag
der Temperaturdifferenz.

Dadurch werden sowohl Temperaturanstiege
als auch Temperaturabfälle berücksichtigt.

Die größte ermittelte Differenz und
die zugehörigen Positionen werden gespeichert.

### Längste Folge kritischer Temperaturen

Das Programm überprüft, wie viele
kritische Messwerte unmittelbar
aufeinanderfolgen.

Hierfür werden zwei Zähler verwendet:

- Aktuelle Folge kritischer Messwerte.
- Längste bisher ermittelte Folge.

Bei einer kritischen Temperatur wird
der aktuelle Zähler erhöht.

Bei einer nicht kritischen Temperatur
wird der aktuelle Zähler zurückgesetzt.

```csharp
if (temperatur >= 30)
{
    aktuelleFolge++;

    if (aktuelleFolge > laengsteFolge)
    {
        laengsteFolge = aktuelleFolge;
    }
}
else
{
    aktuelleFolge = 0;
}
```

## Messwertverlauf

```mermaid
xychart-beta
    title "Temperaturverlauf"
    x-axis "Messung" [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15]
    y-axis "Temperatur in °C" 15 --> 40
    line [21.5, 23.8, 24.1, 28.5, 31.2, 29.8, 25.1, 22.8, 19.5, 26.4, 32.1, 34.8, 28.2, 24.7, 23.1]
```

## Erwartete statistische Auswertung

| Kennzahl | Ergebnis |
|---|---:|
| Anzahl Messwerte | 15 |
| Durchschnittstemperatur | 26,37 °C |
| Niedrigste Temperatur | 19,50 °C |
| Höchste Temperatur | 34,80 °C |
| Kalte Messwerte | 1 |
| Normale Messwerte | 7 |
| Warnungen | 4 |
| Kritische Messwerte | 3 |
| Anteil kritischer Messwerte | 20,00 % |
| Größte Temperaturveränderung | 6,90 °C |
| Längste kritische Folge | 2 Messwerte |

## Kritische Messwerte im Detail

| Messung | Arrayindex | Temperatur |
|---|---:|---:|
| 5 | 4 | 31,20 °C |
| 11 | 10 | 32,10 °C |
| 12 | 11 | 34,80 °C |

Arrayindizes beginnen in C# bei 0.

Für eine benutzerfreundliche Ausgabe
kann der Arrayindex um 1 erhöht werden.

Die längste kritische Folge befindet
sich bei den Messungen 11 und 12.

## Größte Temperaturveränderung

Die größte Temperaturveränderung
findet zwischen der neunten und
zehnten Messung statt.

```text
Messung 9:  19,5 °C
Messung 10: 26,4 °C

Differenz:
26,4 - 19,5 = 6,9 °C
```

## Programmablauf

```mermaid
flowchart TD
    A["Programm starten"] --> B["Temperaturarray initialisieren"]
    B --> C["Statistikvariablen initialisieren"]
    C --> D{"Weitere Messwerte vorhanden?"}
    D -->|Ja| E["Messwert zur Summe addieren"]
    E --> F["Minimum und Maximum aktualisieren"]
    F --> G["Temperatur kategorisieren"]
    G --> H["Kritische Messwerte auswerten"]
    H --> I["Temperaturdifferenz überprüfen"]
    I --> J["Kritische Messwertfolge überprüfen"]
    J --> D
    D -->|Nein| K["Durchschnitt berechnen"]
    K --> L["Prozentualen Anteil berechnen"]
    L --> M["Ergebnisse ausgeben"]
    M --> N["Programm beenden"]
```

## Beispiel einer Programmausführung

```text
====================================
       TEMPERATURÜBERWACHUNG
====================================

Anzahl der Messwerte: 15

--- Statistik ---

Durchschnitt: 26,37 °C
Minimum:      19,50 °C
Maximum:      34,80 °C

--- Temperaturbereiche ---

Kalt:       1
Normal:     7
Warnung:    4
Kritisch:   3

Anteil kritischer Messwerte: 20,00 %

--- Kritische Messwerte ---

Messung 5:  31,20 °C
Messung 11: 32,10 °C
Messung 12: 34,80 °C

--- Temperaturveränderungen ---

Größte Veränderung: 6,90 °C
Zwischen Messung 9 und Messung 10

Längste kritische Folge: 2 Messwerte
```

Die dargestellte Ausgabe entspricht
den erwarteten Ergebnissen der
vorgegebenen Messwerte.

## Verwendete Programmierkonzepte

- Variablen und Datentypen
- Arrays
- Generische Listen
- For-Schleifen
- Foreach-Schleifen
- If-Else-Verzweigungen
- Vergleichsoperatoren
- Typumwandlung
- Mathematische Berechnungen
- Minimum und Maximum
- Prozentrechnung
- Math.Abs
- String-Interpolation
- Statistische Datenauswertung
- Algorithmische Verarbeitung

## Testfälle

| Testfall | Erwartetes Ergebnis |
|---|---|
| Temperatur 19,9 °C | Kalt |
| Temperatur 20,0 °C | Kalt |
| Temperatur 20,1 °C | Normal |
| Temperatur 25,9 °C | Normal |
| Temperatur 26,0 °C | Warnung |
| Temperatur 29,9 °C | Warnung |
| Temperatur 30,0 °C | Kritisch |
| Temperatur 30,1 °C | Kritisch |
| Keine kritischen Messwerte | Anteil 0 % |
| Alle Messwerte kritisch | Anteil 100 % |
| Identische Messwerte | Temperaturdifferenz 0 |
| Ausschließlich negative Temperaturen | Korrektes Minimum und Maximum |
| Einzelner Messwert | Keine benachbarte Temperaturdifferenz |
| Leeres Array | Kontrollierte Behandlung |
| Unterbrochene kritische Folge | Aktuellen Folgezähler zurücksetzen |

Die Testfälle dokumentieren das
erwartete Verhalten der Anwendung.

Sie dienen als Grundlage für eine
spätere systematische Überprüfung.

## Projektstruktur

```text
TemperatureMonitoring/
    README.md
    Program.cs
    TemperatureMonitoring.csproj
    pseudocode.md
```

| Datei | Beschreibung |
|---|---|
| README.md | Projektdokumentation |
| Program.cs | Vollständiger C#-Quellcode |
| TemperatureMonitoring.csproj | .NET-Projektkonfiguration |
| pseudocode.md | Algorithmus und Programmplanung |

## Quellcode und Dokumentation

- [C#-Quellcode](Program.cs)
- [.NET-Projektdatei](TemperatureMonitoring.csproj)
- [Pseudocode](pseudocode.md)

## Voraussetzungen

- Installiertes .NET 10 SDK
- Terminal oder Entwicklungsumgebung
- Optional: Visual Studio Code

## Anwendung ausführen

Repository klonen:

```bash
git clone https://github.com/thanh-tuan-nguyen/csharp-learning-notes.git
```

In den Projektordner wechseln:

```bash
cd csharp-learning-notes/08-projects/TemperatureMonitoring
```

Projekt kompilieren:

```bash
dotnet build
```

Anwendung starten:

```bash
dotnet run
```

## Erkenntnisse aus dem Projekt

Durch diese Aufgabe konnte ich die
Verarbeitung größerer Datenmengen
mithilfe von Arrays und Schleifen
vertiefen.

Eine besondere Herausforderung bestand
darin, mehrere unterschiedliche
statistische Kennzahlen innerhalb
eines Schleifendurchlaufs zu ermitteln.

Dabei musste zwischen einzelnen Messwerten,
benachbarten Messwerten und zusammenhängenden
Temperaturfolgen unterschieden werden.

Die Aufgabe verdeutlicht, wie sich
grundlegende Programmierkonzepte für
technische Überwachungsanwendungen
kombinieren lassen.

## Mögliche Erweiterungen

- Dynamische Eingabe von Temperaturmesswerten
- Import von Messwerten aus CSV-Dateien
- Speicherung von Messwerten als JSON
- Konfigurierbare Temperaturgrenzen
- Zeitstempel für jede Messung
- Automatische Warnmeldungen
- Grafische Darstellung des Temperaturverlaufs
- Objektorientierte Sensorverwaltung
- Anbindung eines Temperatursensors
- MQTT-Anbindung zur Datenübertragung
- Überwachung mehrerer Sensoren
- Automatisierte Unit-Tests mit xUnit
- Datenbankanbindung

Diese Funktionen stellen mögliche
zukünftige Erweiterungen dar und
sind nicht Bestandteil der Grundversion.

## Aktueller Projektumfang

Die Anwendung verarbeitet vorgegebene
Temperaturmesswerte im Arbeitsspeicher.

Es erfolgt keine direkte Kommunikation
mit einem physischen Temperatursensor.

Das Projekt dient als Grundlage für
die Entwicklung weiterführender
Überwachungsanwendungen.

---

Entwickelt im Rahmen meiner Umschulung
zum Fachinformatiker für Anwendungsentwicklung.

[Zurück zur Übersicht](../../README.md)
