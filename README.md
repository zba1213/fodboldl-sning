# Fodboldspillere

En enkel løsning til opgaven med C#, ASP.NET Core Web API, MSTest, SQLite og Vue.

## Sådan starter du

Du skal have .NET 9 SDK eller en nyere SDK, som kan bygge net9.0. Visual Studio skal også understøtte .NET 9, hvis du vil bruge det.

Åbn `Fodbold.sln` i Visual Studio og vælg `FodboldApi` som startprojekt. Du kan også åbne en terminal i denne mappe og skrive:

```powershell
dotnet run --project FodboldApi
```

- Swagger: http://localhost:5080/swagger
- Webside: http://localhost:5080/
- REST API: http://localhost:5080/api/players

Websiden skal have internetadgang for at hente Vue fra unpkg. Vue-versionen er fastsat i HTML-filen. Der skal ikke køres npm install.

Websiden bliver leveret som statiske filer fra API-projektet. Dens JavaScript arbejder kun med sit eget array og kalder ikke REST-servicen. Ændringer på websiden forsvinder, når siden genindlæses.

## Hvad ligger hvor?

| Opgave | Filer |
| --- | --- |
| 1: Model og repository med liste | `FodboldApi/Models/Player.cs`, `FodboldApi/Repositories/PlayersRepository.cs` |
| 2: MSTest | `FodboldApi.Tests/PlayersRepositoryTests.cs` |
| 3: REST og dependency injection | `FodboldApi/Controllers/PlayersController.cs`, `FodboldApi/Program.cs` |
| 4: CORS | `Program.cs`, controlleren og forklaringen nedenfor |
| 5: Webside | `FodboldApi/wwwroot/index.html`, `app.js`, `style.css` |
| 6: IPv4 og DHCP | `Forklaring.md` |
| 7: Database-repository | `FodboldApi/Repositories/PlayersDbRepository.cs` |
| 8: Vue-komponent | `app.js` og `index.html` |

Sletning i opgave 5d og opgave 8 er overstreget i PDF'en. De er taget med som ekstra funktioner. Tabellen er bevaret, og komponenterne vises nedenunder.

## Skift til database

I `FodboldApi/appsettings.json` ændrer du:

```json
"UseDatabase": true
```

Genstart derefter API'et. Programmet opretter `players.db` i projektmappen. Der skal ikke installeres en separat databaseserver eller køres et SQL-script. Startdata bliver indsat, første gang tabellen oprettes.

Med `false` bruges listen, som bliver nulstillet, når API'et genstartes. Med `true` bruges SQLite, som gemmer ændringerne i filen. Websidens array er uafhængigt af begge repositories.

## Kør test og mål coverage

```powershell
dotnet test Fodbold.sln
dotnet test Fodbold.sln --collect:"XPlat Code Coverage" --settings coverage.runsettings --results-directory TestResults
```

MSTest-resultater kan også ses i Visual Studios Test Explorer. Coverage-filen hedder `coverage.cobertura.xml` og ligger i en undermappe under `TestResults`.

De syv fælles repository-tests køres hver to gange. `false` vælger listen, og `true` vælger databasen. Hertil kommer en test af databasepersistens og en test af `ToString()`, altså 16 testkørsler i alt. Databasetestene får hver sin midlertidige database, som slettes bagefter.

Ved kontrollen bestod alle 16 tests. Der blev målt 100 % line coverage (124/124 linjer) og 100 % branch coverage for **Models og Repositories**. Coverage-indstillingen afgrænser målingen til disse klasser. Tallet gælder ikke controller, opstart eller JavaScript. Høj coverage er heller ikke en garanti for, at alle tænkelige fejl er fundet.

## Afprøv selv i Swagger

1. Start API'et, og åbn Swagger-linket ovenfor.
2. Åbn `GET /api/Players`, tryk **Try it out** og **Execute**. Det skal give 200 og fire spillere på en ny liste.
3. Prøv `GET /api/Players/{id}` med 1 og derefter 999. Du skal få henholdsvis 200 og 404.
4. Prøv `POST /api/Players` med kroppen nedenfor. Du skal få 201, den nye spiller og en Location-header.
5. Hent spilleren med det id, som POST returnerede.
6. Slet den med `DELETE /api/Players/{id}`. Det skal give 200 og den slettede spiller. Hvis du sletter samme id igen, skal du få 404.
7. Prøv POST med tomt navn eller trøjenummer 0. Det skal give 400.

```json
{
  "name": "Testspiller",
  "country": "Danmark",
  "shirtNumber": 12
}
```

API'et bestemmer selv id, så det behøver du ikke sende med.

HTTP-kontrollen bekræftede GET 200, POST 201, DELETE 200, ukendt id 404, ugyldig POST 400 og CORS-preflight 204 med den tilladte origin. En anden origin fik ingen tilladelsesheader. Swagger UI og de statiske webfiler returnerede 200. JavaScript-filen er syntakskontrolleret, og appens metoder er kontrolleret for startdata, tilføjelse, sletning, validering og komponentregistrering. Manuel afprøvning i browseren udestår; følg trinene her i vejledningen.

En kopi af den målte coverage-fil ligger i `Dokumentation/coverage.cobertura.xml`.

## Afprøv websiden

1. Åbn webside-linket, og tryk **Vis alle spillere**. Tabellen og fire spillerkort skal dukke op.
2. Udfyld navn, land og trøjenummer, og tryk **Tilføj**. Spilleren skal vises begge steder.
3. Tryk **Slet** ud for en spiller. Både rækken og spillerkortet skal forsvinde.
4. Genindlæs siden. De fire oprindelige spillere skal være tilbage, fordi arrayet kun ligger i browserens hukommelse.

Læs `Forklaring.md` sammen med koden. Den forklarer valgene og teorien i et enkelt sprog.
