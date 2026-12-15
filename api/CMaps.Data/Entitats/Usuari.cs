using System.ComponentModel.DataAnnotations;

namespace CMaps.Data.Entitats;

public class Usuari
{
    [Key]
    public int UsuariID { get; set; }

    // 3-30 caràcters. L'índex únic es configura amb Fluent API (CMapsContext)
    [Required]
    [StringLength(30, MinimumLength = 3)]
    public string NomUsuari { get; set; }

    // màx. 100, format email. L'índex únic és a Fluent API (CMapsContext)
    [Required]
    [MaxLength(100)]
    [EmailAddress]
    public string Email { get; set; }

    // Sempre en UTC (el CMapsContext ho converteix amb UtcConverter)
    public DateTime DataRegistre { get; set; }

    // Per defecte 0 (HasDefaultValue al CMapsContext). +2 per cada ressenya escrita
    public int Karma { get; set; }

    // Relacions
    public virtual List<LlocPublic> LlocsCreats { get; set; } = new();
    public virtual List<Ressenya> Ressenyes { get; set; } = new();
}