using PortfolioComercial.Models;
using PortfolioComercial.Data;
using Microsoft.EntityFrameworkCore;

namespace PortfolioComercial.Services
{
    /// <summary>
    /// Serviço de dados — encapsula todas as operações com EF + LINQ.
    /// </summary>
    public static class AlunoService
    {
        // ─── CRUD via Entity Framework ────────────────────────────────────────

        public static async Task<List<Aluno>> ObterTodosAsync()
        {
            using var ctx = new EscolaContext();
            return await ctx.Alunos.OrderBy(a => a.Nome).ToListAsync();
        }

        public static async Task AdicionarAsync(Aluno aluno)
        {
            using var ctx = new EscolaContext();
            ctx.Alunos.Add(aluno);
            await ctx.SaveChangesAsync();
        }

        public static async Task AtualizarAsync(Aluno aluno)
        {
            using var ctx = new EscolaContext();
            ctx.Alunos.Update(aluno);
            await ctx.SaveChangesAsync();
        }

        public static async Task ExcluirAsync(int id)
        {
            using var ctx = new EscolaContext();
            var aluno = await ctx.Alunos.FindAsync(id);
            if (aluno != null)
            {
                ctx.Alunos.Remove(aluno);
                await ctx.SaveChangesAsync();
            }
        }

        // ─── Consultas LINQ — igual ao exercício do material ─────────────────

        /// <summary>
        /// LINQ básico: aprovados (nota > 7) ordenados por nota decrescente.
        /// Equivale ao exemplo do material da disciplina.
        /// </summary>
        public static async Task<List<Aluno>> AprovadosOrdenadosAsync()
        {
            using var ctx = new EscolaContext();
            // Sintaxe de consulta (query syntax) — igual ao material
            var query = from aluno in ctx.Alunos
                        where aluno.Nota > 7
                        orderby aluno.Nota descending
                        select aluno;
            return await query.ToListAsync();
        }

        /// <summary>
        /// LINQ método: mesma consulta usando Method Syntax (fluente).
        /// Gera o mesmo SQL que a query syntax.
        /// </summary>
        public static async Task<List<Aluno>> AprovadosFluenteAsync()
        {
            using var ctx = new EscolaContext();
            return await ctx.Alunos
                .Where(a => a.Nota > 7)
                .OrderByDescending(a => a.Nota)
                .ToListAsync();
        }

        /// <summary>
        /// Agrupamento LINQ: alunos agrupados por situação (Aprovado/Reprovado).
        /// </summary>
        public static async Task<Dictionary<string, List<Aluno>>> AgrupoPorSituacaoAsync()
        {
            using var ctx = new EscolaContext();
            var todos = await ctx.Alunos.ToListAsync();

            // GroupBy em memória — demonstra LINQ em coleções
            var grupos = from aluno in todos
                         group aluno by (aluno.Nota >= 7 ? "Aprovado" : "Reprovado") into g
                         select g;

            return grupos.ToDictionary(g => g.Key, g => g.ToList());
        }

        /// <summary>
        /// Estatísticas de agregação com LINQ: Count, Average, Max, Min.
        /// </summary>
        public static async Task<(int Total, double Media, double Maior, double Menor, int Aprovados)>
            EstatisticasAsync()
        {
            using var ctx = new EscolaContext();
            var todos = await ctx.Alunos.ToListAsync();

            if (!todos.Any())
                return (0, 0, 0, 0, 0);

            int total    = todos.Count();
            double media = todos.Average(a => a.Nota);
            double maior = todos.Max(a => a.Nota);
            double menor = todos.Min(a => a.Nota);
            int aprovados = todos.Count(a => a.Nota > 7);

            return (total, media, maior, menor, aprovados);
        }

        /// <summary>
        /// Verificar se o banco existe e criar caso não exista.
        /// </summary>
        public static async Task<bool> InicializarBancoAsync()
        {
            using var ctx = new EscolaContext();
            return await ctx.Database.EnsureCreatedAsync();
        }

        /// <summary>
        /// Testa a conexão com o MySQL.
        /// </summary>
        public static async Task<bool> TestarConexaoAsync()
        {
            try
            {
                using var ctx = new EscolaContext();
                await ctx.Database.OpenConnectionAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Popula com os dados do material da disciplina (demo).
        /// </summary>
        public static async Task SeedDadosExemploAsync()
        {
            using var ctx = new EscolaContext();
            if (await ctx.Alunos.AnyAsync()) return;

            var dados = new List<Aluno>
            {
                new() { Nome = "João",  Idade = 20, Nota = 8.0 },
                new() { Nome = "Maria", Idade = 22, Nota = 9.5 },
                new() { Nome = "Ana",   Idade = 19, Nota = 7.0 },
                new() { Nome = "Pedro", Idade = 23, Nota = 6.7 }
            };
            ctx.Alunos.AddRange(dados);
            await ctx.SaveChangesAsync();
        }
    }
}
