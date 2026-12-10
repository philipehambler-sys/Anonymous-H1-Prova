using System.ComponentModel;
using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Service.Services;

public interface IInstrumentoService
{
    int Add(Instrumento instrumento);
    bool Update(Instrumento instrumento);
    bool Delete(int id);
    Instrumento? GetById(int id);
    List<Instrumento> GetAll();
    
}

