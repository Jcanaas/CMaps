using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMaps.Data.Entitats;

public class Zona
{
    [Key]
    public int IdZona { get; set; }
    
    [Required] [MaxLength(80)]
    public string Nom { get; set; } = null!;
    
    public TipusZona Tipus { get; set; }
    
    public int? IdZonaPare { get; set; }
    
    public virtual Zona? ZonaPare { get; set; }

    public virtual List<Zona> FillsZonas { get; set; } = new();
    
    public virtual List<LlocPublic> Llocs { get; set; } = new();

}