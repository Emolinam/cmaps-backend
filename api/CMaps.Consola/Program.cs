using CMaps.Data;
using CMaps.Data.Entitats;
using CMaps.Data.Excepcions;
using CMaps.Data.Serveis;

using var ctx = new CMapsContext();
ctx.Database.EnsureDeleted();   // cada execució parteix del seed
ctx.Database.EnsureCreated();   // taules + seed

var zones = new ZonaService(ctx);
var llocs = new LlocService(ctx);
var ressenyes = new RessenyaService(ctx);
var usuaris = new UsuariService(ctx);

void Titol(string text) => Console.WriteLine($"\n--- {text} ---");

string Num(double? valor) => valor.HasValue ? valor.Value.ToString("0.00") : "null";

// Funció recursiva: escriu una zona i, sagnades, les seves subzones (lazy loading)
void EscriuArbre(Zona z, int nivell)
{
    Console.WriteLine($"{new string(' ', nivell * 3)}- {z.Nom} ({z.Tipus})");
    foreach (var sub in z.Subzones.OrderBy(s => s.Nom))
        EscriuArbre(sub, nivell + 1);
}

void MostraLloc(int id)
{
    var l = llocs.Detall(id);
    var m = llocs.PuntuacioMitjana(id);
    Console.WriteLine($"{l.Nom} | zona: {l.Zona.Nom} | creador: {l.Creador.NomUsuari} | ressenyes: {l.Ressenyes.Count}");
    Console.WriteLine($"   neteja {Num(m.Neteja)} | olor {Num(m.Olor)} | privacitat {Num(m.Privacitat)} | global {Num(m.Global)}");
}

void Prova(string que, Action accio)
{
    try { accio(); Console.WriteLine($"{que}: no ha fallat!"); }
    catch (CMapsException e)
    { Console.WriteLine($"{que}: {e.GetType().Name} - {e.Message}"); }
}

// 1. Arbre de zones
Titol("Arbre de zones");
foreach (var arrel in zones.Arrels())
    EscriuArbre(arrel, 0);

// 2. Llistat de llocs amb cerca
Titol("Llocs que contenen 'parc'");
var resultat = llocs.Llistat(null, "parc", null, 1, 10);
Console.WriteLine($"Total: {resultat.Total}");
foreach (var l in resultat.Elements)
    Console.WriteLine($"- {l.Nom} ({l.Ressenyes.Count} ressenyes)");

// 3. Detall i mitjanes: un lloc amb ressenyes i un sense
Titol("Lloc amb ressenyes (2)");
MostraLloc(2);
Titol("Lloc sense ressenyes (5)");
MostraLloc(5);

// 4. Ressenya nova correcta, amb el karma abans i després
Titol("Ressenya nova correcta");
var autor = ctx.Usuaris.Find(2);
int karmaAbans = autor.Karma;
var nova = ressenyes.Afegir(1, 2, new Ressenya
    { Neteja = 4, Olor = 3, Privacitat = 5, Comentari = "Net i ben cuidat" });
Console.WriteLine($"Ressenya {nova.IdRessenya} afegida per {nova.Autor.NomUsuari}. Karma: {karmaAbans} -> {autor.Karma}");

// 5. Errors de Afegir
Titol("Errors de Afegir");
Prova("Duplicada", () => ressenyes.Afegir(10, 3, new Ressenya
    { Neteja = 4, Olor = 4, Privacitat = 4 }));
Prova("Lloc propi", () => ressenyes.Afegir(1, 1, new Ressenya
    { Neteja = 4, Olor = 4, Privacitat = 4 }));
Prova("Criteri fora de rang", () => ressenyes.Afegir(4, 3, new Ressenya
    { Neteja = 7, Olor = 3, Privacitat = 3 }));
Prova("Lloc inexistent", () => ressenyes.Afegir(999, 2, new Ressenya
    { Neteja = 4, Olor = 4, Privacitat = 4 }));
Prova("Lloc tancat", () => ressenyes.Afegir(9, 2, new Ressenya
    { Neteja = 4, Olor = 4, Privacitat = 4 }));

// 6. Ressenyes d'un lloc ordenades per millors
Titol("Ressenyes del lloc 2, ordenades per millors");
var delLloc = ressenyes.DeLloc(2, "millors", 1, 10);
Console.WriteLine($"Total: {delLloc.Total}");
foreach (var r in delLloc.Elements)
    Console.WriteLine($"- {r.Autor.NomUsuari}: {r.Neteja + r.Olor + r.Privacitat} punts | {r.Comentari}");

// 7. Usuaris amb comptatges
Titol("Usuaris");
foreach (var u in usuaris.Llistat())
    Console.WriteLine($"- {u.Usuari.NomUsuari} | karma {u.Usuari.Karma} | ressenyes {u.NumRessenyes} | llocs creats {u.NumLlocsCreats}");