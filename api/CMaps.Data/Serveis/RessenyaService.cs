using CMaps.Data.Entitats;
using CMaps.Data.Excepcions;
using Microsoft.EntityFrameworkCore;

namespace CMaps.Data.Serveis;

public class RessenyaService(CMapsContext ctx)
{
    public Ressenya Afegir(int idLloc, int idUsuari, Ressenya r)
    {
        // 1. El lloc i l'usuari han d'existir
        var lloc = ctx.Llocs.Find(idLloc)
            ?? throw new NoTrobatException($"No existeix el lloc {idLloc}");
        var usuari = ctx.Usuaris.Find(idUsuari)
            ?? throw new NoTrobatException($"No existeix l'usuari {idUsuari}");

        // 2. Un lloc TANCAT no es pot ressenyar
        if (lloc.Estat == Estat.TANCAT)
            throw new ConflicteException($"El lloc {idLloc} està tancat i no es pot ressenyar");

        // 3. No pots ressenyar un lloc creat per tu
        if (lloc.IdCreador == idUsuari)
            throw new ProhibitException("No pots ressenyar un lloc que has creat tu");

        // 4. Una sola ressenya per usuari i lloc (es comprova abans de desar: no esperem l'índex únic)
        if (ctx.Ressenyes.Any(x => x.LlocId == idLloc && x.IdUsuari == idUsuari))
            throw new ConflicteException($"Ja has ressenyat el lloc {idLloc}");

        // 5. Criteris entre 1 i 5
        if (r.Neteja < 1 || r.Neteja > 5 ||
            r.Olor < 1 || r.Olor > 5 ||
            r.Privacitat < 1 || r.Privacitat > 5)
            throw new DadesInvalidesException("Neteja, olor i privacitat han d'estar entre 1 i 5");

        // Una entitat creada amb "new" NO és un proxy: CreateProxy() en crea una que sí fa lazy loading
        var nova = ctx.Ressenyes.CreateProxy();
        nova.LlocId = idLloc;
        nova.IdUsuari = idUsuari;
        nova.Neteja = r.Neteja;
        nova.Olor = r.Olor;
        nova.Privacitat = r.Privacitat;
        nova.Comentari = r.Comentari;
        nova.Data = DateTime.UtcNow;
        nova.Autor = usuari;                 // l'usuari que ja hem carregat

        usuari.Karma += 2;                   // +2 de karma a l'autor

        ctx.Ressenyes.Add(nova);
        ctx.SaveChanges();                   // un sol SaveChanges: ressenya + karma
        return nova;
    }

    // Ressenyes d'un lloc, paginades. ordre: "recents" (per defecte), "millors" o "pitjors".
    public (List<Ressenya> Elements, int Total) DeLloc(int idLloc, string ordre, int pagina, int mida)
    {
        if (!ctx.Llocs.Any(l => l.LlocID == idLloc))
            throw new NoTrobatException($"No existeix el lloc {idLloc}");

        if (pagina < 1) pagina = 1;
        if (mida < 1) mida = 20;
        if (mida > 50) mida = 50;

        var query = ctx.Ressenyes.Where(r => r.LlocId == idLloc);
        int total = query.Count();

        // Nota global = suma dels 3 criteris (a SQL és més simple i l'ordre és el mateix)
        if (ordre == "millors")
            query = query.OrderByDescending(r => r.Neteja + r.Olor + r.Privacitat);
        else if (ordre == "pitjors")
            query = query.OrderBy(r => r.Neteja + r.Olor + r.Privacitat);
        else
            query = query.OrderByDescending(r => r.Data);   // recents (també per a valors desconeguts)

        var elements = query
            .Skip((pagina - 1) * mida)
            .Take(mida)
            .ToList();

        // L'autor de cada ressenya es carrega amb lazy loading
        return (elements, total);
    }
}