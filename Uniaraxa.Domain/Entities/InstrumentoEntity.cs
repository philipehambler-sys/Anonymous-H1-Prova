

namespace Uniaraxa.Domain.Entities;

public class Instrumento
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public int AnoFabricacao{ get; set; }
    public double Valor { get; set; }
    public bool Disponibilidade { get; set; }
}
