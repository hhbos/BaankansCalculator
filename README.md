Project: Baankans Calculator
Auteur: Henk Bos
Datum: 15-02-2026
Versie: 1.0
IDE / .NET: Visual Studio 2026 / .NET 10.0

Beschrijving

Dit Windows Forms-programma berekent de kans op een baan voor verschillende personen, op basis van hun opleiding en beroep. De berekening is random, en het programma laat zien hoe deze kansen worden berekend en weergegeven via voortgangsbalken en een zelfgemaakte terminal.
De applicatie gebruikt een SQLite database om data over personen, opleidingen en beroepen op te slaan. De database is aangemaakt en gevuld met 10 vooraf ingevulde records per tabel.

Database:
- De SQLite database bevat drie tabellen:
- Personen: bevat maximaal 10 personen.
- Opleidingen: bevat maximaal 10 opleidingen.
- Beroepen: bevat maximaal 10 beroepen.

Functionaliteit:
- Tabellen worden aangemaakt en gevuld via SQL scripts.
- Tijdens runtime kunnen personen toegevoegd, verwijderd en gewijzigd worden. De persoon wiens kansberekening bezig is, kan niet gewijzigd of verwijderd worden.
- Tijdens runtime kunnen opleidingen en beroepen toegevoegd worden.
- Er is een knop om de database volledig te resetten. Tijdens een kansberekening kan de database niet gereset worden.
- Foutafhandeling: errors zoals een corrupte database file of een missende database file worden netjes opgevangen en getoond aan de gebruiker via een foutmelding. Deze foutmeldingen worden ook getoond in de 'terminal'.

Gebruik:
- Ga naar de map: BaankansCalculator\BaankansCalculator\bin\Debug\net10.0-windows
- Dubbelklik op BaankansCalculator.exe om het programma te starten.

Voor elke persoon kan je:
- Een opleiding en een beroep kiezen.
- Klikken op Bereken Kans om de kans te berekenen.

Tijdens de berekening van een persoon:
- Bevriest het paneel van de persoon; de opleiding en het beroep van desbetreffende persoon kunnen niet worden gewijzigd.
- De button van de kansberekening in het paneel wordt vervangen door een voortgangsbalk.
- Boven de terminal begint de 'hoofd'voortgangsbalk te lopen. Deze voortgangsbalk eindigt wanneer de laatste berekening is geëindigd.
- De berekening gebeurt stapsgewijs met een random pauze tussen 100 en 1.000 milliseconden tussen stappen.
- De kans van opleiding en beroep wordt vermenigvuldigd om de totale kans op baan te berekenen en deze wordt gelogd in de terminal.
- De terminal toont automatisch de status van elke berekening.
- Personen, opleidingen en beroepen kunnen blijven worden toegevoegd terwijl andere berekeningen plaatsvinden.

De kansberekening gebruikt random waarden:
- Kans opleiding: 0.0 – 1.0.
- Kans beroep: 0.0 – 1.0.
- Totale kans op baan = kans opleiding × kans beroep × 100(%).
- De berekening wordt vertraagd met een random pauze, waardoor het proces realistisch tussen 10 en 100 seconden duurt per persoon.

Opmerkingen
- Zorg dat je Windows gebruikt dat compatibel is met .NET 10.0 (Windows).
- Het programma kan zowel de database als de interface volledig beheren tijdens runtime.
