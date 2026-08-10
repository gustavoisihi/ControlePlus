using ControlePlus.Data;
using ControlePlus.Models;
using ControlePlus.Services.Common;
using Microsoft.EntityFrameworkCore;

namespace ControlePlus.Services.Produtos
{
    public class ProdutoService : IProdutoService
    {
        private readonly IDbContextFactory<ControlePlusDbContext> _contextFactory;

        public ProdutoService(IDbContextFactory<ControlePlusDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<Produto>> List()
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Produtos
                .Include(p => p.Categoria)
                .Where(p => p.Ativo)
                .OrderBy(p => p.Descricao)
                .ToListAsync();
        }

        public async Task<List<Produto>> Search(string termo)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            var query = context.Produtos
                .Include(p => p.Categoria)
                .Where(p => p.Ativo);

            if (!string.IsNullOrWhiteSpace(termo))
            {
                var termoLower = termo.Trim().ToLower();
                query = query.Where(p =>
                    p.Codigo.ToLower().Contains(termoLower) ||
                    p.Descricao.ToLower().Contains(termoLower));
            }

            return await query
                .OrderBy(p => p.Descricao)
                .ToListAsync();
        }

        public async Task<Produto?> GetById(int id)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Produtos
                .Include(p => p.Categoria)
                .FirstOrDefaultAsync(p => p.Id == id && p.Ativo);
        }

        /// <summary>
        /// Cadastra um novo produto, validando código único, categoria existente,
        /// preço e estoque não negativos.
        /// </summary>
        public async Task<Result<Produto>> Create(Produto produto)
        {
            var validacao = Validar(produto);
            if (!validacao.Sucesso)
                return Result<Produto>.Falha(validacao.Mensagem!);

            using var context = await _contextFactory.CreateDbContextAsync();

            var categoriaExiste = await context.Categorias
                .AnyAsync(c => c.Id == produto.CategoriaId && c.Ativo);

            if (!categoriaExiste)
                return Result<Produto>.Falha("A categoria selecionada não existe ou está inativa.");

            var codigoDuplicado = await context.Produtos
                .AnyAsync(p => p.Codigo.ToLower() == produto.Codigo.Trim().ToLower());

            if (codigoDuplicado)
                return Result<Produto>.Falha("Já existe um produto cadastrado com este código.");

            produto.Codigo = produto.Codigo.Trim();
            produto.Descricao = produto.Descricao.Trim();
            produto.Ativo = true;

            context.Produtos.Add(produto);
            await context.SaveChangesAsync();

            return Result<Produto>.Ok(produto);
        }

        /// <summary>
        /// Edita um produto existente. O campo Estoque não é alterado por este método
        /// (regra de negócio: estoque só é modificado por venda ou ajuste controlado).
        /// </summary>
        public async Task<Result<Produto>> Update(Produto produto)
        {
            var validacao = Validar(produto);
            if (!validacao.Sucesso)
                return Result<Produto>.Falha(validacao.Mensagem!);

            using var context = await _contextFactory.CreateDbContextAsync();

            var produtoExistente = await context.Produtos
                .FirstOrDefaultAsync(p => p.Id == produto.Id && p.Ativo);

            if (produtoExistente is null)
                return Result<Produto>.Falha("Produto não encontrado.");

            var categoriaExiste = await context.Categorias
                .AnyAsync(c => c.Id == produto.CategoriaId && c.Ativo);

            if (!categoriaExiste)
                return Result<Produto>.Falha("A categoria selecionada não existe ou está inativa.");

            var codigoDuplicado = await context.Produtos
                .AnyAsync(p => p.Id != produto.Id && p.Codigo.ToLower() == produto.Codigo.Trim().ToLower());

            if (codigoDuplicado)
                return Result<Produto>.Falha("Já existe um produto cadastrado com este código.");

            produtoExistente.Codigo = produto.Codigo.Trim();
            produtoExistente.Descricao = produto.Descricao.Trim();
            produtoExistente.Preco = produto.Preco;
            produtoExistente.CategoriaId = produto.CategoriaId;
            // Estoque propositalmente não é atualizado aqui.

            await context.SaveChangesAsync();

            return Result<Produto>.Ok(produtoExistente);
        }

        /// <summary>
        /// Realiza a exclusão lógica do produto (Ativo = false).
        /// </summary>
        public async Task<Result> Delete(int id)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            var produto = await context.Produtos
                .FirstOrDefaultAsync(p => p.Id == id && p.Ativo);

            if (produto is null)
                return Result.Falha("Produto não encontrado.");

            produto.Ativo = false;

            await context.SaveChangesAsync();

            return Result.Ok();
        }

        private static Result Validar(Produto produto)
        {
            if (string.IsNullOrWhiteSpace(produto.Codigo))
                return Result.Falha("O código do produto é obrigatório.");

            if (string.IsNullOrWhiteSpace(produto.Descricao))
                return Result.Falha("A descrição do produto é obrigatória.");

            if (produto.Preco < 0)
                return Result.Falha("O preço não pode ser negativo.");

            if (produto.Estoque < 0)
                return Result.Falha("O estoque não pode ser negativo.");

            if (produto.CategoriaId <= 0)
                return Result.Falha("Selecione uma categoria válida.");

            return Result.Ok();
        }
    }
}
