using ControlePlus.Data;
using ControlePlus.Models;
using ControlePlus.Models.Requests;
using ControlePlus.Services.Common;
using Microsoft.EntityFrameworkCore;

namespace ControlePlus.Services.Pedidos
{
    public class PedidoService : IPedidoService
    {
        private readonly IDbContextFactory<ControlePlusDbContext> _contextFactory;

        public PedidoService(IDbContextFactory<ControlePlusDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        // Lista todos os pedidos ativos, incluindo cliente e itens, ordenados do mais recente para o mais antigo.
        public async Task<List<Pedido>> List()
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Pedidos
                .Include(p => p.Cliente)
                .Include(p => p.Itens)
                    .ThenInclude(i => i.Produto)
                .Where(p => p.Ativo)
                .OrderByDescending(p => p.Data)
                .ToListAsync();
        }

        // Pesquisa pedidos ativos pelo nome do cliente.
        public async Task<List<Pedido>> Search(string termo)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            var query = context.Pedidos
                .Include(p => p.Cliente)
                .Include(p => p.Itens)
                    .ThenInclude(i => i.Produto)
                .Where(p => p.Ativo);

            if (!string.IsNullOrWhiteSpace(termo))
            {
                var termoLower = termo.Trim().ToLower();
                query = query.Where(p => p.Cliente!.Nome.ToLower().Contains(termoLower));
            }

            return await query
                .OrderByDescending(p => p.Data)
                .ToListAsync();
        }

        public async Task<Pedido?> GetById(int id)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Pedidos
                .Include(p => p.Cliente)
                .Include(p => p.Itens)
                    .ThenInclude(i => i.Produto)
                .FirstOrDefaultAsync(p => p.Id == id && p.Ativo);
        }

        // Cria um novo pedido: valida cliente e itens, verifica estoque disponível,
        // captura o preço atual de cada produto (histórico congelado), recalcula o valor total,
        // e dá baixa no estoque dos produtos vendidos. Tudo em uma única transação implícita
        // (um SaveChangesAsync ao final) — se algo falhar, nada é persistido.
        public async Task<Result<Pedido>> Create(CriarPedidoRequest request)
        {
            if (request.Itens.Count == 0)
                return Result<Pedido>.Falha("O pedido deve conter ao menos um item.");

            if (request.Itens.Any(i => i.Quantidade <= 0))
                return Result<Pedido>.Falha("A quantidade de cada item deve ser maior que zero.");

            using var context = await _contextFactory.CreateDbContextAsync();

            var cliente = await context.Clientes
                .FirstOrDefaultAsync(c => c.Id == request.ClienteId && c.Ativo);

            if (cliente is null)
                return Result<Pedido>.Falha("Cliente não encontrado.");

            var produtoIds = request.Itens.Select(i => i.ProdutoId).ToList();

            var produtos = await context.Produtos
                .Where(p => produtoIds.Contains(p.Id) && p.Ativo)
                .ToDictionaryAsync(p => p.Id);

            var pedido = new Pedido
            {
                ClienteId = cliente.Id,
                Data = DateTime.UtcNow,
                Status = StatusPedido.Confirmado
            };

            foreach (var itemRequest in request.Itens)
            {
                if (!produtos.TryGetValue(itemRequest.ProdutoId, out var produto))
                    return Result<Pedido>.Falha($"Produto (Id {itemRequest.ProdutoId}) não encontrado ou inativo.");

                if (produto.Estoque < itemRequest.Quantidade)
                    return Result<Pedido>.Falha(
                        $"Estoque insuficiente para o produto '{produto.Descricao}'. Disponível: {produto.Estoque}, solicitado: {itemRequest.Quantidade}.");

                pedido.Itens.Add(new PedidoItem
                {
                    ProdutoId = produto.Id,
                    Quantidade = itemRequest.Quantidade,
                    ValorUnitario = produto.Preco // preço "congelado" no momento da venda
                });

                produto.Estoque -= itemRequest.Quantidade;
            }

            pedido.ValorTotal = pedido.Itens.Sum(i => i.Quantidade * i.ValorUnitario);

            context.Pedidos.Add(pedido);
            await context.SaveChangesAsync();

            return Result<Pedido>.Ok(pedido);
        }

        // Cancela um pedido confirmado, devolvendo o estoque de cada item ao produto correspondente.
        // Não realiza exclusão lógica (Ativo permanece true) — o pedido continua visível para histórico.
        public async Task<Result> Cancel(int id)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            var pedido = await context.Pedidos
                .Include(p => p.Itens)
                .FirstOrDefaultAsync(p => p.Id == id && p.Ativo);

            if (pedido is null)
                return Result.Falha("Pedido não encontrado.");

            if (pedido.Status == StatusPedido.Cancelado)
                return Result.Falha("Este pedido já está cancelado.");

            var produtoIds = pedido.Itens.Select(i => i.ProdutoId).ToList();

            var produtos = await context.Produtos
                .Where(p => produtoIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id);

            foreach (var item in pedido.Itens)
            {
                if (produtos.TryGetValue(item.ProdutoId, out var produto))
                {
                    produto.Estoque += item.Quantidade;
                }
            }

            pedido.Status = StatusPedido.Cancelado;

            await context.SaveChangesAsync();

            return Result.Ok();
        }
    }
}
