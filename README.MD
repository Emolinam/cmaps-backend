\# CMaps - Google Maps Llocs Públics



Minipràctica d'Accés a Dades (BA2 - Entity Framework).



\*\*Variant de base de dades: B (SQLite)\*\*



La base de dades és el fitxer `CMaps.db` a la carpeta d'usuari (fora del repositori).

No es puja a git: es crea sola amb el seed (`EnsureCreated`).



\## Requisits

\- SDK de .NET 11



\## Com arrencar-ho de zero

1\. Clona el repositori i entra a la carpeta `api`.

2\. Part 1 (Entity Framework, consola):

&#x20;  `dotnet run --project CMaps.Consola`

&#x20;  Crea la base de dades amb el seed i mostra la demostració.

3\. Part 2 (Web API):

&#x20;  `dotnet run --project CMaps.Api`

&#x20;  Arrenca l'API a http://localhost:5080 (Swagger a http://localhost:5080/swagger).

&#x20;  Les peticions de prova són a `CMaps.Api/CMaps.Api.http`.



Si vols tornar a començar amb les dades del seed, esborra `\~/CMaps.db`.

