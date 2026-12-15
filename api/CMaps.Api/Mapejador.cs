using CMaps.Data.Entitats;
using CMaps.Data.Serveis;

namespace CMaps.Api;

// Pas d'entitat a DTO, escrit a mà en un sol lloc.
// Gràcies al lazy loading, lloc.Ressenyes, lloc.Zona o ressenya.Autor es carreguen quan s'hi accedeix.
public static class Mapejador
{
    public static LlocResumDTO ALlocResum(LlocPublic l) => new(
        l.LlocID, l.Nom, l.Latitud, l.Longitud, l.Tipus, l.EsGratuit, l.Accessible,
        NotaMitjana(l), l.Ressenyes.Count);

    // Mitjana dels 3 criteris de totes les ressenyes del lloc. null si no en té.
    private static double? NotaMitjana(LlocPublic l) =>
        l.Ressenyes.Count == 0 ? null : l.Ressenyes.Average(r => (r.Neteja + r.Olor + r.Privacitat) / 3.0);
    

    public static LlocDetallDTO ALlocDetall(LlocPublic l, Mitjanes m) => new(
        l.LlocID, l.Nom, l.Adreca, l.Tipus, l.EsGratuit, l.Preu,
        l.Accessible, l.TeCanviador, l.Unisex, l.Horari, l.Estat,
        l.DataAlta, l.Latitud, l.Longitud, l.ZonaId, l.Zona.Nom, l.IdCreador, l.Creador.NomUsuari,
        m.Global, m, l.Ressenyes.Count, new List<string>());

    public static RessenyaDTO ARessenya(Ressenya r) => new(
        r.IdRessenya, r.Neteja, r.Olor, r.Privacitat, r.Comentari, r.Data,
        AUsuari(r.Autor), 0, 0, null);

    // Usuari de la BD (l'autor d'una ressenya): els comptatges es llegeixen amb lazy loading
    public static UsuariDTO AUsuari(Usuari u) => new(
        u.UsuariID, u.NomUsuari, u.Karma, u.DataRegistre,
        u.Ressenyes.Count, u.LlocsCreats.Count);

    // Resum que ja porta els comptatges fets a SQL (UsuariService.Llistat)
    public static UsuariDTO AUsuariResum(UsuariResum r) => new(
        r.Usuari.UsuariID, r.Usuari.NomUsuari, r.Usuari.Karma, r.Usuari.DataRegistre,
        r.NumRessenyes, r.NumLlocsCreats);
}