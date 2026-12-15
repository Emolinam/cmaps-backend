using CMaps.Data.Entitats;

namespace CMaps.Data.Serveis;
public class ZonaService(CMapsContext ctx)
{
    // Zones arrel, per al formulari d'alta de lloc.
    // No cal carregar l'arbre a mà: zona.Subzones fa la consulta quan la llegeixes (lazy loading).
    public List<Zona> Arrels() =>
        ctx.Zones.Where(z => z.IdZonaPare == null).ToList();
}