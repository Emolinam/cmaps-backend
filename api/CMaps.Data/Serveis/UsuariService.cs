using CMaps.Data.Entitats;

namespace CMaps.Data.Serveis;

public record UsuariResum(Usuari Usuari, int NumRessenyes, int NumLlocsCreats);

public class UsuariService(CMapsContext ctx)
{
    // Els comptatges es fan a SQL dins del Select, sense carregar les ressenyes
    public List<UsuariResum> Llistat() =>
        ctx.Usuaris
            .OrderBy(u => u.UsuariID)
            .Select(u => new UsuariResum(u, u.Ressenyes.Count(), u.LlocsCreats.Count()))
            .ToList();

    // El farà servir l'API per validar la capçalera X-Usuari-Id
    public bool Existeix(int idUsuari) =>
        ctx.Usuaris.Any(u => u.UsuariID == idUsuari);
}