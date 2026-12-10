
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Service.Services;

public class InstrumentoService : IInstrumentoService
{
    private readonly IInstrumentoRepository _repository;

    public InstrumentoService(IInstrumentoRepository repository)
    {
        _repository = repository;
    }

    public int Add(Instrumento instrumento)
    {
        Validate(instrumento);

        if (_repository.CodigoExists(instrumento.Codigo))
            throw new ArgumentException("Já existe um instrumento com esse Codigo.");

        return _repository.Add(instrumento);
    }

    public bool Update(Instrumento instrumento)
    {
        if (_repository.GetById(instrumento.Id) is null)
            return false;

        Validate(instrumento);

        if (_repository.CodigoExists(instrumento.Codigo, instrumento.Id))
            throw new ArgumentException("Já existe outro instrumento com esse ID.");

        return _repository.Update(instrumento);
    }

    public bool Delete(int id) => _repository.Delete(id);
    public Instrumento? GetById(int id) => _repository.GetById(id);
    public List<Instrumento> GetAll() => _repository.GetAll();

    

    private static void Validate(Instrumento instrumento)
    {
        if (string.IsNullOrWhiteSpace(instrumento.Codigo))
            throw new ArgumentException("O código é obrigatório.");

        if (string.IsNullOrWhiteSpace(instrumento.Categoria))
            throw new ArgumentException("A categoria é obrigatória.");

        if (string.IsNullOrWhiteSpace(instrumento.Nome))
            throw new ArgumentException("O nome é obrigatório.");

        if (instrumento.AnoFabricacao < 1000 || instrumento.AnoFabricacao > DateTime.Now.Year)
            throw new ArgumentException("Ano de fabricação está inválido.");

        if (instrumento.Valor <= 0)
            throw new ArgumentException("O valor do instrumento deve ser maior que zero.");
    }
}

