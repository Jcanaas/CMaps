using CMaps.Data;
using CMaps.Data.Entitats;
using Microsoft.EntityFrameworkCore;

public class CMapsContext : DbContext
{
    public CMapsContext() { }
    
    public CMapsContext(DbContextOptions<CMapsContext> options) : base(options) { }
 
    protected override void OnConfiguring(DbContextOptionsBuilder o)
    {
        if (o.IsConfigured) return;
        
        o.UseSqlite($"Data Source={RutaSqlite}").UseLazyLoadingProxies();
    }
 
    
    public static string RutaSqlite => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        "CMaps.db");
 
    public DbSet<Usuari> Usuaris => Set<Usuari>();
    public DbSet<Zona> Zones => Set<Zona>();
    public DbSet<LlocPublic> Llocs => Set<LlocPublic>();
    public DbSet<Ressenya> Ressenyes => Set<Ressenya>();
 
    
    protected override void ConfigureConventions(
        ModelConfigurationBuilder b)
        => b.Properties<DateTime>().HaveConversion<UtcConverter>();
 
    protected override void OnModelCreating(ModelBuilder mb)
    {
        // Zona --> Zona 
        mb.Entity<Zona>()
            .HasOne(z => z.ZonaPare)
            .WithMany(z => z.FillsZonas)
            .HasForeignKey(z => z.IdZonaPare)
            .OnDelete(DeleteBehavior.Restrict);

        // Usuari -> Resseña
        mb.Entity<Ressenya>()
            .HasOne(r => r.Usuari)
            .WithMany(u => u.Ressenyes)
            .HasForeignKey(r => r.IdUsuari)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexs
        mb.Entity<Usuari>().HasIndex(u => u.NomUsuari).IsUnique();
        mb.Entity<Usuari>().HasIndex(u => u.Email).IsUnique();
        mb.Entity<Ressenya>().HasIndex(r => new { r.LlocId, r.IdUsuari }).IsUnique();
        
        mb.Entity<Zona>().Property(z => z.Tipus).HasConversion<string>();
        mb.Entity<LlocPublic>().Property(l => l.Tipus).HasConversion<string>();
        mb.Entity<LlocPublic>().Property(l => l.Estat).HasConversion<string>();
        mb.Entity<LlocPublic>().Property(l => l.Preu).HasPrecision(4, 2);
        mb.Entity<LlocPublic>().HasIndex(l => new { l.Latitud, l.Longitud });
        mb.Entity<Usuari>().Property(u => u.Karma).HasDefaultValue(0);

        Seed.Aplicar(mb);
    }
}
