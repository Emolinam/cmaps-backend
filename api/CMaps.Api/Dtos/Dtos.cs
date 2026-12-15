using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using CMaps.Data.Entitats;
using CMaps.Data.Serveis;

namespace CMaps.Api;

//sortida
public record LlocResumDTO(
    int Id, string Nom, double Latitud, double Longitud,
    TipusLloc Tipus, bool EsGratuit, bool Accessible,
    double? NotaMitjana, int NumRessenyes);

// Combina taules (zona, creador) i porta camps calculats (notaMitjana, mitjanes).
// Mentre no hi hagi etiquetes: etiquetes és [].
public record LlocDetallDTO(
    int Id, string Nom, string? Adreca, TipusLloc Tipus, bool EsGratuit, decimal Preu,
    bool Accessible, bool TeCanviador, bool Unisex, string? Horari, Estat Estat,
    DateTime DataAlta, double Latitud, double Longitud,
    int IdZona, string NomZona, int IdCreador, string NomCreador,
    double? NotaMitjana, Mitjanes Mitjanes, int NumRessenyes, List<string> Etiquetes);

// Mentre no hi hagi vots: votsUtil i votsNoUtil per defectre son 0 i elMeuVot és null.
public record RessenyaDTO(
    int Id, int Neteja, int Olor, int Privacitat, string? Comentari, DateTime Data,
    UsuariDTO Autor, int VotsUtil, int VotsNoUtil, bool? ElMeuVot);

// No porta l'email (amaga dades)
public record UsuariDTO(
    int Id, string NomUsuari, int Karma, DateTime DataRegistre,
    int NumRessenyes, int NumLlocsCreats);

// Cap propietat es pot dir com el tipus (Pagina): li posem un altre nom
// i diem com surt al JSON
public record Pagina<T>(
    [property: JsonPropertyName("pagina")] int NumPagina,
    int Mida, int Total, List<T> Elements);

//  Entrada (una classe, no un record: així els errors de validació surten en camelCase) 

public class RessenyaCreateDTO
{
    [Range(1, 5)] public int Neteja { get; set; }
    [Range(1, 5)] public int Olor { get; set; }
    [Range(1, 5)] public int Privacitat { get; set; }
    [MaxLength(500)] public string? Comentari { get; set; }
}