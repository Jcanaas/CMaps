using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CMaps.Data;

// Guarda sempre en UTC i, en llegir, torna a marcar la data com a UTC (així surt la 'Z' al JSON)
public class UtcConverter : ValueConverter<DateTime, DateTime>
{
    public UtcConverter() : base(
        d => d.Kind == DateTimeKind.Utc ? d : d.ToUniversalTime(),
        d => DateTime.SpecifyKind(d, DateTimeKind.Utc))
    { }
}
