using MockMake.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace MockMake.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Filial> Filiais => Set<Filial>();
        public DbSet<Categoria> Categorias => Set<Categoria>();
        public DbSet<Produto> Produtos => Set<Produto>();
        public DbSet<EstoqueFilial> Estoques => Set<EstoqueFilial>();
        public DbSet<RegistroVenda> RegistroVendas => Set<RegistroVenda>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Filial>(entity =>
            {
                entity.ToTable("filiais");
                entity.HasKey(f => f.Id);
                entity.Property(f => f.Nome).IsRequired().HasMaxLength(100);
                entity.Property(f => f.CodigoErp).IsRequired().HasMaxLength(50);
                entity.Property(f => f.NumeroWhatsapp).IsRequired().HasMaxLength(20);
                entity.HasIndex(f => f.CodigoErp).IsUnique();
            });

            modelBuilder.Entity<Categoria>(entity =>
            {
                entity.ToTable("categorias");
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Nome).IsRequired().HasMaxLength(100);
                entity.Property(c => c.Slug).IsRequired().HasMaxLength(100);
                entity.HasIndex(c => c.Slug).IsUnique();
            });

            modelBuilder.Entity<Produto>(entity =>
            {
                entity.ToTable("produtos");
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Sku).IsRequired().HasMaxLength(60);
                entity.Property(p => p.Nome).IsRequired().HasMaxLength(200);
                entity.Property(p => p.PrecoBase).HasPrecision(10, 2);
                entity.Property(p => p.PrecoPromocional).HasPrecision(10, 2);
                entity.HasIndex(p => p.Sku).IsUnique();

                entity.HasOne(p => p.Categoria)
                      .WithMany(c => c.Produtos)
                      .HasForeignKey(p => p.CategoriaId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<EstoqueFilial>(entity =>
            {
                entity.ToTable("estoques_filiais");

                entity.HasKey(ef => new { ef.FilialId, ef.ProdutoId });

                entity.HasOne(ef => ef.Filial)
                      .WithMany(f => f.Estoques)
                      .HasForeignKey(ef => ef.FilialId)
                      .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasOne(ef => ef.Produto)
                      .WithMany(p => p.Estoques)
                      .HasForeignKey(ef => ef.ProdutoId)
                      .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasIndex(ef => new { ef.FilialId, ef.Quantidade });
            });

            modelBuilder.Entity<RegistroVenda>(entity =>
            {
                entity.ToTable("registro_vendas");
                entity.HasKey(r => r.Id);
                entity.Property(r => r.ValorTotalEstimado).HasPrecision(10, 2);

                entity.Property(r => r.DetalhesCarrinhoJson).HasColumnType("jsonb");

                entity.HasOne(r => r.Filial)
                      .WithMany(f => f.RegistrosVendas)
                      .HasForeignKey(r => r.FilialId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}