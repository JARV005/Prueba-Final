using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TalentoPlus.Domain.Common;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Enums;

namespace TalentoPlus.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Empleado> Empleados => Set<Empleado>();
        public DbSet<Departamento> Departamentos => Set<Departamento>();
        public DbSet<Cargo> Cargos => Set<Cargo>();
        public DbSet<NivelEducativo> NivelesEducativos => Set<NivelEducativo>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // ============ CONFIGURACIÓN DE ENTIDADES ============
            
            ConfigureEmpleado(modelBuilder);
            ConfigureDepartamento(modelBuilder);
            ConfigureCargo(modelBuilder);
            ConfigureNivelEducativo(modelBuilder);
            
            // ============ DATOS INICIALES (SEED) ============
            SeedData(modelBuilder);
        }
        
        private void ConfigureEmpleado(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<Empleado>();
            
            entity.HasKey(e => e.Id);
            
            // Configuración de propiedades
            entity.Property(e => e.NumeroDocumento)
                .IsRequired()
                .HasMaxLength(20);
                
            entity.Property(e => e.TipoDocumento)
                .IsRequired()
                .HasMaxLength(10);
                
            entity.Property(e => e.Nombres)
                .IsRequired()
                .HasMaxLength(100);
                
            entity.Property(e => e.Apellidos)
                .IsRequired()
                .HasMaxLength(100);
                
            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(150);
                
            entity.Property(e => e.Telefono)
                .HasMaxLength(20);
                
            entity.Property(e => e.Direccion)
                .HasMaxLength(200);
                
            entity.Property(e => e.CodigoEmpleado)
                .HasMaxLength(50);
                
            entity.Property(e => e.Salario)
                .HasColumnType("decimal(18,2)");
                
            entity.Property(e => e.TipoContrato)
                .HasMaxLength(50);
                
            entity.Property(e => e.PerfilProfesional)
                .HasMaxLength(1000);
                
            entity.Property(e => e.Habilidades)
                .HasMaxLength(500);
                
            entity.Property(e => e.Experiencia)
                .HasMaxLength(2000);
                
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(500);
                
            entity.Property(e => e.PasswordSalt)
                .HasMaxLength(100);
                
            entity.Property(e => e.UsuarioCreacion)
                .HasMaxLength(100);
                
            // Configuración de enums
            entity.Property(e => e.Estado)
                .HasConversion<string>()
                .HasMaxLength(20);
                
            entity.Property(e => e.Genero)
                .HasMaxLength(20);
                
            // Índices únicos
            entity.HasIndex(e => e.NumeroDocumento).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.CodigoEmpleado).IsUnique();
            
            // RELACIONES
            // Empleado -> Departamento
            entity.HasOne(e => e.Departamento)
                .WithMany(d => d.Empleados)
                .HasForeignKey(e => e.DepartamentoId)
                .OnDelete(DeleteBehavior.Restrict);
                
            // Empleado -> Cargo
            entity.HasOne(e => e.Cargo)
                .WithMany(c => c.Empleados)
                .HasForeignKey(e => e.CargoId)
                .OnDelete(DeleteBehavior.Restrict);
                
            // Empleado -> NivelEducativo
            entity.HasOne(e => e.NivelEducativo)
                .WithMany(n => n.Empleados)
                .HasForeignKey(e => e.NivelEducativoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
        
        private void ConfigureDepartamento(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<Departamento>();
            
            entity.HasKey(d => d.Id);
            
            entity.Property(d => d.Codigo)
                .IsRequired()
                .HasMaxLength(20);
                
            entity.Property(d => d.Nombre)
                .IsRequired()
                .HasMaxLength(100);
                
            entity.Property(d => d.Descripcion)
                .HasMaxLength(500);
                
            entity.HasIndex(d => d.Codigo).IsUnique();
            
            // Relación opcional con Jefe
            entity.HasOne(d => d.Jefe)
                .WithOne()
                .HasForeignKey<Departamento>(d => d.JefeId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        }
        
        private void ConfigureCargo(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<Cargo>();
            
            entity.HasKey(c => c.Id);
            
            entity.Property(c => c.Codigo)
                .IsRequired()
                .HasMaxLength(20);
                
            entity.Property(c => c.Nombre)
                .IsRequired()
                .HasMaxLength(100);
                
            entity.Property(c => c.Descripcion)
                .HasMaxLength(500);
                
            entity.Property(c => c.SalarioBase)
                .HasColumnType("decimal(18,2)");
                
            entity.Property(c => c.SalarioMaximo)
                .HasColumnType("decimal(18,2)");
                
            entity.HasIndex(c => c.Codigo).IsUnique();
        }
        
        private void ConfigureNivelEducativo(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<NivelEducativo>();
            
            entity.HasKey(n => n.Id);
            
            entity.Property(n => n.Codigo)
                .IsRequired()
                .HasMaxLength(20);
                
            entity.Property(n => n.Nombre)
                .IsRequired()
                .HasMaxLength(100);
                
            entity.Property(n => n.Descripcion)
                .HasMaxLength(500);
                
            entity.HasIndex(n => n.Codigo).IsUnique();
        }
        
        private void SeedData(ModelBuilder modelBuilder)
        {
            // ============ DEPARTAMENTOS ============
            modelBuilder.Entity<Departamento>().HasData(
                new Departamento 
                { 
                    Id = 1, 
                    Codigo = "TEC", 
                    Nombre = "Tecnología", 
                    Descripcion = "Departamento de Tecnología e Innovación",
                    FechaCreacion = DateTime.UtcNow,
                    CreadoPor = "System",
                    EstaActivo = true
                },
                new Departamento 
                { 
                    Id = 2, 
                    Codigo = "ADM", 
                    Nombre = "Administración", 
                    Descripcion = "Departamento Administrativo y Financiero",
                    FechaCreacion = DateTime.UtcNow,
                    CreadoPor = "System",
                    EstaActivo = true
                },
                new Departamento 
                { 
                    Id = 3, 
                    Codigo = "RH", 
                    Nombre = "Recursos Humanos", 
                    Descripcion = "Gestión del Talento Humano",
                    FechaCreacion = DateTime.UtcNow,
                    CreadoPor = "System",
                    EstaActivo = true
                },
                new Departamento 
                { 
                    Id = 4, 
                    Codigo = "VEN", 
                    Nombre = "Ventas", 
                    Descripcion = "Departamento Comercial y Ventas",
                    FechaCreacion = DateTime.UtcNow,
                    CreadoPor = "System",
                    EstaActivo = true
                },
                new Departamento 
                { 
                    Id = 5, 
                    Codigo = "OPE", 
                    Nombre = "Operaciones", 
                    Descripcion = "Operaciones y Logística",
                    FechaCreacion = DateTime.UtcNow,
                    CreadoPor = "System",
                    EstaActivo = true
                }
            );
            
            // ============ CARGOS ============
            modelBuilder.Entity<Cargo>().HasData(
                new Cargo
                {
                    Id = 1,
                    Codigo = "GER",
                    Nombre = "Gerente General",
                    Descripcion = "Responsable de la dirección general",
                    SalarioBase = 8000000,
                    SalarioMaximo = 15000000,
                    FechaCreacion = DateTime.UtcNow,
                    CreadoPor = "System",
                    EstaActivo = true
                },
                new Cargo
                {
                    Id = 2,
                    Codigo = "DIR",
                    Nombre = "Director",
                    Descripcion = "Director de Departamento",
                    SalarioBase = 6000000,
                    SalarioMaximo = 10000000,
                    FechaCreacion = DateTime.UtcNow,
                    CreadoPor = "System",
                    EstaActivo = true
                },
                new Cargo
                {
                    Id = 3,
                    Codigo = "ANA",
                    Nombre = "Analista",
                    Descripcion = "Analista Especializado",
                    SalarioBase = 3500000,
                    SalarioMaximo = 6000000,
                    FechaCreacion = DateTime.UtcNow,
                    CreadoPor = "System",
                    EstaActivo = true
                },
                new Cargo
                {
                    Id = 4,
                    Codigo = "DEV",
                    Nombre = "Desarrollador",
                    Descripcion = "Desarrollador de Software",
                    SalarioBase = 3000000,
                    SalarioMaximo = 5500000,
                    FechaCreacion = DateTime.UtcNow,
                    CreadoPor = "System",
                    EstaActivo = true
                },
                new Cargo
                {
                    Id = 5,
                    Codigo = "AUX",
                    Nombre = "Auxiliar",
                    Descripcion = "Auxiliar Administrativo",
                    SalarioBase = 1500000,
                    SalarioMaximo = 2500000,
                    FechaCreacion = DateTime.UtcNow,
                    CreadoPor = "System",
                    EstaActivo = true
                }
            );
            
            // ============ NIVELES EDUCATIVOS ============
            modelBuilder.Entity<NivelEducativo>().HasData(
                new NivelEducativo
                {
                    Id = 1,
                    Codigo = "BACH",
                    Nombre = "Bachiller",
                    Descripcion = "Educación Media Completa",
                    FechaCreacion = DateTime.UtcNow,
                    CreadoPor = "System",
                    EstaActivo = true
                },
                new NivelEducativo
                {
                    Id = 2,
                    Codigo = "TEC",  // Cambiado de "TECN" a "TEC"
                    Nombre = "Técnico",
                    Descripcion = "Técnico Profesional",
                    FechaCreacion = DateTime.UtcNow,
                    CreadoPor = "System",
                    EstaActivo = true
                },
                new NivelEducativo
                {
                    Id = 3,
                    Codigo = "TECN",  // Mantenemos este
                    Nombre = "Tecnólogo",
                    Descripcion = "Tecnólogo",
                    FechaCreacion = DateTime.UtcNow,
                    CreadoPor = "System",
                    EstaActivo = true
                },
                new NivelEducativo
                {
                    Id = 4,
                    Codigo = "PROF",
                    Nombre = "Profesional",
                    Descripcion = "Profesional Universitario",
                    FechaCreacion = DateTime.UtcNow,
                    CreadoPor = "System",
                    EstaActivo = true
                },
                new NivelEducativo
                {
                    Id = 5,
                    Codigo = "ESP",
                    Nombre = "Especialización",
                    Descripcion = "Especialista",
                    FechaCreacion = DateTime.UtcNow,
                    CreadoPor = "System",
                    EstaActivo = true
                },
                new NivelEducativo
                {
                    Id = 6,
                    Codigo = "MAG",
                    Nombre = "Maestría",
                    Descripcion = "Magíster",
                    FechaCreacion = DateTime.UtcNow,
                    CreadoPor = "System",
                    EstaActivo = true
                },
                new NivelEducativo
                {
                    Id = 7,
                    Codigo = "DOC",
                    Nombre = "Doctorado",
                    Descripcion = "Doctor",
                    FechaCreacion = DateTime.UtcNow,
                    CreadoPor = "System",
                    EstaActivo = true
                }
            );
        }
        
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // Auditoría automática
            foreach (var entry in ChangeTracker.Entries<BaseAuditableEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.FechaCreacion = DateTime.UtcNow;
                    if (string.IsNullOrEmpty(entry.Entity.CreadoPor))
                        entry.Entity.CreadoPor = "System";
                }
                
                if (entry.State == EntityState.Modified)
                {
                    entry.Entity.FechaModificacion = DateTime.UtcNow;
                }
            }
            
            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}