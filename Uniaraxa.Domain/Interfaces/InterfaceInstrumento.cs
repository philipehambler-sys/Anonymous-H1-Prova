
using System.Xml.Serialization;
using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces;

public interface IInstrumentoRepository
{
    int Add( Instrumento  instrumento);
    bool Update( Instrumento  instrumento);
    bool Delete(int Id);
    Instrumento? GetById(int Id);
    List<Instrumento> GetAll();
    bool CodigoExists(string codigo, int? exceptId = null);
}
