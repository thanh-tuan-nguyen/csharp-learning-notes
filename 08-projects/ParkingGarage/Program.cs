
// Parkhausabrechnung
// Entwickelt im Rahmen der Umschulung
// zum Fachinformatiker für Anwendungsentwicklung.

// Tarifkonstanten
const decimal Grundgebuehr = 2.50m;
const decimal WeitereStunde = 1.50m;
const decimal Tageshoechstpreis = 15.00m;
const decimal Kundenrabatt = 0.20m;

// Variablen für die Abrechnungsstatistik
int anzahlFahrzeuge = 0;
decimal gesamtEinnahmen = 0m;

Console.WriteLine("================================");
Console.WriteLine("       PARKHAUSABRECHNUNG");
Console.WriteLine("================================");
Console.WriteLine();
Console.WriteLine("Mit -1 wird die Abrechnung beendet.");

// Hauptschleife zur Abrechnung mehrerer Fahrzeuge
while (true)
{
    Console.WriteLine();
    Console.Write("Parkdauer in Minuten: ");

    string? eingabe = Console.ReadLine();

    // Programm bei geschlossenem Eingabestrom beenden
    if (eingabe == null)
    {
        break;
    }

    // Eingabe auf gültige Ganzzahl überprüfen
    if (!int.TryParse(eingabe, out int minuten))
    {
        Console.WriteLine("Bitte eine gültige Ganzzahl eingeben.");
        continue;
    }

    // Abrechnung beenden
    if (minuten == -1)
    {
        break;
    }

    // Zulässige Parkdauer überprüfen
    if (minuten < 0 || minuten > 1440)
    {
        Console.WriteLine(
            "Die Parkdauer muss zwischen 0 und 1440 Minuten liegen.");

        continue;
    }

    // Kundenstatus abfragen
    string? kundenstatus;

    do
    {
        Console.Write("Registrierter Kunde (j/n): ");

        kundenstatus = Console.ReadLine()?.Trim().ToLowerInvariant();

        if (kundenstatus == null)
        {
            break;
        }

        if (kundenstatus != "j" && kundenstatus != "n")
        {
            Console.WriteLine("Bitte j oder n eingeben.");
        }

    } while (kundenstatus != "j" && kundenstatus != "n");

    if (kundenstatus == null)
    {
        break;
    }

    bool registriert = kundenstatus == "j";

    // Parkgebühr berechnen
    decimal gebuehr = BerechneGebuehr(
        minuten,
        registriert);

    // Berechnete Parkgebühr ausgeben
    Console.WriteLine();
    Console.WriteLine($"Parkgebühr: {gebuehr:F2} Euro");

    // Abrechnungsstatistik aktualisieren
    anzahlFahrzeuge++;
    gesamtEinnahmen += gebuehr;
}

// Durchschnittliche Parkgebühr berechnen
decimal durchschnitt = 0m;

if (anzahlFahrzeuge > 0)
{
    durchschnitt = gesamtEinnahmen / anzahlFahrzeuge;
}

// Abschließende Abrechnungsübersicht
Console.WriteLine();
Console.WriteLine("================================");
Console.WriteLine("      ABRECHNUNGSÜBERSICHT");
Console.WriteLine("================================");
Console.WriteLine();

Console.WriteLine(
    $"Abgefertigte Fahrzeuge: {anzahlFahrzeuge}");

Console.WriteLine(
    $"Gesamteinnahmen: {gesamtEinnahmen:F2} Euro");

Console.WriteLine(
    $"Durchschnittliche Parkgebühr: {durchschnitt:F2} Euro");

Console.WriteLine();
Console.WriteLine("Abrechnung beendet.");


// Methode zur Berechnung der Parkgebühren
decimal BerechneGebuehr(int minuten, bool registriert)
{
    // Ungültige Parkdauer verhindern
    if (minuten < 0 || minuten > 1440)
    {
        throw new ArgumentOutOfRangeException(
            nameof(minuten),
            "Ungültige Parkdauer.");
    }

    decimal gebuehr;

    // Bis einschließlich 15 Minuten kostenlos
    if (minuten <= 15)
    {
        gebuehr = 0m;
    }

    // Bis einschließlich 60 Minuten Grundgebühr
    else if (minuten <= 60)
    {
        gebuehr = Grundgebuehr;
    }

    // Zusätzliche angefangene Stunden berechnen
    else
    {
        int weitereStunden =
            (int)Math.Ceiling((minuten - 60) / 60.0);

        gebuehr =
            Grundgebuehr +
            weitereStunden * WeitereStunde;
    }

    // Tageshöchstpreis berücksichtigen
    gebuehr = Math.Min(gebuehr, Tageshoechstpreis);

    // Rabatt für registrierte Kunden anwenden
    if (registriert)
    {
        gebuehr *= 1m - Kundenrabatt;
    }

    // Berechnete Parkgebühr zurückgeben
    return Math.Round(gebuehr, 2);
}
