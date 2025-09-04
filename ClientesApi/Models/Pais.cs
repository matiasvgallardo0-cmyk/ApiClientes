namespace ClientesApi.Models;

public class Pais
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? IsoCode { get; set; }
    public ICollection<Cliente> Clientes { get; set; } = new List<Cliente>();
}