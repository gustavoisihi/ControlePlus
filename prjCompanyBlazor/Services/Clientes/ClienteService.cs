using ControlePlus.Data;
using ControlePlus.Models;
using ControlePlus.Services.Common;
using Microsoft.EntityFrameworkCore;

namespace ControlePlus.Services.Clientes
{
    public class ClienteService : IClienteService
    {
        private readonly IDbContextFactory<ControlePlusDbContext> _contextFactory;

        public ClienteService(IDbContextFactory<ControlePlusDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<Cliente>> List()
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Clientes
                .Where(c => c.Ativo)
                .OrderBy(c => c.Nome)
                .ToListAsync();
        }

        public async Task<List<Cliente>> Search(string termo)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            var query = context.Clientes.Where(c => c.Ativo);

            if (!string.IsNullOrWhiteSpace(termo))
            {
                var termoLower = termo.Trim().ToLower();
                var termoNumeros = CpfCnpjValidator.RemoverFormatacao(termo);

                query = query.Where(c =>
                    c.Nome.ToLower().Contains(termoLower) ||
                    (termoNumeros != string.Empty && c.CpfCnpj.Contains(termoNumeros)));
            }

            return await query
                .OrderBy(c => c.Nome)
                .ToListAsync();
        }

        public async Task<Cliente?> GetById(int id)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Clientes
                .FirstOrDefaultAsync(c => c.Id == id && c.Ativo);
        }

        /// <summary>
        /// Cadastra um novo cliente, validando nome obrigatório, CPF/CNPJ válido
        /// (dígito verificador) e ausência de duplicidade.
        /// </summary>
        public async Task<Result<Cliente>> Create(Cliente cliente)
        {
            var validacao = Validar(cliente);
            if (!validacao.Sucesso)
                return Result<Cliente>.Falha(validacao.Mensagem!);

            cliente.CpfCnpj = CpfCnpjValidator.RemoverFormatacao(cliente.CpfCnpj);
            cliente.Telefone = RemoverFormatacaoTelefone(cliente.Telefone);

            using var context = await _contextFactory.CreateDbContextAsync();

            var documentoDuplicado = await context.Clientes
                .AnyAsync(c => c.CpfCnpj == cliente.CpfCnpj);

            if (documentoDuplicado)
                return Result<Cliente>.Falha("Já existe um cliente cadastrado com este CPF/CNPJ.");

            cliente.Nome = cliente.Nome.Trim();
            cliente.Ativo = true;

            context.Clientes.Add(cliente);
            await context.SaveChangesAsync();

            return Result<Cliente>.Ok(cliente);
        }

        /// <summary>
        /// Edita um cliente existente, validando nome, CPF/CNPJ válido
        /// e duplicidade (ignorando o próprio cliente sendo editado).
        /// </summary>
        public async Task<Result<Cliente>> Update(Cliente cliente)
        {
            var validacao = Validar(cliente);
            if (!validacao.Sucesso)
                return Result<Cliente>.Falha(validacao.Mensagem!);

            cliente.CpfCnpj = CpfCnpjValidator.RemoverFormatacao(cliente.CpfCnpj);
            cliente.Telefone = RemoverFormatacaoTelefone(cliente.Telefone);

            using var context = await _contextFactory.CreateDbContextAsync();

            var clienteExistente = await context.Clientes
                .FirstOrDefaultAsync(c => c.Id == cliente.Id && c.Ativo);

            if (clienteExistente is null)
                return Result<Cliente>.Falha("Cliente não encontrado.");

            var documentoDuplicado = await context.Clientes
                .AnyAsync(c => c.Id != cliente.Id && c.CpfCnpj == cliente.CpfCnpj);

            if (documentoDuplicado)
                return Result<Cliente>.Falha("Já existe um cliente cadastrado com este CPF/CNPJ.");

            clienteExistente.Nome = cliente.Nome.Trim();
            clienteExistente.CpfCnpj = cliente.CpfCnpj;
            clienteExistente.Email = cliente.Email?.Trim();
            clienteExistente.Telefone = cliente.Telefone;

            await context.SaveChangesAsync();

            return Result<Cliente>.Ok(clienteExistente);
        }

        /// <summary>
        /// Realiza a exclusão lógica do cliente (Ativo = false).
        /// </summary>
        public async Task<Result> Delete(int id)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            var cliente = await context.Clientes
                .FirstOrDefaultAsync(c => c.Id == id && c.Ativo);

            if (cliente is null)
                return Result.Falha("Cliente não encontrado.");

            cliente.Ativo = false;

            await context.SaveChangesAsync();

            return Result.Ok();
        }

        private static Result Validar(Cliente cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente.Nome))
                return Result.Falha("O nome é obrigatório.");

            if (string.IsNullOrWhiteSpace(cliente.CpfCnpj))
                return Result.Falha("O CPF/CNPJ é obrigatório.");

            if (!CpfCnpjValidator.EhValido(cliente.CpfCnpj))
                return Result.Falha("CPF/CNPJ inválido.");

            return Result.Ok();
        }

        private static string? RemoverFormatacaoTelefone(string? telefone)
        {
            if (string.IsNullOrWhiteSpace(telefone))
                return null;

            return CpfCnpjValidator.RemoverFormatacao(telefone);
        }
    }
}
