using System.Linq.Expressions;
using TaskManipulator.Application.DTO;
using TaskManipulator.Application.Interfaces;
using TaskManipulator.Domain.Entities;
using TaskManipulator.Domain.Interfaces;

namespace TaskManipulator.Application.Service;

public sealed class ContatosService : IContatosService
{
    private readonly IRepository<Contatos> _repository;

    public ContatosService(IRepository<Contatos> repository)
    {
        _repository = repository;
    }

    public Contatos? Get(ContatosDTO filtro)
    {
        filtro.Normalize();
        return _repository.Get(BuildFilter(filtro));
    }

    public async Task<PagedResult<Contatos>> GetAllAsync(ContatosDTO filtro)
    {
        filtro.Normalize();
        var predicate = BuildFilter(filtro);
        var skip = (filtro.PageNumber - 1) * filtro.PageSize;
        var totalCount = await _repository.CountAsync(predicate);
        var items = await _repository.GetPageAsync(
            predicate,
            contato => contato.Id,
            skip,
            filtro.PageSize);

        return PagedResult<Contatos>.Create(
            items,
            filtro.PageNumber,
            filtro.PageSize,
            totalCount);
    }

    private static Expression<Func<Contatos, bool>> BuildFilter(ContatosDTO filtro)
    {
        return contato =>
            (!filtro.Id.HasValue || filtro.Id.Value <= 0 || contato.Id == filtro.Id.Value) &&
            (string.IsNullOrWhiteSpace(filtro.Nome) || contato.Nome.Contains(filtro.Nome)) &&
            (string.IsNullOrWhiteSpace(filtro.Email) || contato.Email.Contains(filtro.Email)) &&
            (string.IsNullOrWhiteSpace(filtro.Telefone) || contato.Telefone.Contains(filtro.Telefone)) &&
            (!filtro.DatCri.HasValue ||
                (contato.DatCri >= filtro.DatCri.Value.Date &&
                 contato.DatCri < filtro.DatCri.Value.Date.AddDays(1))) &&
            (!filtro.DatAlt.HasValue ||
                (contato.DatAlt >= filtro.DatAlt.Value.Date &&
                 contato.DatAlt < filtro.DatAlt.Value.Date.AddDays(1)));
    }

    public void Post(Contatos entity)
    {
        var now = DateTime.UtcNow;
        entity.DatCri = now;
        entity.DatAlt = now;
        _repository.Post(entity);
        _repository.Commit();
    }

    public Contatos? Put(ContatosDTO filtro)
    {
        if (!filtro.Id.HasValue || filtro.Id.Value <= 0)
            throw new ArgumentException("Informe um Id válido para atualizar o contato.");

        if (filtro.Nome is null && filtro.Email is null && filtro.Telefone is null)
            throw new ArgumentException("Informe ao menos um campo para atualizar.");

        var contato = _repository.Get(c => c.Id == filtro.Id.Value);
        if (contato is null)
            return null;

        if (filtro.Nome is not null)
            contato.Nome = filtro.Nome;
        if (filtro.Email is not null)
            contato.Email = filtro.Email;
        if (filtro.Telefone is not null)
            contato.Telefone = filtro.Telefone;

        contato.DatAlt = DateTime.UtcNow;
        _repository.Commit();
        return contato;
    }

    public Contatos? Delete(Contatos filtro)
    {
        _repository.Delete(filtro);
        _repository.Commit();
        return filtro;
    }

    public List<Contatos>? DeleteMany(List<ContatosDTO> filtros)
    {
        var contatos = new List<Contatos>();
        foreach (var filtro in filtros)
        {
            var contato = _repository.Get(BuildFilter(filtro));
            _repository.Delete(contato!);
            contatos.Add(contato!);
        }

        return contatos;
    }
}
