using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CMaps.Data.Entitats;

public class Zona
{
    // IdZona NO s'identifica com a clau (només Id o ZonaId): cal [Key]
    [Key]
    [JsonPropertyName("id")]
    public int IdZona { get; set; }

    [Required]
    [MaxLength(80)]
    public string Nom { get; set; }

    public TipusZona Tipus { get; set; }

    // Nullable: null = zona arrel (Catalunya).
    // La relació recursiva es configura amb Fluent API al CMapsContext.
    public int? IdZonaPare { get; set; }

    [JsonIgnore]
    public virtual Zona ZonaPare { get; set; }

    // Sense [JsonIgnore]: en serialitzar, el lazy loading carrega l'arbre sencer
    public virtual List<Zona> Subzones { get; set; } = new();

    // Zona -> LlocPublic: 1-N per INFERÈNCIA (la FK és LlocPublic.ZonaId)
    [JsonIgnore]
    public virtual List<LlocPublic> Llocs { get; set; } = new();
}