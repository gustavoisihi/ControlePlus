using ControlePlus.Data;
using ControlePlus.Models;
using ControlePlus.Models.Dtos;
using Microsoft.EntityFrameworkCore;

namespace ControlePlus.Services.Dashboards
{
    public class DashboardService : IDashboardService
    {
        private const int LimiteEstoqueBaixo = 5;
        private const int QuantidadeUltimosPedidos = 5;
        private const int QuantidadeMaisVendidos = 5;

        private readonly IDbContextFactory<ControlePlusDbContext> _contextFactory;

        public DashboardService(IDbContextFactory<ControlePlusDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        // Monta o resumo do dashboard: totais gerais, produtos com estoque baixo,
        // últimos pedidos e ranking de produtos mais vendidos.
        public async Task<DashboardData> GetResumo()
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            var dashboard = new DashboardData
            {
                TotalProdutosAtivos = await context.Produtos.CountAsync(p => p.Ativo),

                TotalClientesAtivos = await context.Clientes.CountAsync(c => c.Ativo),

                TotalPedidosConfirmados = await context.Pedidos
                    .CountAsync(p => p.Ativo && p.Status == StatusPedido.Confirmado),

                FaturamentoTotal = await context.Pedidos
                    .Where(p => p.Ativo && p.Status == StatusPedido.Confirmado)
                    .SumAsync(p => p.ValorTotal),

                ProdutosEstoqueBaixo = await context.Produtos
                    .Where(p => p.Ativo && p.Estoque <= LimiteEstoqueBaixo)
                    .OrderBy(p => p.Estoque)
                    .Take(10)
                    .ToListAsync(),

                UltimosPedidos = await context.Pedidos
                    .Include(p => p.Cliente)
                    .Where(p => p.Ativo)
                    .OrderByDescending(p => p.Data)
                    .Take(QuantidadeUltimosPedidos)
                    .ToListAsync()
            };

            dashboard.ProdutosMaisVendidos = await ObterProdutosMaisVendidos(context);

            return dashboard;
        }

        // Agrupa os itens de pedidos confirmados por produto, somando a quantidade vendida,
        // e retorna os mais vendidos em ordem decrescente.
        private static async Task<List<ProdutoMaisVendidoDto>> ObterProdutosMaisVendidos(ControlePlusDbContext context)
        {
            var ranking = await context.PedidoItens
                .Where(i => i.Pedido!.Ativo && i.Pedido.Status == StatusPedido.Confirmado)
                .GroupBy(i => i.ProdutoId)
                .Select(g => new
                {
                    ProdutoId = g.Key,
                    QuantidadeVendida = g.Sum(i => i.Quantidade)
                })
                .OrderByDescending(g => g.QuantidadeVendida)
                .Take(QuantidadeMaisVendidos)
                .ToListAsync();

            if (ranking.Count == 0)
                return new List<ProdutoMaisVendidoDto>();

            var produtoIds = ranking.Select(r => r.ProdutoId).ToList();

            var descricoes = await context.Produtos
                .Where(p => produtoIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id, p => p.Descricao);

            return ranking.Select(r => new ProdutoMaisVendidoDto
            {
                ProdutoId = r.ProdutoId,
                Descricao = descricoes.GetValueOrDefault(r.ProdutoId, "(produto removido)"),
                QuantidadeVendida = r.QuantidadeVendida
            }).ToList();
        }
    }
}
