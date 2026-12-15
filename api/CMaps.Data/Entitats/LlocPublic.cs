using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMaps.Data.Entitats;

public class LlocPublic
{
    [Key]
    public int LlocID { get; set; }

    [Required]
    [StringLength(80, MinimumLength = 3)]
    public string Nom { get; set; }

    [MaxLength(200)]
    public string Adreca { get; set; }

    public TipusLloc Tipus { get; set; }

    public bool EsGratuit { get; set; }

    // decimal(4,2): la precisió es posa amb HasPrecision(4, 2) a Fluent API. >= 0
    [Range(0, 99.99)]
    public decimal Preu { get; set; }

    public bool Accessible { get; set; }
    public bool TeCanviador { get; set; }
    public bool Unisex { get; set; }

    [MaxLength(50)]
    public string Horari { get; set; }

    public Estat Estat { get; set; } = Estat.ACTIU;

    public DateTime DataAlta { get; set; }

    // VARIANT B (SQLite): latitud i longitud
    public double Latitud { get; set; }
    public double Longitud { get; set; }

    // Zona -> LlocPublic: 1-N per INFERÈNCIA.
    // La FK es diu ZonaId (<navegació>Id): si es digués IdZona, EF crearia una columna oculta ZonaIdZona.
    public int ZonaId { get; set; }
    public virtual Zona Zona { get; set; }

    // Usuari -> LlocPublic (creador): 1-N amb DATA ANNOTATIONS ([ForeignKey]).
    // Amb [ForeignKey] la FK pot tenir qualsevol nom (IdCreador).
    public int IdCreador { get; set; }

    [ForeignKey("IdCreador")]
    public virtual Usuari Creador { get; set; }

    // LlocPublic -> Ressenya: 1-N per INFERÈNCIA (la FK és Ressenya.LlocId)
    public virtual List<Ressenya> Ressenyes { get; set; } = new();
}