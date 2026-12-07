
# Pseudocode – Parkhausabrechnung

## Zielsetzung

Der Pseudocode beschreibt den logischen Ablauf
der Parkhausabrechnung unabhängig von der
Syntax der Programmiersprache C#.

Die Anwendung erfasst mehrere Parkvorgänge,
berechnet die jeweiligen Parkgebühren und
erstellt anschließend eine Abrechnungsübersicht.

## 1. Konstanten und Variablen

```text
KONSTANTE Grundgebuehr = 2,50
KONSTANTE WeitereStunde = 1,50
KONSTANTE Tageshoechstpreis = 15,00
KONSTANTE Kundenrabatt = 0,20

VARIABLE AnzahlFahrzeuge = 0
VARIABLE GesamtEinnahmen = 0
VARIABLE Durchschnitt = 0
```

## 2. Hauptprogramm

```text
BEGINN

    INITIALISIERE Tarifkonstanten
    INITIALISIERE Abrechnungsstatistik

    GIB Programmtitel AUS
    GIB Hinweis zur Beendigung AUS

    SOLANGE WAHR

        FRAGE Parkdauer in Minuten AB
        LESE Eingabe EIN

        WENN Eingabestrom geschlossen IST
            VERLASSE Schleife
        ENDE WENN

        WENN Eingabe keine Ganzzahl IST

            GIB Fehlermeldung AUS
            BEGINNE nächsten Schleifendurchlauf

        ENDE WENN

        WENN Parkdauer = -1

            VERLASSE Schleife

        ENDE WENN

        WENN Parkdauer < 0 ODER Parkdauer > 1440

            GIB Fehlermeldung AUS
            BEGINNE nächsten Schleifendurchlauf

        ENDE WENN

        WIEDERHOLE

            FRAGE Kundenstatus AB
            LESE Kundenstatus EIN

            WENN Eingabestrom geschlossen IST
                VERLASSE Eingabeschleife
            ENDE WENN

            ENTFERNE überflüssige Leerzeichen
            WANDLE Kundenstatus in Kleinbuchstaben UM

            WENN Kundenstatus weder "j" noch "n" IST

                GIB Fehlermeldung AUS

            ENDE WENN

        BIS Kundenstatus = "j" ODER Kundenstatus = "n"

        WENN Eingabestrom geschlossen IST
            VERLASSE Hauptschleife
        ENDE WENN

        WENN Kundenstatus = "j"

            Registriert = WAHR

        SONST

            Registriert = FALSCH

        ENDE WENN

        Gebuehr = BerechneGebuehr(
            Parkdauer, Registriert)

        GIB Gebuehr AUS

        AnzahlFahrzeuge = AnzahlFahrzeuge + 1

        GesamtEinnahmen = GesamtEinnahmen + Gebuehr

    ENDE SOLANGE

    WENN AnzahlFahrzeuge > 0

        Durchschnitt =
            GesamtEinnahmen / AnzahlFahrzeuge

    SONST

        Durchschnitt = 0

    ENDE WENN

    GIB Abrechnungsübersicht AUS

    GIB AnzahlFahrzeuge AUS
    GIB GesamtEinnahmen AUS
    GIB Durchschnitt AUS

    GIB Abschlussmeldung AUS

ENDE
```

## 3. Methode zur Gebührenberechnung

```text
FUNKTION BerechneGebuehr(Parkdauer, Registriert)

    WENN Parkdauer < 0 ODER Parkdauer > 1440

        LÖSE Ausnahme AUS

    ENDE WENN

    VARIABLE Gebuehr

    WENN Parkdauer <= 15

        Gebuehr = 0

    SONST WENN Parkdauer <= 60

        Gebuehr = Grundgebuehr

    SONST

        WeitereStundenAnzahl =
            AUFRUNDEN((Parkdauer - 60) / 60)

        Gebuehr =
            Grundgebuehr +
            WeitereStundenAnzahl * WeitereStunde

    ENDE WENN

    WENN Gebuehr > Tageshoechstpreis

        Gebuehr = Tageshoechstpreis

    ENDE WENN

    WENN Registriert = WAHR

        Gebuehr = Gebuehr * (1 - Kundenrabatt)

    ENDE WENN

    Gebuehr = RUNDEN(Gebuehr, 2 Nachkommastellen)

    GIB Gebuehr ZURÜCK

ENDE FUNKTION
```

## 4. Ablaufdiagramm des Hauptprogramms

```mermaid
flowchart TD
    A["Start"] --> B["Konstanten und Variablen initialisieren"]
    B --> C["Parkdauer eingeben"]
    C --> D{"Eingabestrom geschlossen oder -1?"}

    D -->|Ja| M{"Anzahl Fahrzeuge größer 0?"}
    D -->|Nein| E{"Parkdauer gültig?"}

    E -->|Nein| F["Fehlermeldung ausgeben"]
    F --> C

    E -->|Ja| G["Kundenstatus abfragen"]
    G --> R{"Eingabestrom geschlossen?"}
    R -->|Ja| M
    R -->|Nein| H{"Kundenstatus gültig?"}

    H -->|Nein| G
    H -->|Ja| I["Gebühr berechnen"]

    I --> J["Parkgebühr ausgeben"]
    J --> K["Fahrzeuganzahl erhöhen"]
    K --> L["Gesamteinnahmen aktualisieren"]
    L --> C

    M -->|Ja| N["Durchschnitt berechnen"]
    M -->|Nein| O["Durchschnitt = 0"]

    N --> P["Abrechnungsübersicht ausgeben"]
    O --> P

    P --> Q["Ende"]
```

## 5. Ablaufdiagramm der Gebührenberechnung

```mermaid
flowchart TD
    A["Parkdauer und Kundenstatus erhalten"] --> V{"Parkdauer gültig?"}

    V -->|Nein| X["Exception auslösen"]
    V -->|Ja| B{"Parkdauer maximal 15 Minuten?"}

    B -->|Ja| C["Gebühr = 0 Euro"]
    B -->|Nein| D{"Parkdauer maximal 60 Minuten?"}

    D -->|Ja| E["Gebühr = 2,50 Euro"]
    D -->|Nein| F["Zusätzliche Stunden aufrunden"]

    F --> G["Grundgebühr und Zusatzgebühren addieren"]

    C --> H{"Gebühr größer 15 Euro?"}
    E --> H
    G --> H

    H -->|Ja| I["Gebühr auf 15 Euro begrenzen"]
    H -->|Nein| J{"Registrierter Kunde?"}

    I --> J

    J -->|Ja| K["20 Prozent Rabatt anwenden"]
    J -->|Nein| L["Gebühr auf zwei Nachkommastellen runden"]

    K --> L

    L --> M["Gebühr zurückgeben"]
```

## 6. Beispielberechnung

### Eingabedaten

```text
Parkdauer = 121 Minuten
Registriert = WAHR
```

### Berechnung

```text
WeitereStundenAnzahl =
    AUFRUNDEN((121 - 60) / 60)

WeitereStundenAnzahl =
    AUFRUNDEN(1,0167)

WeitereStundenAnzahl = 2

Gebuehr = 2,50 + 2 * 1,50

Gebuehr = 5,50

Tageshoechstpreis nicht überschritten

Gebuehr = 5,50 * 0,80

Gebuehr = 4,40
```

### Ergebnis

Die zu zahlende Parkgebühr beträgt 4,40 Euro.

## 7. Beispiel der Abrechnungsstatistik

| Fahrzeug | Parkdauer | Registriert | Gebühr |
|---|---:|---|---:|
| 1 | 121 Minuten | Ja | 4,40 Euro |
| 2 | 60 Minuten | Nein | 2,50 Euro |
| 3 | 10 Minuten | Nein | 0,00 Euro |

```text
AnzahlFahrzeuge = 3

GesamtEinnahmen = 4,40 + 2,50 + 0,00

GesamtEinnahmen = 6,90

Durchschnitt = 6,90 / 3

Durchschnitt = 2,30
```

## 8. Besondere Anforderungen

Bei der Entwicklung des Algorithmus
müssen folgende Situationen berücksichtigt
werden:

- Kostenlose Parkvorgänge bis 15 Minuten.
- Angefangene zusätzliche Stunden.
- Begrenzung auf den Tageshöchstpreis.
- Rabattberechnung nach der Preisbegrenzung.
- Ungültige numerische Eingaben.
- Parkdauer außerhalb des gültigen Bereichs.
- Ungültiger Kundenstatus.
- Geschlossener Eingabestrom.
- Beendigung durch Eingabe von -1.
- Vermeidung einer Division durch 0.

Auch kostenlose Parkvorgänge werden bei
der Fahrzeuganzahl berücksichtigt.

## 9. Übertragung in C#

| Pseudocode | Umsetzung in C# |
|---|---|
| KONSTANTE | const |
| VARIABLE | Variablendeklaration |
| WENN | if |
| SONST WENN | else if |
| SONST | else |
| SOLANGE | while |
| WIEDERHOLE | do |
| BIS | Abbruchbedingung der do-while-Schleife |
| VERLASSE | break |
| Nächster Schleifendurchlauf | continue |
| FUNKTION | Methode oder lokale Funktion |
| GIB ZURÜCK | return |
| AUFRUNDEN | Math.Ceiling() |
| RUNDEN | Math.Round() |
| LÖSE Ausnahme AUS | throw |
| LESE EIN | Console.ReadLine() |
| GIB AUS | Console.WriteLine() |

## 10. Lernziele

Durch die Erstellung des Pseudocodes
werden insbesondere folgende Kompetenzen
vertieft:

- Algorithmisches Denken
- Strukturierung von Programmabläufen
- Planung von Kontrollstrukturen
- Zerlegung komplexer Aufgaben
- Entwicklung wiederverwendbarer Methoden
- Berücksichtigung von Sonderfällen
- Dokumentation fachlicher Anforderungen
- Übertragung eines Algorithmus in Quellcode

---

## Navigation

- [Projektdokumentation](README.md)
- [C#-Quellcode](Program.cs)
- [.NET-Projektdatei](ParkingGarage.csproj)
- [Zurück zur Hauptübersicht](../../README.md)
