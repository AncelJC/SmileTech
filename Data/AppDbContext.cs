using Microsoft.EntityFrameworkCore;
using SmileTech.Models;

namespace SmileTech.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        //Seguridad
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<UsuarioRol> UsuarioRoles { get; set; }

        //Pacientes
        public DbSet<Paciente> Pacientes { get; set; }
        public DbSet<AntecedenteMedico> AntecedenteMedicos { get; set; }

        //Personal
        public DbSet<Odontologo> Odontologos { get; set; }
        public DbSet<Especialidad> Especialidades { get; set; }
        public DbSet<HorarioOdontologo> HorariosOdontologo { get; set; }

        //Citas
        public DbSet<Cita> Citas { get; set; }

        //Clinico
        public DbSet<HistoriaClinica> HistoriasClinicas { get; set; }
        public DbSet<DetalleHistoria> DetallesHistoria { get; set; }
        public DbSet<Odontograma> Odontogramas { get; set; }
        public DbSet<PiezaDental> PiezasDentales { get; set; }

        //Tratamientos
        public DbSet<Tratamiento> Tratamientos { get; set; }
        public DbSet<CategoriaTratamiento> CategoriaTratamientos { get; set; }

        //Pagos
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<DetallePago> DetallesPago { get; set; }
        public DbSet<Presupuesto> Presupuestos { get; set; }
        public DbSet<PresupuestoDetalle> PresupuestoDetalle { get; set; }
        

        // inventario
        public DbSet<Material> Materiales { get; set; }
        public DbSet<MovimientoInventario> MovimientosInventario { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Clave Compuesta UsuarioRol
            modelBuilder.Entity<UsuarioRol>()
                .HasKey(ur => new { ur.UsuarioId, ur.RolId });
            // Relación 1:1 Paciente - AntecedenteMedico
            modelBuilder.Entity<Paciente>()
                .HasOne(p => p.AntecedenteMedico)
                .WithOne(a => a.Paciente)
                .HasForeignKey<AntecedenteMedico>(a => a.PacienteId);
            //Indices Unicos
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.NombreUsuario).IsUnique();
            modelBuilder.Entity<Paciente>()
                .HasIndex(p => p.DocumentoIdentidad).IsUnique();
            modelBuilder.Entity<Odontologo>()
                .HasIndex(o => o.DocumentoIdentidad).IsUnique();
            modelBuilder.Entity<Odontologo>()
                .HasIndex(o => o.NumeroColegiatura).IsUnique();
            //Restriccion de eliminacion en cascada (Evitar ciclos)
            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Paciente)
                .WithMany(p => p.Citas)
                .HasForeignKey(c => c.PacienteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Odontologo)
                .WithMany(o => o.Citas)
                .HasForeignKey(c => c.OdontologoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Material>()
                .Property(x => x.PrecioCompra)
                .HasPrecision(18, 2);

            modelBuilder.Entity<DetallePago>()
                .Property(x => x.Subtotal)
                .HasPrecision(18, 2);

            modelBuilder.Entity<DetallePago>()
                .Property(x => x.PrecioUnitario)
                .HasPrecision(18, 2);
        }



    }
}
