using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CMaps.Data;

// Guarda les dates en UTC i les llegeix marcades com a UTC (per això surt la Z al JSON)
public class UtcConverter : ValueConverter<DateTime, DateTime>
{
    public UtcConverter() : base(
        v => v.ToUniversalTime(),                        // C# -> BD
        v => DateTime.SpecifyKind(v, DateTimeKind.Utc))  // BD -> C#
    { }
}