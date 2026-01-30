using Microsoft.EntityFrameworkCore;
using Nucleo.Visitas.Domain.Entities;

namespace Nucleo.Visitas.Infra.Data
{
    public class VisitasDbContext : DbContext
    {
        public VisitasDbContext(DbContextOptions<VisitasDbContext> options) : base(options) { }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Imovel> Imoveis { get; set; }
        public DbSet<Visita> Visitas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nome).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Telefone).IsRequired().HasMaxLength(15);
            });

            modelBuilder.Entity<Imovel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Titulo).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Endereco).IsRequired().HasMaxLength(300);
                entity.Property(e => e.Cidade).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Preco).IsRequired().HasPrecision(18,2);
                entity.Property(e => e.Status).IsRequired();
            });

            modelBuilder.Entity<Visita>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Observacoes).HasMaxLength(1000);
                entity.Property(e => e.FeedbackCliente).HasMaxLength(1000);
                entity.Property(e => e.MotivoCancelamento).HasMaxLength(500);
                entity.Property(e => e.Status).HasConversion<int>();

                entity.HasOne(e => e.Imovel)
                    .WithMany(i => i.Visitas)
                    .HasForeignKey(e => e.ImovelId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Cliente)
                    .WithMany()
                    .HasForeignKey(e => e.ClienteId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(e => e.ImovelId);
                entity.HasIndex(e => e.ClienteId);
                entity.HasIndex(e => e.DataHora);
            });
        }
    }
}
