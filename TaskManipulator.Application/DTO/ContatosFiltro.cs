namespace TaskManipulator.Application.DTO;

public sealed class ContatosFiltro : PaginationRequest
{
    public int? Id { get; set; }
    public string? Nome { get; set; }
    public string? Email { get; set; }
    public string? Telefone { get; set; }
    public DateTime? DatCri { get; set; }
    public DateTime? DatAlt { get; set; }
}
