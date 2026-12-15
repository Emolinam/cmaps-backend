using System.ComponentModel.DataAnnotations;

namespace CMaps.Data.Entitats;

public class Ressenya
{
    [Key]
    public int IdRessenya { get; set; }

    // LlocPublic -> Ressenya: INFERÈNCIA. La FK ha de dir-se LlocId (<navegació>Id)
    public int LlocId { get; set; }
    public virtual LlocPublic Lloc { get; set; }

    // Usuari -> Ressenya: FLUENT API (CMapsContext), OnDelete(Restrict)
    public int IdUsuari { get; set; }
    public virtual Usuari Autor { get; set; }

    // Criteris de l'1 al 5. EF NO valida els [Range] en fer SaveChanges:
    // ho valida el servei (DadesInvalidesException)
    [Range(1, 5)] public int Neteja { get; set; }
    [Range(1, 5)] public int Olor { get; set; }
    [Range(1, 5)] public int Privacitat { get; set; }

    [MaxLength(500)]
    public string Comentari { get; set; }

    public DateTime Data { get; set; }
}