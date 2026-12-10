using Dapper;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Infra.Context;

namespace Uniaraxa.Infra.Repositories;

public class InstrumentoRepository : IInstrumentoRepository
{
    private readonly DbContext _context;

    public InstrumentoRepository(DbContext context)
    {
        _context = context;
    }

    public int Add(Instrumento instrumento)
    {
        using var connection = _context.CreateConnection();
        return connection.ExecuteScalar<int>(@"
            INSERT INTO Instrumento (Codigo, Categoria , Nome, AnoFabricacao, Valor, Disponivel)
            VALUES (@Codigo, @Categoria, @Nome, @AnoFabricacao, @Valor, @Disponivel);
            SELECT last_insert_rowid();", instrumento);
    }

    public bool Update(Instrumento instrumento)
    {
        using var connection = _context.CreateConnection();
        var rows = connection.Execute(@"
            UPDATE Instrumento
            SET Codigo = @Codigo, Categoria = @Categoria, Nome = @Nome,
                AnoFabricacao = @AnoFabricacao, Valor = @Valor, Disponivel = @Disponivel
            WHERE Id = @Id", instrumento);
        return rows > 0;
    }

    public bool Delete(int id)
    {
        using var connection = _context.CreateConnection();
        return connection.Execute("DELETE FROM Instrumento WHERE Id = @Id", new { Id = id }) > 0;
    }

    public Instrumento? GetById(int id)
    {
        using var connection = _context.CreateConnection();
        return connection.QueryFirstOrDefault<Instrumento>(
            "SELECT * FROM Instrumento WHERE Id = @Id", new { Id = id });
    }

    public List<Instrumento> GetAll()
    {
        using var connection = _context.CreateConnection();
        return connection.Query<Instrumento>("SELECT * FROM Instrumento").ToList();
    }

    public bool CodigoExists(string codigo, int? exceptId = null)
    {
        using var connection = _context.CreateConnection();
        var count = connection.ExecuteScalar<int>(@"
            SELECT COUNT(1) FROM Instrumento
            WHERE Codigo = @Codigo AND (@ExceptId IS NULL OR Id <> @ExceptId)",
            new {Codigo = codigo, ExceptId = exceptId });
        return count > 0;
    }

}

