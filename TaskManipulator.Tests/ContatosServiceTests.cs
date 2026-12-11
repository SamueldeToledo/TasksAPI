using System.Linq.Expressions;
using TaskManipulator.Application.DTO;
using TaskManipulator.Application.Service;
using TaskManipulator.Domain.Entities;
using TaskManipulator.Domain.Interfaces;

namespace TaskManipulator.Tests;

public sealed class ContatosServiceTests
{
    [Fact]
    public async Task GetAllAsync_AppliesFiltersAndReturnsRequestedPage()
    {
        var date = new DateTime(2026, 12, 10);
        var repository = new InMemoryContatoRepository(
            new Contatos { Id = 1, Nome = "Ana Costa", Email = "ana@example.com", Telefone = "11987654321", DatCri = date.AddHours(8), DatAlt = date },
            new Contatos { Id = 2, Nome = "Ana Lima", Email = "ana@example.com", Telefone = "11912345678", DatCri = date.AddHours(18), DatAlt = date },
            new Contatos { Id = 3, Nome = "Ana Souza", Email = "ana@other.test", Telefone = "11911112222", DatCri = date, DatAlt = date },
            new Contatos { Id = 4, Nome = "Bruno Silva", Email = "bruno@example.com", Telefone = "1133334444", DatCri = date, DatAlt = date });
        var service = new ContatosService(repository);

        var result = await service.GetAllAsync(new ContatosDTO
        {
            Nome = "Ana",
            Email = "@example.com",
            DatCri = date,
            PageNumber = 2,
            PageSize = 1
        });

        Assert.Equal(2, result.TotalCount);
        Assert.Equal(2, result.TotalPages);
        Assert.Equal(2, result.PageNumber);
        Assert.Equal(1, result.PageSize);
        Assert.Equal(2, Assert.Single(result.Items).Id);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsEmptyPage_WhenNoContactMatches()
    {
        var service = new ContatosService(new InMemoryContatoRepository(
            new Contatos { Id = 1, Nome = "Ana Costa", Email = "ana@example.com", Telefone = "11987654321" }));

        var result = await service.GetAllAsync(new ContatosDTO { Nome = "Contato inexistente" });

        Assert.Equal(0, result.TotalCount);
        Assert.Empty(result.Items);
    }

    [Fact]
    public void Put_UpdatesOnlyProvidedFields_AndPreservesOtherValues()
    {
        var original = new Contatos
        {
            Id = 7,
            Nome = "Nome antigo",
            Email = "contato@example.com",
            Telefone = "11987654321",
            DatCri = DateTime.UtcNow.AddDays(-1),
            DatAlt = DateTime.UtcNow.AddDays(-1)
        };
        var repository = new InMemoryContatoRepository(original);
        var service = new ContatosService(repository);

        var updated = service.Put(new ContatosDTO { Id = 7, Nome = "Nome novo" });

        Assert.Same(original, updated);
        Assert.Equal("Nome novo", original.Nome);
        Assert.Equal("contato@example.com", original.Email);
        Assert.Equal("11987654321", original.Telefone);
        Assert.True(repository.CommitCount > 0);
    }

    [Fact]
    public void Put_ReturnsNull_WhenContactDoesNotExist()
    {
        var service = new ContatosService(new InMemoryContatoRepository());

        var result = service.Put(new ContatosDTO { Id = 999, Nome = "Nome novo" });

        Assert.Null(result);
    }

    [Fact]
    public void Put_RejectsMissingId()
    {
        var service = new ContatosService(new InMemoryContatoRepository());

        Assert.Throws<ArgumentException>(() =>
            service.Put(new ContatosDTO { Nome = "Nome novo" }));
    }

    [Fact]
    public void Put_RejectsRequestWithoutFieldsToUpdate()
    {
        var service = new ContatosService(new InMemoryContatoRepository());

        Assert.Throws<ArgumentException>(() =>
            service.Put(new ContatosDTO { Id = 7 }));
    }

    private sealed class InMemoryContatoRepository : IRepository<Contatos>
    {
        private readonly List<Contatos> _items;

        public InMemoryContatoRepository(params Contatos[] items)
        {
            _items = items.ToList();
        }

        public int CommitCount { get; private set; }

        public IList<Contatos> GetAll(Expression<Func<Contatos, bool>>? predicate = null) =>
            predicate is null ? _items.ToList() : _items.AsQueryable().Where(predicate).ToList();

        public Contatos? Get(Expression<Func<Contatos, bool>> predicate) =>
            _items.AsQueryable().FirstOrDefault(predicate);

        public Task<int> CountAsync(Expression<Func<Contatos, bool>> predicate) =>
            Task.FromResult(_items.AsQueryable().Count(predicate));

        public Task<List<Contatos>> GetPageAsync<TKey>(
            Expression<Func<Contatos, bool>> predicate,
            Expression<Func<Contatos, TKey>> orderBy,
            int skip,
            int take) =>
            Task.FromResult(_items.AsQueryable()
                .Where(predicate)
                .OrderBy(orderBy)
                .Skip(skip)
                .Take(take)
                .ToList());

        public void Post(Contatos entity) => _items.Add(entity);
        public void Put(Contatos entity) { }
        public void Delete(Contatos entity) => _items.Remove(entity);
        public void Commit() => CommitCount++;
    }
}
