
# Parkhausabrechnung – Parking Garage

![C#](https://img.shields.io/badge/C%23-Programming-512BD4)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)
![Application](https://img.shields.io/badge/Application-Console-blue)

## Projektbeschreibung

Diese Konsolenanwendung wurde im Rahmen meiner
Umschulung zum Fachinformatiker für
Anwendungsentwicklung entwickelt.

Das Programm berechnet die Parkgebühren
verschiedener Fahrzeuge anhand ihrer Parkdauer.

Dabei werden unterschiedliche Tarifstufen,
ein Tageshöchstpreis sowie ein Rabatt für
registrierte Kunden berücksichtigt.

Nach Abschluss der Eingaben erstellt das Programm
eine Übersicht über die abgefertigten Fahrzeuge
und die berechneten Einnahmen.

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

Ein Parkhaus benötigt eine Anwendung zur
automatischen Berechnung von Parkgebühren.

Das Programm soll folgende Anforderungen erfüllen:

- Parkdauer in Minuten erfassen.
- Parkgebühren anhand festgelegter Tarife berechnen.
- Angefangene zusätzliche Stunden berücksichtigen.
- Einen maximalen Tagespreis berücksichtigen.
- Registrierten Kunden einen Rabatt gewähren.
- Mehrere Fahrzeuge nacheinander abrechnen.
- Ungültige Eingaben kontrolliert behandeln.
- Gesamteinnahmen berechnen.
- Durchschnittliche Parkgebühren berechnen.
- Eine abschließende Abrechnungsübersicht ausgeben.

## Tarifübersicht

| Parkdauer | Gebühr |
|---|---:|
| Bis einschließlich 15 Minuten | Kostenlos |
| 16 bis 60 Minuten | 2,50 Euro |
| Jede weitere angefangene Stunde | Zusätzlich 1,50 Euro |
| Maximaler Tagespreis | 15,00 Euro |
| Rabatt für registrierte Kunden | 20 % |

Der Kundenrabatt wird nach der Begrenzung
auf den maximalen Tagespreis angewendet.

## Berechnungsbeispiele

| Parkdauer | Regulärer Preis | Registrierter Kunde |
|---|---:|---:|
| 10 Minuten | 0,00 Euro | 0,00 Euro |
| 15 Minuten | 0,00 Euro | 0,00 Euro |
| 16 Minuten | 2,50 Euro | 2,00 Euro |
| 60 Minuten | 2,50 Euro | 2,00 Euro |
| 61 Minuten | 4,00 Euro | 3,20 Euro |
| 120 Minuten | 4,00 Euro | 3,20 Euro |
| 121 Minuten | 5,50 Euro | 4,40 Euro |
| 180 Minuten | 5,50 Euro | 4,40 Euro |
| 240 Minuten | 7,00 Euro | 5,60 Euro |
| 600 Minuten | 15,00 Euro | 12,00 Euro |
| 1440 Minuten | 15,00 Euro | 12,00 Euro |

## Funktionsumfang

### Parkdauer erfassen

Der Benutzer gibt die Parkdauer eines
Fahrzeugs in Minuten ein.

Die Eingabe wird mithilfe von int.TryParse
überprüft.

Zulässig sind Parkzeiten zwischen
0 und 1440 Minuten.

Mit der Eingabe -1 kann die Abrechnung
beendet werden.

### Kundenstatus erfassen

Der Benutzer gibt an, ob es sich um
einen registrierten Kunden handelt.

Registrierte Kunden erhalten einen
Rabatt von 20 Prozent.

Ungültige Antworten werden nicht akzeptiert.

### Parkgebühren berechnen

Die Parkgebühren werden innerhalb einer
eigenständigen Methode berechnet.

Dadurch ist die Berechnungslogik vom
übrigen Programmablauf getrennt.

### Tageshöchstpreis

Überschreiten die berechneten Parkgebühren
den maximalen Tagespreis, werden sie
auf 15 Euro begrenzt.

### Mehrere Fahrzeuge abrechnen

Das Programm verwendet eine Schleife,
um mehrere Fahrzeuge nacheinander
zu verarbeiten.

Eine erneute Programmausführung ist
dadurch nicht für jedes Fahrzeug notwendig.

### Abrechnungsübersicht

Nach Beendigung der Eingaben werden
folgende Informationen ausgegeben:

- Anzahl abgefertigter Fahrzeuge
- Gesamteinnahmen
- Durchschnittliche Parkgebühr

## Programmablauf

```mermaid
flowchart TD
    A["Programm starten"] --> B["Parkdauer eingeben"]
    B --> C{"Eingabe -1?"}
    C -->|Ja| D["Abrechnungsübersicht ausgeben"]
    D --> E["Programm beenden"]
    C -->|Nein| F{"Parkdauer gültig?"}
    F -->|Nein| G["Fehlermeldung ausgeben"]
    G --> B
    F -->|Ja| H["Kundenstatus abfragen"]
    H --> I["Grundgebühr berechnen"]
    I --> J["Zusätzliche Stunden berechnen"]
    J --> K["Tageshöchstpreis berücksichtigen"]
    K --> L{"Registrierter Kunde?"}
    L -->|Ja| M["20 Prozent Rabatt anwenden"]
    L -->|Nein| N["Parkgebühr ausgeben"]
    M --> N
    N --> O["Statistik aktualisieren"]
    O --> B
```

## Gebührenberechnung

Für Parkzeiten bis einschließlich
15 Minuten entstehen keine Kosten.

Bei einer Parkdauer zwischen 16 und
60 Minuten beträgt die Gebühr 2,50 Euro.

Bei längeren Parkzeiten werden die
zusätzlich angefangenen Stunden
ermittelt.

```csharp
int weitereStunden =
    (int)Math.Ceiling((minuten - 60) / 60.0);
```

Math.Ceiling rundet einen Wert auf
die nächsthöhere Ganzzahl auf.

Dadurch wird auch eine nur teilweise
genutzte zusätzliche Stunde berechnet.

Anschließend werden die zusätzlichen
Gebühren zur Grundgebühr addiert.

```csharp
decimal gebuehr =
    2.50m + weitereStunden * 1.50m;
```

Der maximale Tagespreis wird mit
Math.Min berücksichtigt.

```csharp
gebuehr = Math.Min(gebuehr, 15.00m);
```

Registrierte Kunden erhalten
anschließend ihren Rabatt.

```csharp
if (registriert)
{
    gebuehr *= 0.80m;
}
```

## Beispiel einer Programmausführung

```text
================================
       PARKHAUSABRECHNUNG
================================

Parkdauer in Minuten: 121
Registrierter Kunde (j/n): j

Parkgebühr: 4,40 Euro

Parkdauer in Minuten: 60
Registrierter Kunde (j/n): n

Parkgebühr: 2,50 Euro

Parkdauer in Minuten: 10
Registrierter Kunde (j/n): n

Parkgebühr: 0,00 Euro

Parkdauer in Minuten: -1

================================
      ABRECHNUNGSÜBERSICHT
================================

Abgefertigte Fahrzeuge: 3
Gesamteinnahmen: 6,90 Euro
Durchschnittliche Parkgebühr: 2,30 Euro
```

Die dargestellte Ausgabe ist ein
Beispiel für den vorgesehenen Programmablauf.

## Verwendete Programmierkonzepte

- Variablen und Datentypen
- Decimal für Geldbeträge
- If-Else-Verzweigungen
- While-Schleifen
- Do-While-Schleifen
- Methoden
- Rückgabewerte
- Benutzereingaben
- TryParse
- Datenvalidierung
- Mathematische Berechnungen
- Math.Ceiling
- Math.Min
- String-Interpolation
- Statistikberechnung

## Testfälle

| Testfall | Erwartetes Ergebnis |
|---|---|
| Parkdauer -5 | Eingabe ablehnen |
| Parkdauer -1 | Abrechnung beenden |
| Parkdauer 0 | Kostenlos |
| Parkdauer 15 | Kostenlos |
| Parkdauer 16 | 2,50 Euro |
| Parkdauer 60 | 2,50 Euro |
| Parkdauer 61 | 4,00 Euro |
| Parkdauer 120 | 4,00 Euro |
| Parkdauer 121 | 5,50 Euro |
| Parkdauer 1440 | 15,00 Euro |
| Parkdauer 1441 | Eingabe ablehnen |
| Registrierter Kunde bei 60 Minuten | 2,00 Euro |
| Registrierter Kunde beim Tageshöchstpreis | 12,00 Euro |
| Texteingabe statt Zahl | Eingabe ablehnen |
| Ungültiger Kundenstatus | Eingabe wiederholen |
| Keine Fahrzeuge abgerechnet | Division durch 0 verhindern |

Die Tabelle dokumentiert die erwarteten
Ergebnisse für eine spätere systematische
Überprüfung der Anwendung.

## Projektstruktur

```text
ParkingGarage/
    README.md
    Program.cs
    ParkingGarage.csproj
    pseudocode.md
```

| Datei | Beschreibung |
|---|---|
| README.md | Projektdokumentation |
| Program.cs | Vollständiger C#-Quellcode |
| ParkingGarage.csproj | .NET-Projektkonfiguration |
| pseudocode.md | Planung der Programmlogik |

## Quellcode und Dokumentation

- [C#-Quellcode](Program.cs)
- [.NET-Projektdatei](ParkingGarage.csproj)
- [Pseudocode](pseudocode.md)

## Voraussetzungen

- Installiertes .NET 10 SDK
- Terminal oder Entwicklungsumgebung
- Optional: Visual Studio Code

Die installierte .NET-Version kann
mit folgendem Befehl überprüft werden:

```bash
dotnet --version
```

## Anwendung ausführen

Repository herunterladen oder klonen:

```bash
git clone https://github.com/thanh-tuan-nguyen/csharp-learning-notes.git
```

Anschließend in den Projektordner wechseln:

```bash
cd csharp-learning-notes/08-projects/ParkingGarage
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

Durch diese Aufgabe konnte ich insbesondere
die Kombination aus Kontrollstrukturen,
Schleifen, Methoden und Eingabevalidierung
vertiefen.

Eine besondere Herausforderung bestand
darin, angefangene zusätzliche Stunden
korrekt zu berechnen und den Tageshöchstpreis
mit dem Kundenrabatt zu kombinieren.

Durch die Auslagerung der Gebührenberechnung
in eine eigene Methode lässt sich die
Berechnungslogik unabhängig vom restlichen
Programm betrachten und später automatisiert
testen.

## Mögliche Erweiterungen

- Objektorientierte Fahrzeugverwaltung
- Unterschiedliche Fahrzeugkategorien
- Speicherung der Abrechnungen als JSON
- CSV-Export der Tageseinnahmen
- Verwaltung registrierter Kunden
- Konfigurierbare Parktarife
- Abrechnung mehrerer Parktage
- Automatisierte Unit-Tests mit xUnit
- Grafische Benutzeroberfläche
- Datenbankanbindung

Diese Funktionen sind mögliche zukünftige
Erweiterungen und nicht Bestandteil der
aktuellen Grundversion.

## Aktueller Projektumfang

Die Anwendung verarbeitet Parkvorgänge
innerhalb eines Tages und speichert
die Abrechnungsstatistik während der
Programmausführung im Arbeitsspeicher.

Eine dauerhafte Speicherung der Einnahmen
ist in dieser Grundversion nicht vorgesehen.

---

Entwickelt im Rahmen meiner Umschulung
zum Fachinformatiker für Anwendungsentwicklung.

[Zurück zur Übersicht](../../README.md)
