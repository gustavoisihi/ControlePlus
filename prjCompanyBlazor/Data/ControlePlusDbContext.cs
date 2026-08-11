using ControlePlus.Models;
using Microsoft.EntityFrameworkCore;

namespace ControlePlus.Data
{
    public class ControlePlusDbContext : DbContext
    {
        public ControlePlusDbContext(DbContextOptions<ControlePlusDbContext> options)
            : base(options)
        {
        }

        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<PedidoItem> PedidoItens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Categoria
            modelBuilder.Entity<Categoria>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<Categoria>()
                .Property(x => x.Nome)
                .HasMaxLength(100)
                .IsRequired();

            modelBuilder.Entity<Categoria>()
                .HasIndex(x => x.Nome)
                .IsUnique();

            // Produto
            modelBuilder.Entity<Produto>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<Produto>()
                .Property(x => x.Codigo)
                .HasMaxLength(30)
                .IsRequired();

            modelBuilder.Entity<Produto>()
                .HasIndex(x => x.Codigo)
                .IsUnique();

            modelBuilder.Entity<Produto>()
                .Property(x => x.Descricao)
                .HasMaxLength(150)
                .IsRequired();

            modelBuilder.Entity<Produto>()
                .Property(x => x.Preco)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Produto>()
                .HasOne(x => x.Categoria)
                .WithMany(x => x.Produtos)
                .HasForeignKey(x => x.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Cliente
            modelBuilder.Entity<Cliente>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<Cliente>()
                .Property(x => x.Nome)
                .HasMaxLength(150)
                .IsRequired();

            modelBuilder.Entity<Cliente>()
                .Property(x => x.CpfCnpj)
                .HasMaxLength(14)
                .IsRequired();

            modelBuilder.Entity<Cliente>()
                .HasIndex(x => x.CpfCnpj)
                .IsUnique();

            // Pedido
            modelBuilder.Entity<Pedido>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<Pedido>()
                .Property(x => x.Data)
                .IsRequired();

            modelBuilder.Entity<Pedido>()
                .Property(x => x.ValorTotal)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Pedido>()
                .HasOne(x => x.Cliente)
                .WithMany(x => x.Pedidos)
                .HasForeignKey(x => x.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Pedido>()
                .Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            // Pedido Item
            modelBuilder.Entity<PedidoItem>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<PedidoItem>()
                .Property(x => x.ValorUnitario)
                .HasPrecision(10, 2);

            modelBuilder.Entity<PedidoItem>()
                .HasOne(x => x.Pedido)
                .WithMany(x => x.Itens)
                .HasForeignKey(x => x.PedidoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PedidoItem>()
                .HasOne(x => x.Produto)
                .WithMany()
                .HasForeignKey(x => x.ProdutoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}