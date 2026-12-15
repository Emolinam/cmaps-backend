\# CMaps - Google Maps Llocs Públics



\*\*Variant de base de dades: B (SQLite)\*\*



La base de dades és el fitxer `\~/CMaps.db` (carpeta d'usuari, fora del repositori). Es crea sola amb el seed (`EnsureCreated`).



\## Com arrencar-ho

1\. Instal·la el SDK de .NET.

2\. Des de la carpeta `api`:

&#x20;  - Part 1 (consola): `dotnet run --project CMaps.Consola`

&#x20;  - Part 2 (API): `dotnet run --project CMaps.Api` i obre http://localhost:5080/swagger

