# Forklaring til løsningen

## Opgave 1: Model og liste

`Player` er en modelklasse. Den beskriver de oplysninger, der hører til en fodboldspiller: `Id`, `Name`, `Country` og `ShirtNumber`.

Id og trøjenummer er heltal. Navn og land er tekst. `ToString()` laver en tekst med spillerens oplysninger, som for eksempel kan bruges, når man undersøger et objekt under debugging.

`PlayersRepository` opbevarer spillerne i en `List<Player>`. Jeg har en variabel `_nextId`, som starter på 1. Når `Add` bliver kaldt, får spilleren dette id, og derefter tælles variablen op. Derfor bestemmer repository-klassen id, også hvis der allerede stod et id på objektet.

`GetAll()` returnerer en ny liste med spillerne. Hvis nogen fjerner en spiller fra den returnerede liste, fjerner de dermed ikke spilleren fra repository-listen. Objekterne inde i listen er stadig de samme objekter; det er ikke en dyb kopi.

`GetById()` bruger `Find` til at lede efter et id. Den returnerer `null`, hvis spilleren ikke findes. Spørgsmålstegnet i `Player?` betyder, at resultatet godt må være null.

`Delete()` finder først spilleren. Hvis den ikke findes, returneres null. Ellers fjernes den fra listen, og den slettede spiller returneres.

## Opgave 2: Unit tests

Testene undersøger både de tilfælde, hvor spilleren findes, og de tilfælde, hvor den mangler. De kontrollerer også startdata, automatisk id, tilføjelse, sletning og en tom samling.

En test består typisk af tre dele: Først gør man objekterne klar, så kalder man metoden, og til sidst kontrollerer man resultatet med `Assert`.

For eksempel kontrollerer `Add_AssignsIdAndSavesAllProperties`, at et indsendt id på 99 bliver erstattet af 5. Testen henter også spilleren igen og sammenligner oplysningerne. Det er ikke nok kun at kontrollere, at metoden returnerer et objekt.

`[DataRow(false)]` og `[DataRow(true)]` betyder, at den samme testmetode kører med både liste og database. Begge klasser implementerer interfacet `IPlayersRepository`, så testen kan kalde de samme metoder på dem.

Databasetestene bruger en rigtig SQLite-database. De tester derfor også samspillet mellem repository og database og kan mere præcist kaldes integrationstests. De er skrevet med MSTest ligesom listetestene.

## Opgave 3: REST-controller

Controlleren modtager HTTP-kald og bruger repository-klassen til at arbejde med data.

| Kald | Betydning | Svar |
| --- | --- | --- |
| GET `/api/players` | Hent alle spillere | 200 OK, også hvis listen er tom |
| GET `/api/players/1` | Hent spiller 1 | 200 OK eller 404 Not Found |
| POST `/api/players` | Tilføj en spiller | 201 Created eller 400 Bad Request |
| DELETE `/api/players/1` | Slet spiller 1 | 200 OK eller 404 Not Found |

DELETE returnerer 200, fordi opgaven beder om, at den slettede spiller returneres. 204 bruges normalt, når svaret ikke har en body.

`CreatedAtAction` giver et svar med status 201 og en Location-header, der peger på den nye spiller.

Dependency injection betyder her, at controlleren får sit repository i konstruktøren. Den opretter det ikke selv med `new`. I `Program.cs` vælger jeg, hvilken implementering der skal bruges.

Jeg bruger `AddSingleton`, så der er én repository-instans i applikationen. Det er nødvendigt for denne liste-løsning, fordi listen ellers kunne blive oprettet på ny ved hvert kald. Listen er en simpel skoleløsning uden beskyttelse mod samtidige skrivninger; den er ikke lavet som en færdig service til mange samtidige brugere.

## Opgave 4: CORS

CORS handler om JavaScript i browseren, som vil læse svar fra en anden origin. En origin består af protokol, værtsnavn og port. `http://localhost:5500` og `http://localhost:5080` har forskellige origins, fordi portene er forskellige.

CORS sættes op på API'et. Her tillader politikken `Webside` kald fra `http://localhost:5500` og `http://127.0.0.1:5500`. Controlleren anvender politikken med `[EnableCors("Webside")]`.

Det ville være relevant, hvis en webside på port 5500 skulle hente spillerdata fra API'et på port 5080. Browseren kan først sende et OPTIONS-kald, kaldet en preflight, for at undersøge, om det egentlige kald er tilladt.

I opgave 5 arbejder websiden kun med sit eget array, så den har ikke brug for CORS til spillerdata. Når Swagger og API'et har samme origin, behøver deres indbyrdes kald heller ikke CORS.

CORS er ikke login eller adgangskontrol til databasen. Andre programmer kan stadig sende HTTP-kald uden at være begrænset af browserens CORS-regler. Se [Microsofts forklaring af CORS](https://learn.microsoft.com/en-us/aspnet/core/security/cors).

## Opgave 5: Webside

HTML beskriver sidens indhold. CSS bruges til farver, afstand og tabellen. JavaScript indeholder data og funktioner, og Vue sørger for, at siden følger ændringerne i data.

Arrayet `players` indeholder de fire spillere som objekter med JSON-felter. Det er lokal JavaScript-data og hentes ikke fra API'et.

`showPlayers` starter som false. Knappen sætter den til true, og `v-if` viser derefter listen. `v-for` laver en tabelrække for hver spiller. `:key="player.id"` hjælper Vue med at genkende den enkelte række.

`v-model` forbinder et inputfelt med en variabel. `.number` forsøger at omsætte feltets værdi til et tal. `@submit.prevent` kalder `addPlayer` uden en almindelig formularindsendelse, som ville genindlæse siden.

Tilføjelse bruger `push`. Sletning bruger `filter` til at lave et nyt array uden det valgte id. `nextId` sørger for et nyt id, også efter en spiller er blevet slettet.

## Opgave 6: IPv4-adresser

En IPv4-adresse er en logisk adresse, som bruges, når data skal sendes mellem enheder på et IP-netværk. En enhed kan have flere netværksforbindelser og dermed flere IP-adresser.

En IPv4-adresse består af 32 bit. Den skrives normalt som fire tal adskilt af punktummer, for eksempel `192.168.1.25`. Hvert tal kaldes en oktet og består af 8 bit. Derfor kan hvert tal være fra 0 til 255.

En subnetmaske eller præfikslængde fortæller, hvilken del der er netværksdelen. Eksempelvis betyder `192.168.1.25/24`, at de første 24 bit er netværksdelen. Masken er `255.255.255.0`, og netværket er `192.168.1.0/24`. I dette almindelige subnet er `.0` netværksadressen, og `.255` er broadcastadressen. Det er altså masken, der afgør opdelingen, ikke altid de første tre tal.

Følgende områder er reserveret til private netværk:

| Område | CIDR |
| --- | --- |
| 10.0.0.0 til 10.255.255.255 | 10.0.0.0/8 |
| 172.16.0.0 til 172.31.255.255 | 172.16.0.0/12 |
| 192.168.0.0 til 192.168.255.255 | 192.168.0.0/16 |

Private adresser kan genbruges på forskellige private netværk og routes ikke som almindelige destinationsadresser på det offentlige internet. En hjemmerouter bruger typisk NAT til at oversætte mellem private adresser og en offentlig adresse. Hele `172.x.x.x`-området er ikke privat; det gælder kun området i tabellen. Områderne er beskrevet i [RFC 1918](https://www.rfc-editor.org/rfc/rfc1918).

DHCP står for Dynamic Host Configuration Protocol. Det giver automatisk en klient en IP-konfiguration, så brugeren ikke behøver at skrive den ind manuelt. DHCP-serveren kan for eksempel være hjemmets router. Den kan uddele IP-adresse, subnetmaske, default gateway og DNS-server.

Den normale første tildeling kan huskes som DORA:

1. **Discover:** Klienten sender en forespørgsel for at finde en DHCP-server. Den har endnu ikke en brugbar adresse og bruger typisk broadcast.
2. **Offer:** Serveren tilbyder en ledig IP-adresse og andre indstillinger.
3. **Request:** Klienten beder om at få det valgte tilbud.
4. **Acknowledge:** Serveren bekræfter tildelingen.

Adressen tildeles i en periode, som kaldes en lease. Klienten forsøger at forny den, før perioden udløber. DHCP bruger UDP-port 67 på serveren og 68 på klienten. En DHCP-relay kan videresende forespørgsler til en server på et andet netværk. Protokollen er beskrevet i [RFC 2131](https://www.rfc-editor.org/rfc/rfc2131).

## Opgave 7: Repository med database

`PlayersDbRepository` er en selvstændig klasse. Den oprindelige listeklasse bruges stadig, når `UseDatabase` er false.

Jeg bruger SQLite, som gemmer databasen i en fil. Tabellen har de samme fire oplysninger som modellen. `Id INTEGER PRIMARY KEY AUTOINCREMENT` sørger for id i databasen. `Add` læser det nye id med `last_insert_rowid()` på samme forbindelse.

SQL-kaldene bruger parametre, for eksempel `$name`. På den måde bliver indtastningen behandlet som en værdi. Et navn med en apostrof bliver derfor heller ikke læst som en del af SQL-koden.

`using var` sørger for, at forbindelser og readers bliver lukket, når metoden slutter. `ReadPlayer` samler oversættelsen fra en databaserække til et Player-objekt, så de fire assignments ikke skal gentages.

Startdata indsættes kun, når tabellen bliver oprettet. Hvis alle spillere bliver slettet, skal de ikke komme tilbage bare ved en genstart. En ekstra test kontrollerer både dette og, at ændringer kan læses af en ny repository-instans.

## Opgave 8: Vue-komponent, ekstra

`player-card` er en komponent, der viser én spiller. Den modtager spilleren fra den overordnede side gennem en prop med navnet `player`.

HTML-siden bruger `v-for` til at oprette et spillerkort for hvert objekt og sender det ind med `:player="player"`. Komponenten bruger samme array som tabellen. Derfor følger begge visninger med, når en spiller tilføjes eller slettes. Se [Vue-dokumentationen om komponenter og props](https://vuejs.org/guide/essentials/component-basics.html).

## Spørgsmål du skal kunne forklare

- Hvorfor bestemmer repository-klassen id og ikke brugeren?
- Hvad betyder `Player?`, og hvad gør controlleren, hvis resultatet er null?
- Hvorfor skal listen leve på tværs af HTTP-kald?
- Hvad er forskellen på 200, 201, 400 og 404?
- Hvordan kan de samme tests bruges til to forskellige klasser?
- Hvor gemmes spillerne i henholdsvis websiden, liste-repository og database-repository?
- Hvornår er CORS relevant, og hvorfor kræver denne webside ikke CORS til spillerdata?
- Hvad sker der i de fire trin i DHCP?
