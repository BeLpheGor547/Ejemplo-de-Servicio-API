using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Servicio.Dtos;
using Servicio.Models;

namespace Servicio.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Ciudadano> Ciudadanos => Set<Ciudadano>();
        public DbSet<Tramite> Tramites => Set<Tramite>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var charToString = new ValueConverter<char, string>(v => v.ToString(), v => string.IsNullOrEmpty(v) ? ' ' : v[0]);

            // Alumno con FKs

            modelBuilder.Entity<Ciudadano>(e =>
            {
                e.ToTable("Ciudadano");
                e.HasKey(c => c.Id);
                e.Property(c => c.Nombre).HasMaxLength(50).IsRequired();
              

            });


            modelBuilder.Entity<Tramite>(e =>
            {
                e.ToTable("Tramite");
                e.HasKey(c => c.Id);
                e.Property(c => c.Titulo).HasMaxLength(50).IsRequired();
                e.Property(c => c.FechaCreacion).HasColumnType("datetime");





            });

        }


        }
    }
