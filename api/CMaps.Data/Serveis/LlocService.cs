using CMaps.Data.Entitats;
using CMaps.Data.Excepcions;
using Microsoft.EntityFrameworkCore;

namespace CMaps.Data.Serveis;

// Mitjanes d'un lloc. Tot null si el lloc no té ressenyes.
public record Mitjanes(double? Neteja, double? Olor, double? Privacitat, double? Global);

// Tota la lògica dels llocs. Treballa amb ENTITATS, no amb DTOs.
public class LlocService(CMapsContext ctx)
{
    // Llistat amb filtres opcionals i paginació.
    // Retorna els elements de la pàgina i el total (abans de paginar).
    public (List<LlocPublic> Elements, int Total) Llistat(
        int? idZona, string cerca, TipusLloc? tipus, int pagina, int mida)
    {
        // Valors fora de rang: no donem error, els corregim
        if (pagina < 1) pagina = 1;
        if (mida < 1) mida = 20;
        if (mida > 50) mida = 50;

        // IQueryable: cada Where afegeix una condició al SQL
        var query = ctx.Llocs.AsQueryable();
        if (idZona.HasValue) query = query.Where(l => l.ZonaId == idZona.Value);
        if (cerca != null)
            query = query.Where(l => EF.Functions.Like(l.Nom, $"%{cerca}%"));
        if (tipus.HasValue) query = query.Where(l => l.Tipus == tipus.Value);

        int total = query.Count();               // SELECT COUNT(*) ... WHERE ...
        var elements = query
            .OrderBy(l => l.Nom)
            .Skip((pagina - 1) * mida)           // la paginació també es fa a SQL
            .Take(mida)
            .ToList();

        // Les ressenyes de cada lloc es carreguen amb lazy loading quan s'hi accedeix
        return (elements, total);
    }

    // Mai retornem null per amagar un error: si no existeix, excepció.
    // La zona, el creador i les ressenyes es carreguen amb lazy loading.
    public LlocPublic Detall(int idLloc) =>
        ctx.Llocs.Find(idLloc)
        ?? throw new NoTrobatException($"No existeix el lloc {idLloc}");

    // Mitjanes a SQL. (double?) fa que Average retorni null (i no una excepció) si no hi ha files.
    public Mitjanes PuntuacioMitjana(int idLloc)
    {
        var ressenyes = ctx.Ressenyes.Where(r => r.LlocId == idLloc);

        double? neteja = ressenyes.Average(r => (double?)r.Neteja);
        double? olor = ressenyes.Average(r => (double?)r.Olor);
        double? privacitat = ressenyes.Average(r => (double?)r.Privacitat);

        // Global = mitjana dels 3 criteris (null si no hi ha ressenyes)
        double? global = null;
        if (neteja != null) global = (neteja + olor + privacitat) / 3;

        return new Mitjanes(neteja, olor, privacitat, global);
    }
}