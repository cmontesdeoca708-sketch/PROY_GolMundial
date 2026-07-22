using Microsoft.EntityFrameworkCore;
using ProyectoUTNGOLApi.Models;
using ProyectoUTNGOLApi.Models.Estadisticas;

namespace ProyectoUTNGOLApi.Data
{
    public class ApuestasDbContext : DbContext
    {
        public ApuestasDbContext(DbContextOptions<ApuestasDbContext> options)
            : base(options)
        {

        }

        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<Prediccion> Predicciones { get; set; }

        public DbSet<Billetera> Billeteras { get; set; }

        public DbSet<Transaccion> Transacciones { get; set; }

        public DbSet<BonoDiario> BonosDiarios { get; set; }

        public DbSet<LimiteApuesta> LimitesApuesta { get; set; }

        public DbSet<PoliticaBono> PoliticasBono { get; set; }

        public DbSet<EstadisticaApostador> EstadisticasApostador { get; set; }

        public DbSet<RankingUsuario> RankingUsuarios { get; set; }

        public DbSet<ConfiguracionSistema> ConfiguracionesSistema { get; set; }

        public DbSet<AuditoriaApuestas> AuditoriasApuestas { get; set; }

        public DbSet<Grupo> Grupos { get; set; }
        public DbSet<Sede> Sedes { get; set; }
        public DbSet<Seleccion> Selecciones { get; set; }
        public DbSet<Partido> Partidos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Prediccion>()
                .Property(x => x.Estado)
                .HasConversion<string>();

            modelBuilder.Entity<Transaccion>()
                .Property(x => x.Tipo)
                .HasConversion<string>();

            modelBuilder.Entity<LimiteApuesta>()
                .Property(x => x.Tipo)
                .HasConversion<string>();

            modelBuilder.Entity<AuditoriaApuestas>()
                .Property(x => x.Accion)
                .HasConversion<string>();

            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Billetera>()
                .Property(x => x.Saldo)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Transaccion>()
                .Property(x => x.Monto)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Prediccion>()
                .Property(x => x.Monto)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Partido>()
                .Property(x => x.CuotaLocal)
                .HasPrecision(18, 2);
            modelBuilder.Entity<Partido>()
                .Property(x => x.CuotaEmpate)
                .HasPrecision(18, 2);
            modelBuilder.Entity<Partido>()
                .Property(x => x.CuotaVisitante)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Partido>()
                .HasOne(p => p.SeleccionLocal)
                .WithMany()
                .HasForeignKey(p => p.SeleccionLocalId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Partido>()
                .HasOne(p => p.SeleccionVisitante)
                .WithMany()
                .HasForeignKey(p => p.SeleccionVisitanteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Transaccion>()
                .HasOne(t => t.Billetera)
                .WithMany(b => b.Transacciones)
                .HasForeignKey(t => t.BilleteraId);

            modelBuilder.Entity<Billetera>()
                .HasIndex(x => x.UsuarioId)
                .IsUnique();

            modelBuilder.Entity<BonoDiario>()
                .HasIndex(x => new
                {
                    x.UsuarioId,
                    x.Fecha
                })
                .IsUnique();

            modelBuilder.Entity<Usuario>()
                .HasIndex(x => x.Email)
                .IsUnique();

            modelBuilder.Entity<Usuario>()
                .HasIndex(x => x.Username)
                .IsUnique();
        }
    }
}
