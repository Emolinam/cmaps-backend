using CMaps.Data.Entitats;
using Microsoft.EntityFrameworkCore;

namespace CMaps.Data;

// SEEDER: dades inicials que viuen al MODEL. Es crida des de OnModelCreating amb Seed.Aplicar(modelBuilder).
// REGLES DE HasData:
//  1. Totes les PK i FK s'escriuen A MÀ (IdZona = 3, IdZonaPare = 2...)
//  2. NO es poden posar navegacions (ZonaPare = catalunya NO funciona). Només ids.
//  3. Dates FIXES i en UTC (mai DateTime.UtcNow, o el seed canviaria a cada creació)
//  4. Ordre: primer el que no depèn de ningú (Zones, Usuaris), després el que té FK (Llocs, Ressenyes)
public class Seed
{
    public static void Aplicar(ModelBuilder mb)
    {
        // ZONES: Catalunya > Vallès Occidental > Sabadell i Terrassa > 3 barris cada un

        mb.Entity<Zona>().HasData(
            new Zona { IdZona = 1, Nom = "Catalunya", Tipus = TipusZona.PAIS },
            new Zona { IdZona = 2, Nom = "Vallès Occidental", Tipus = TipusZona.COMARCA, IdZonaPare = 1 },

            new Zona { IdZona = 3, Nom = "Sabadell", Tipus = TipusZona.MUNICIPI, IdZonaPare = 2 },
            new Zona { IdZona = 4, Nom = "Terrassa", Tipus = TipusZona.MUNICIPI, IdZonaPare = 2 },

            new Zona { IdZona = 5, Nom = "Centre Sabadell", Tipus = TipusZona.BARRI, IdZonaPare = 3 },
            new Zona { IdZona = 6, Nom = "Creu Alta", Tipus = TipusZona.BARRI, IdZonaPare = 3 },
            new Zona { IdZona = 7, Nom = "Can Llong", Tipus = TipusZona.BARRI, IdZonaPare = 3 },

            new Zona { IdZona = 8, Nom = "Centre Terrassa", Tipus = TipusZona.BARRI, IdZonaPare = 4 },
            new Zona { IdZona = 9, Nom = "Sant Llorenç", Tipus = TipusZona.BARRI, IdZonaPare = 4 },
            new Zona { IdZona = 10, Nom = "Sant Pere", Tipus = TipusZona.BARRI, IdZonaPare = 4 }
        );

        // usuaris >>> u1: 3 ressenyes -> 6 de karma | u2: 4 ressenyes -> 8 | u3: 4 ressenyes -> 8 | u4: 3 ressenyes -> 6 | u5: 4 ressenyes -> 8

        mb.Entity<Usuari>().HasData(
            new Usuari { UsuariID = 1, NomUsuari = "marta_sbd", Email = "marta@example.com",
                DataRegistre = new DateTime(2026, 6, 5, 10, 0, 0, DateTimeKind.Utc), Karma = 6 },
            new Usuari { UsuariID = 2, NomUsuari = "pep_terrassa", Email = "pep@example.com",
                DataRegistre = new DateTime(2026, 7, 9, 18, 30, 0, DateTimeKind.Utc), Karma = 8 },
            new Usuari { UsuariID = 3, NomUsuari = "violeta_valles", Email = "violeta@example.com",
                DataRegistre = new DateTime(2026, 5, 13, 9, 15, 0, DateTimeKind.Utc), Karma = 8 },
            new Usuari { UsuariID = 4, NomUsuari = "paco_mercat", Email = "paco@example.com",
                DataRegistre = new DateTime(2026, 8, 19, 12, 0, 0, DateTimeKind.Utc), Karma = 6 },
            new Usuari { UsuariID = 5, NomUsuari = "alba_parc", Email = "alba@example.com",
                DataRegistre = new DateTime(2026, 9, 24, 16, 45, 0, DateTimeKind.Utc), Karma = 8 }
        );

        // LLOCS PÚBLICS (12): Sabadell (1-5 i 12) i Terrassa (6-11). Creadors repartits (u1: 1,6,12 | u2: 2,7 | u3: 3,8 | u4: 4,9,11 | u5: 5,10) Corrdenades fetes per ia
        //  - Tipus: LAVABO, PRAT, BOSC, ESTACIO, GASOLINERA, VESTIDOR, PUBLIC
        //  - De pagament: 4, 8 | No accessibles: 3, 10 | PENDENT_REVISIO: 5 | TANCAT: 9 (per provar l'error de la demostració)
        mb.Entity<LlocPublic>().HasData(
            new LlocPublic { LlocID = 1, Nom = "Lavabos Plaça Sant Roc", Adreca = "Plaça de Sant Roc, Sabadell",
                Tipus = TipusLloc.LAVABO, EsGratuit = true, Preu = 0m, Accessible = true, TeCanviador = true,
                Unisex = true, Horari = "24h", Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 6, 12, 9, 12, 0, DateTimeKind.Utc),
                Latitud = 41.5463, Longitud = 2.1086, ZonaId = 5, IdCreador = 1 },

            new LlocPublic { LlocID = 2, Nom = "Jardins de l'Espai Cultura", Adreca = "Carrer d'en Font, 25, Sabadell",
                Tipus = TipusLloc.PRAT, EsGratuit = true, Preu = 0m, Accessible = true, TeCanviador = false,
                Unisex = false, Horari = "08:00-22:00", Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 7, 15, 10, 0, 0, DateTimeKind.Utc),
                Latitud = 41.5484, Longitud = 2.1066, ZonaId = 5, IdCreador = 2 },

            new LlocPublic { LlocID = 3, Nom = "Parc d'Odessa", Adreca = "Ronda d'Europa, Can Llong, Sabadell",
                Tipus = TipusLloc.BOSC, EsGratuit = true, Preu = 0m, Accessible = false, TeCanviador = false,
                Unisex = false, Horari = "Sempre obert", Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 6, 20, 11, 30, 0, DateTimeKind.Utc),
                Latitud = 41.5649, Longitud = 2.0853, ZonaId = 7, IdCreador = 3 },

            new LlocPublic { LlocID = 4, Nom = "Lavabos Estació Sabadell Centre", Adreca = "Estació de Sabadell Centre",
                Tipus = TipusLloc.ESTACIO, EsGratuit = false, Preu = 0.50m, Accessible = true, TeCanviador = false,
                Unisex = true, Horari = "05:00-24:00", Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 8, 27, 8, 20, 0, DateTimeKind.Utc),
                Latitud = 41.5481, Longitud = 2.1075, ZonaId = 5, IdCreador = 4 },

            new LlocPublic { LlocID = 5, Nom = "Gasolinera Repsol Creu Alta", Adreca = "Carretera de Prats de Lluçanès, 128, Sabadell",
                Tipus = TipusLloc.GASOLINERA, EsGratuit = true, Preu = 0m, Accessible = true, TeCanviador = false,
                Unisex = true, Horari = "06:00-23:00", Estat = Estat.PENDENT_REVISIO,
                DataAlta = new DateTime(2026, 10, 4, 14, 0, 0, DateTimeKind.Utc),
                Latitud = 41.5594, Longitud = 2.1039, ZonaId = 6, IdCreador = 5 },


            new LlocPublic { LlocID = 6, Nom = "Lavabos Plaça Vella", Adreca = "Plaça Vella, Terrassa",
                Tipus = TipusLloc.LAVABO, EsGratuit = true, Preu = 0m, Accessible = true, TeCanviador = true,
                Unisex = true, Horari = "24h", Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 7, 2, 9, 45, 0, DateTimeKind.Utc),
                Latitud = 41.5618, Longitud = 2.0105, ZonaId = 8, IdCreador = 1 },

            new LlocPublic { LlocID = 7, Nom = "Parc de Vallparadís", Adreca = "Parc de Vallparadís, Terrassa",
                Tipus = TipusLloc.PRAT, EsGratuit = true, Preu = 0m, Accessible = true, TeCanviador = false,
                Unisex = false, Horari = "Sempre obert", Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 8, 8, 17, 10, 0, DateTimeKind.Utc),
                Latitud = 41.5588, Longitud = 2.0135, ZonaId = 8, IdCreador = 2 },

            new LlocPublic { LlocID = 8, Nom = "Lavabos Estació Terrassa Rambla", Adreca = "Estació de Terrassa Rambla",
                Tipus = TipusLloc.ESTACIO, EsGratuit = false, Preu = 0.50m, Accessible = true, TeCanviador = false,
                Unisex = true, Horari = "05:00-24:00", Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 9, 5, 7, 55, 0, DateTimeKind.Utc),
                Latitud = 41.5645, Longitud = 2.0040, ZonaId = 8, IdCreador = 3 },

            new LlocPublic { LlocID = 9, Nom = "Vestidors Piscina Municipal Sant Llorenç", Adreca = "Carrer de Castellsapera, 7, Terrassa",
                Tipus = TipusLloc.VESTIDOR, EsGratuit = true, Preu = 0m, Accessible = true, TeCanviador = true,
                Unisex = true, Horari = "09:00-21:00", Estat = Estat.TANCAT,
                DataAlta = new DateTime(2026, 9, 18, 12, 0, 0, DateTimeKind.Utc),
                Latitud = 41.5843, Longitud = 2.0229, ZonaId = 9, IdCreador = 4 },

            new LlocPublic { LlocID = 10, Nom = "Parc del Nord", Adreca = "Carrer de Bartomeu Amat, Sant Pere, Terrassa",
                Tipus = TipusLloc.PRAT, EsGratuit = true, Preu = 0m, Accessible = false, TeCanviador = false,
                Unisex = false, Horari = "Sempre obert", Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 10, 22, 10, 30, 0, DateTimeKind.Utc),
                Latitud = 41.5736, Longitud = 2.0155, ZonaId = 10, IdCreador = 5 },

            new LlocPublic { LlocID = 11, Nom = "Lavabos Mercat de la Independència", Adreca = "Mercat de la Independència, Terrassa",
                Tipus = TipusLloc.PUBLIC, EsGratuit = true, Preu = 0m, Accessible = true, TeCanviador = false,
                Unisex = true, Horari = "08:00-20:00", Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 11, 9, 16, 40, 0, DateTimeKind.Utc),
                Latitud = 41.5652, Longitud = 2.0098, ZonaId = 8, IdCreador = 4 },

            new LlocPublic { LlocID = 12, Nom = "Lavabos Parc Taulí", Adreca = "Parc Taulí, Sabadell",
                Tipus = TipusLloc.LAVABO, EsGratuit = true, Preu = 0m, Accessible = true, TeCanviador = true,
                Unisex = true, Horari = "07:00-21:00", Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 12, 2, 8, 5, 0, DateTimeKind.Utc),
                Latitud = 41.5560, Longitud = 2.1062, ZonaId = 6, IdCreador = 1 }
        );

        // RESSENYES (18). Condicions:
        //  - Llocs sense ressenyes: 5 i 9 | Lloc amb 4 ressenyes: el 2
        //  - Lloc 1 (creat per 1) NO té ressenya de l'usuari 2: la demo/.http hi afegeix la seva

        mb.Entity<Ressenya>().HasData(
            // LLOC 1 (3 ressenyes)
            new Ressenya { IdRessenya = 1, LlocId = 1, IdUsuari = 3, Neteja = 5, Olor = 2, Privacitat = 4,
                Comentari = "Net com una patena, però l'ambientador de lavanda em va fer plorar. Vaig sortir més net que no pas vaig entrar.",
                Data = new DateTime(2026, 6, 18, 22, 47, 0, DateTimeKind.Utc) },
            new Ressenya { IdRessenya = 2, LlocId = 1, IdUsuari = 4, Neteja = 4, Olor = 3, Privacitat = 1,
                Comentari = "La porta té vida pròpia: s'obre quan vol. Vaig fer amistat amb un senyor que passava pel carrer. Ara ens escrivim.",
                Data = new DateTime(2026, 9, 2, 8, 13, 0, DateTimeKind.Utc) },
            new Ressenya { IdRessenya = 3, LlocId = 1, IdUsuari = 5, Neteja = 3, Olor = 4, Privacitat = 3,
                Comentari = "Aprovat just, com la selectivitat: ni fu ni fa, però m'hi vaig sentir com a casa.",
                Data = new DateTime(2026, 10, 11, 17, 29, 0, DateTimeKind.Utc) },

            // LLOC 2 (4 ressenyes; sumes 12 / 15 / 7 / 9)
            new Ressenya { IdRessenya = 4, LlocId = 2, IdUsuari = 1, Neteja = 4, Olor = 5, Privacitat = 3,
                Comentari = "Vaig anar a llegir un llibre i vaig acabar jutjant en silenci els gossos del veïnat. Molt recomanable.",
                Data = new DateTime(2026, 7, 22, 13, 5, 0, DateTimeKind.Utc) },
            new Ressenya { IdRessenya = 5, LlocId = 2, IdUsuari = 3, Neteja = 5, Olor = 5, Privacitat = 5,
                Comentari = "El meu lloc favorit per no fer res amb dignitat. Cinc estrelles i una migdiada inclosa.",
                Data = new DateTime(2026, 8, 4, 16, 52, 0, DateTimeKind.Utc) },
            new Ressenya { IdRessenya = 6, LlocId = 2, IdUsuari = 4, Neteja = 2, Olor = 3, Privacitat = 2,
                Comentari = "Un nen em va robar el bocata i encara el busco. Neteja regular, venjança pendent.",
                Data = new DateTime(2026, 9, 14, 12, 30, 0, DateTimeKind.Utc) },
            new Ressenya { IdRessenya = 7, LlocId = 2, IdUsuari = 5, Neteja = 4, Olor = 1, Privacitat = 4,
                Comentari = "Un banc perfecte i unes vistes boniques... i una olor que no sé si era de la sèquia o del meu futur.",
                Data = new DateTime(2026, 11, 3, 9, 41, 0, DateTimeKind.Utc) },

            // LLOC 3 (2 ressenyes)
            new Ressenya { IdRessenya = 8, LlocId = 3, IdUsuari = 1, Neteja = 2, Olor = 5, Privacitat = 5,
                Comentari = "Olor de pi i camins de cabra. Hi vaig anar amb sabatilles blanques; ja no ho són. Vull tornar.",
                Data = new DateTime(2026, 6, 29, 11, 20, 0, DateTimeKind.Utc) },
            new Ressenya { IdRessenya = 9, LlocId = 3, IdUsuari = 2, Neteja = 3, Olor = 4, Privacitat = 5,
                Comentari = "Em vaig perdre només tres vegades, rècord personal. Un senyor amb bastons em va indicar la sortida per pietat.",
                Data = new DateTime(2026, 7, 27, 15, 8, 0, DateTimeKind.Utc) },

            // LLOC 4 (2 ressenyes)
            new Ressenya { IdRessenya = 10, LlocId = 4, IdUsuari = 1, Neteja = 1, Olor = 2, Privacitat = 2,
                Comentari = "Pagar cinquanta cèntims per això? El bitllet de tornada em va costar menys i feia més bona olor.",
                Data = new DateTime(2026, 9, 9, 7, 36, 0, DateTimeKind.Utc) },
            new Ressenya { IdRessenya = 11, LlocId = 4, IdUsuari = 2, Neteja = 3, Olor = 2, Privacitat = 1,
                Comentari = "Privacitat? Només si ets un ninja. Vaig sortir amb tres noves amistats i cap ganes de repetir.",
                Data = new DateTime(2026, 10, 19, 20, 14, 0, DateTimeKind.Utc) },

            // LLOC 6 (2 ressenyes)
            new Ressenya { IdRessenya = 12, LlocId = 6, IdUsuari = 2, Neteja = 4, Olor = 4, Privacitat = 3,
                Comentari = "En ple agost, i dins feia més fresca que a casa meva. Ja m'hi quedo a viure, si no hi ha cua.",
                Data = new DateTime(2026, 7, 30, 10, 2, 0, DateTimeKind.Utc) },
            new Ressenya { IdRessenya = 13, LlocId = 6, IdUsuari = 5, Neteja = 3, Olor = 4, Privacitat = 3,
                Comentari = "Nit de Halloween i l'únic fantasma era el del paper higiènic: no n'hi havia. Per sort duia mocadors.",
                Data = new DateTime(2026, 10, 31, 23, 18, 0, DateTimeKind.Utc) },

            // LLOC 7 (1 ressenya)
            new Ressenya { IdRessenya = 14, LlocId = 7, IdUsuari = 3, Neteja = 3, Olor = 4, Privacitat = 4,
                Comentari = "Molta ombra i molt de pati per fer migdiades. Un ciclista va cridar 'esquerra!' i jo vaig anar a la dreta. Sense rancor.",
                Data = new DateTime(2026, 8, 23, 18, 22, 0, DateTimeKind.Utc) },

            // LLOC 8 (1 ressenya)
            new Ressenya { IdRessenya = 15, LlocId = 8, IdUsuari = 5, Neteja = 2, Olor = 1, Privacitat = 3,
                Comentari = "Entro pel tren i surto per cames. Posaria zero estrelles, però el sistema m'obliga a posar-ne una.",
                Data = new DateTime(2026, 10, 28, 6, 48, 0, DateTimeKind.Utc) },

            // LLOC 10 (1 ressenya)
            new Ressenya { IdRessenya = 16, LlocId = 10, IdUsuari = 3, Neteja = 4, Olor = 5, Privacitat = 2,
                Comentari = "Silenci total... fins que un veí va començar a cantar òpera des del balcó. Concert gratuït, privacitat dubtosa.",
                Data = new DateTime(2026, 11, 14, 19, 10, 0, DateTimeKind.Utc) },

            // LLOC 11 (1 ressenya)
            new Ressenya { IdRessenya = 17, LlocId = 11, IdUsuari = 2, Neteja = 5, Olor = 3, Privacitat = 4,
                Comentari = "Vaig anar a comprar tomàquets i vaig acabar fent una visita guiada als lavabos. Net, i amb paradista que et recomana l'enciam.",
                Data = new DateTime(2026, 11, 27, 11, 55, 0, DateTimeKind.Utc) },

            // LLOC 12 (1 ressenya)
            new Ressenya { IdRessenya = 18, LlocId = 12, IdUsuari = 4, Neteja = 5, Olor = 5, Privacitat = 4,
                Comentari = "Tan nets que gairebé em fa vergonya entrar-hi. Si hi hagués sofà, no en sortiria fins a Reis.",
                Data = new DateTime(2026, 12, 10, 14, 26, 0, DateTimeKind.Utc) }
        );
    }
}