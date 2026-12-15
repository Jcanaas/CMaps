using System.ComponentModel.DataAnnotations;

namespace CMaps.Data.Entitats;

public class Usuari
{
    [Key]
    public int UsuariID { get; set; }

    [Required, StringLength(30, MinimumLength = 3)]
    public string NomUsuari { get; set; } = null!;

    [Required, MaxLength(100), EmailAddress]
    public string Email { get; set; } = null!;

    public DateTime DataRegistre { get; set; }
    
    public int Karma { get; set; }

    public virtual List<LlocPublic> LlocsCreats { get; set; } = new();
    public virtual List<Ressenya> Ressenyes { get; set; } = new();
}
