namespace InventarioApi.Models;

public class Equipamento
{
    public int Id { get; set; }
    public string Patrimonio { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public string Responsavel { get; set; } = string.Empty;
    public bool EmUso { get; set; }
    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;
}