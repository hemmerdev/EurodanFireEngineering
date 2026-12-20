# EURODAN Fire Engineering

Vejledning til opsætning og kørsel af det afleverede eksamensprojekt.

Applikationen er en C# WPF-prototype til administration af EURODANs projekter, kunder, bygninger og brandtekniske problemstillinger. Den tilhørende rapport indeholder krav, analyse, design og evaluering.

## Forudsætninger

- Windows.
- .NET 10 SDK.
- Visual Studio 2026 med **.NET desktop development** installeret. [Kompatibilitet mellem .NET og Visual Studio](https://learn.microsoft.com/en-us/dotnet/core/porting/versioning-sdk-msbuild-vs).
- SQL Server Database Engine.
- SQL Server Management Studio (SSMS).

Databaseforbindelsen bruger Windows Authentication. Windows-kontoen, som bruges til at køre opsætningsscripts, skal have rettighed til at oprette databasen og dens objekter.

## 1. Opsæt databasen

Pak den afleverede ZIP-fil med kildekoden ud, før løsningen åbnes.

Opret forbindelse i SSMS til den SQL Server-instans, som applikationen skal bruge. Åbn og kør følgende scripts fra `Eurodan.Database/Scripts`:

1. **`01_FullDatabaseSetup.sql` - påkrævet.**  
   Opretter `EurodanDB` med tabeller, constraints, stored procedures, views og en trigger til logning af arkivering. Scriptet indsætter også de 16 foruddefinerede bygningsklasser.

2. **`02_SeedTestData.sql` - valgfrit, men anbefalet til afprøvning.**  
   Tilføjer fiktive demonstrationsdata: 40 projekter, 20 kunder, 20 bygninger og 20 brandtekniske problemstillinger. Projekterne omfatter både aktive og arkiverede eksempler.

**Kun scripts `01` og `02` bruges til almindelig opsætning.** De øvrige scripts er separate hjælpeværktøjer, som beskrives nedenfor. Filerne i `Legacy Scripts` skal ikke køres.

Vejledningen forudsætter en ny database. Script `01` kan køres igen, men opdaterer ikke automatisk ældre versioner af databasestrukturen.

## 2. Konfigurer databaseforbindelsen

Kopiér `appsettings.example.json` i `Eurodan.WPF`, og navngiv kopien **`appsettings.json`**. Hvis filen allerede findes, opdateres den i stedet.

Den medfølgende konfiguration er:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=EurodanDB;Integrated Security=True;TrustServerCertificate=True;Connection Timeout=5;"
  }
}
```

Ændr `Server`, så den svarer til den SQL Server-instans, der bruges i SSMS. Behold `Database=EurodanDB`.

`Integrated Security=True` betyder, at den aktuelle Windows-konto bruges til forbindelsen. Applikationen kræver ikke et separat login.

## 3. Byg og start applikationen

1. Åbn `EurodanFireEngineering.slnx` i Visual Studio.
2. Højreklik på **Eurodan.WPF** i Solution Explorer, og vælg **Set as Startup Project**.
3. Byg løsningen med **Build → Build Solution**.
4. Start applikationen med **F5** eller **Ctrl+F5**.

## 4. Kontrollér opsætningen

- Åbn **Project Overview**. Hvis script `02` er kørt, bør demonstrationsprojekterne blive vist.
- Aktive projekter vises som standard. Markér **Show archived projects** for også at vise de arkiverede eksempler.
- Åbn projektformularen, og kontrollér, at bygningsklasserne er tilgængelige.
- Uden demonstrationsdata skal der først registreres en kunde og en bygning, før et projekt kan oprettes.

Beløb bruger australsk talformat med punktum som decimaltegn og valgfrit komma som tusindtalsseparator, eksempelvis `1234.56` eller `1,234.56`.

## 5. Kør de automatiserede tests

1. Byg løsningen.
2. Åbn **Test → Test Explorer**.
3. Vælg **Run All Tests**, og kontrollér resultaterne.

Testene bruger fake repositories og kræver derfor ikke en kørende SQL Server-database. De udfører ikke de faktiske SQL-stored procedures, views, constraints eller triggers.

## 6. Øvrige databasescripts

Disse scripts er valgfrie og er ikke en del af applikationens opstart.

| Script | Formål |
|---|---|
| `03_ResetData.sql` | **Sletter alle projekter, kunder, bygninger, brandtekniske problemstillinger, tilknytninger og arkiveringshistorik.** Bevarer bygningsklasser og databasestrukturen. |
| `04_BackupDatabase.sql` | Opretter `EurodanDB_Backup.bak` i SQL Servers standardmappe til backup. Erstatter tidligere backupindhold i denne fil. |
| `05_RestoreDatabase.sql` | Gendanner backuppen som en separat database med navnet `EurodanDB_Restore` og separate data- og logfiler. |

Ved gendannelse skal backupfilen eksistere, og databasen `EurodanDB_Restore` må ikke allerede findes. Applikationen bruger fortsat `EurodanDB`.

Backup tages manuelt; der er ikke opsat automatisk backup.

## Udarbejdet af

- Andreas Hemmer
- Anika Fuglsang
- Emmerence Steffensen
- Kristoffer Hov