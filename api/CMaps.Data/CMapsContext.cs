using CMaps.Data.Entitats;
using Microsoft.EntityFrameworkCore;

namespace CMaps.Data;

public class CMapsContext: DbContext
{
    // Consola
    public CMapsContext() { }
    // API (part 2)
    public CMapsContext(DbContextOptions<CMapsContext> options) : base(options) { }
 
    protected override void OnConfiguring(DbContextOptionsBuilder o)
    {
        if (o.IsConfigured) return;

        // Variant B
        o.UseSqlite($"Data Source={RutaSqlite}")
            .UseLazyLoadingProxies();
    }
 
    // Variant B: sempre el mateix fitxer, l'executi qui l'executi
    public static string RutaSqlite => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        "CMaps.db");
 
    public DbSet<Usuari> Usuaris => Set<Usuari>();
    public DbSet<Zona> Zones => Set<Zona>();
    public DbSet<LlocPublic> Llocs => Set<LlocPublic>();
    public DbSet<Ressenya> Ressenyes => Set<Ressenya>();
 
    // Totes les dates en UTC
    protected override void ConfigureConventions(
        ModelConfigurationBuilder b)
        => b.Properties<DateTime>().HaveConversion<UtcConverter>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
  
        //aqui fareu la recursiva
        // 1. Zona -> Zona (recursiva): Fluent API, OnDelete(Restrict)
        modelBuilder.Entity<Zona>()
            .HasOne(z => z.ZonaPare)
            .WithMany(z => z.Subzones)
            .HasForeignKey(z => z.IdZonaPare)
            .OnDelete(DeleteBehavior.Restrict);

        // 2. Usuari -> Ressenya: Fluent API, OnDelete(Restrict)
        modelBuilder.Entity<Ressenya>()
            .HasOne(r => r.Autor)
            .WithMany(u => u.Ressenyes)
            .HasForeignKey(r => r.IdUsuari)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Ressenya>()
            .HasOne(r => r.Lloc)
            .WithMany(l => l.Ressenyes)
            .HasForeignKey(r => r.LlocId)
            .OnDelete(DeleteBehavior.Cascade);


        // 3. Índexs únics
        modelBuilder.Entity<Usuari>()
            .HasIndex(u => u.NomUsuari)
            .IsUnique();

        modelBuilder.Entity<Usuari>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Ressenya>()
            .HasIndex(r => new { r.LlocId, r.IdUsuari })
            .IsUnique();

        // 4. Enums guardats com a text
        modelBuilder.Entity<Zona>()
            .Property(z => z.Tipus)
            .HasConversion<string>();

        modelBuilder.Entity<LlocPublic>()
            .Property(l => l.Tipus)
            .HasConversion<string>();

        modelBuilder.Entity<LlocPublic>()
            .Property(l => l.Estat)
            .HasConversion<string>();

        // 5. Ubicació (Variant B: índex compost) i precisió de Preu
        modelBuilder.Entity<LlocPublic>()
            .HasIndex(l => new { l.Latitud, l.Longitud });

        modelBuilder.Entity<LlocPublic>()
            .Property(l => l.Preu)
            .HasPrecision(4, 2);

        // 6. Valor per defecte
        modelBuilder.Entity<Usuari>()
            .Property(u => u.Karma)
            .HasDefaultValue(0);
        // ... Usuari → Ressenya, índexs únics, enums, ubicació...
 
        Seed.Aplicar(modelBuilder);   // Bloc 2
     

        // Aquí van les configuracions
        base.OnModelCreating(modelBuilder);
    }
}