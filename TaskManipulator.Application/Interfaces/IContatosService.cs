using TaskManipulator.Application.DTO;
using TaskManipulator.Domain.Entities;

namespace TaskManipulator.Application.Interfaces;

public interface IContatosService
{
    Contatos? Get(ContatosDTO filtro);
    Contatos? Put(ContatosDTO filtro);
    Contatos? Delete(Contatos filtro);
    List<Contatos>? DeleteMany(List<ContatosDTO> filtros);
    Task<PagedResult<Contatos>> GetAllAsync(ContatosDTO filtro);
    void Post(Contatos entity);
}
