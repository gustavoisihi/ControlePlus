using ControlePlus.Data;
using ControlePlus.Models;
using ControlePlus.Services.Common;
using Microsoft.EntityFrameworkCore;

namespace ControlePlus.Services.Categorias;

public class CategoriaService : ICategoriaService
{
    private readonly IDbContextFactory<ControlePlusDbContext> _contextFactory;

    public CategoriaService(IDbContextFactory<ControlePlusDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    // Lista todas as categorias ativas, ordenadas por nome.
    public async Task<List<Categoria>> Listar()
    {
        using var context = await _contextFactory.CreateDbContextAsync();

        return await context.Categorias
            .Where(c => c.Ativo)
            .OrderBy(c => c.Nome)
            .ToListAsync();
    }

    // Pesquisa categorias ativas cujo nome contenha o termo informado.
    // Se o termo for vazio, retorna a listagem completa.
    public async Task<List<Categoria>> Pesquisar(string termo)
    {
        using var context = await _contextFactory.CreateDbContextAsync();

        var query = context.Categorias.Where(c => c.Ativo);

        if (!string.IsNullOrWhiteSpace(termo))
        {
            query = query.Where(c => c.Nome.ToLower().Contains(termo.ToLower()));
        }

        return await query
            .OrderBy(c => c.Nome)
            .ToListAsync();
    }

    // Busca uma categoria ativa pelo Id. Retorna null se não encontrada.
    public async Task<Categoria?> ObterPorId(int id)
    {
        using var context = await _contextFactory.CreateDbContextAsync();

        return await context.Categorias
            .FirstOrDefaultAsync(c => c.Id == id && c.Ativo);
    }

    // Cadastra uma nova categoria, validando nome obrigatório e duplicidade.
    public async Task<Resultado<Categoria>> Cadastrar(Categoria categoria)
    {
        var validacao = ValidarNome(categoria.Nome);
        if (!validacao.Sucesso)
            return Resultado<Categoria>.Falha(validacao.Mensagem!);

        using var context = await _contextFactory.CreateDbContextAsync();

        var nomeDuplicado = await context.Categorias
            .AnyAsync(c => c.Nome.ToLower() == categoria.Nome.Trim().ToLower());

        if (nomeDuplicado)
            return Resultado<Categoria>.Falha("Já existe uma categoria cadastrada com este nome.");

        categoria.Nome = categoria.Nome.Trim();
        categoria.Ativo = true;

        context.Categorias.Add(categoria);
        await context.SaveChangesAsync();

        return Resultado<Categoria>.Ok(categoria);
    }

    // Edita uma categoria existente, validando nome obrigatório e duplicidade
    // (ignorando a própria categoria sendo editada).
    public async Task<Resultado<Categoria>> Editar(Categoria categoria)
    {
        var validacao = ValidarNome(categoria.Nome);
        if (!validacao.Sucesso)
            return Resultado<Categoria>.Falha(validacao.Mensagem!);

        using var context = await _contextFactory.CreateDbContextAsync();

        var categoriaExistente = await context.Categorias
            .FirstOrDefaultAsync(c => c.Id == categoria.Id && c.Ativo);

        if (categoriaExistente is null)
            return Resultado<Categoria>.Falha("Categoria não encontrada.");

        var nomeDuplicado = await context.Categorias
            .AnyAsync(c => c.Id != categoria.Id && c.Nome.ToLower() == categoria.Nome.Trim().ToLower());

        if (nomeDuplicado)
            return Resultado<Categoria>.Falha("Já existe uma categoria cadastrada com este nome.");

        categoriaExistente.Nome = categoria.Nome.Trim();

        await context.SaveChangesAsync();

        return Resultado<Categoria>.Ok(categoriaExistente);
    }

    // Realiza a exclusão lógica da categoria (Ativo = false).
    // Não permite exclusão física, conforme regra de negócio do sistema.
    public async Task<Resultado> ExcluirLogicamente(int id)
    {
        using var context = await _contextFactory.CreateDbContextAsync();

        var categoria = await context.Categorias
            .FirstOrDefaultAsync(c => c.Id == id && c.Ativo);

        if (categoria is null)
            return Resultado.Falha("Categoria não encontrada.");

        var possuiProdutosVinculados = await context.Produtos
            .AnyAsync(p => p.CategoriaId == id && p.Ativo);

        if (possuiProdutosVinculados)
            return Resultado.Falha("Não é possível excluir esta categoria, pois existem produtos ativos vinculados a ela.");

        categoria.Ativo = false;

        await context.SaveChangesAsync();

        return Resultado.Ok();
    }

    private static Resultado ValidarNome(string? nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            return Resultado.Falha("O nome da categoria é obrigatório.");

        if (nome.Trim().Length < 2)
            return Resultado.Falha("O nome da categoria deve ter pelo menos 2 caracteres.");

        return Resultado.Ok();
    }
}