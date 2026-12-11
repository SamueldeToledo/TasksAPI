using System.Text.Json;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using TaskManipulator.Api.Controllers;
using TaskManipulator.Api.Middleware;
using TaskManipulator.Application.DTO;
using TaskManipulator.Application.Interfaces;
using TaskManipulator.Application.Mappings;
using TaskManipulator.CrossCutting.Interface;
using TaskManipulator.Domain.Entities;

namespace TaskManipulator.Tests;

public sealed class AuthenticationControllerTests
{
    private readonly StubUsuarioService _service = new();
    private readonly StubTokenService _token = new();
    private readonly IMapper _mapper = TestMapper.Create();

    private AuthenticationController CreateController() =>
        new(_service, _token, _mapper);

    [Theory]
    [InlineData("senha123!")]
    [InlineData("Senha!abc")]
    [InlineData("S1!")]
    public void Register_ReturnsBadRequest_WhenPasswordDoesNotMeetRules(string senha)
    {
        var result = CreateController().Post(new UsuarioDTO { Nome = "samuel", Senha = senha });

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(0, _service.PostCount);
    }

    [Fact]
    public void Register_ReturnsBadRequest_WhenNameIsMissing()
    {
        var result = CreateController().Post(new UsuarioDTO { Nome = " ", Senha = "Senha#123A" });

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(0, _service.PostCount);
    }

    [Fact]
    public void Register_ReturnsOk_WhenRequestIsValid()
    {
        var result = CreateController().Post(new UsuarioDTO { Nome = "samuel", Senha = "Senha#123A" });

        Assert.IsType<OkResult>(result);
        Assert.Equal(1, _service.PostCount);
    }

    [Fact]
    public void Login_ReturnsBadRequest_WhenCredentialsAreRejected()
    {
        _token.Result = new UsuarioToken();

        var result = CreateController().Get(new UsuarioDTO { Nome = "samuel", Senha = "incorreta" });

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public void Login_ReturnsToken_WhenCredentialsAreAccepted()
    {
        _token.Result = new UsuarioToken { Id = 4, Nome = "samuel", Token = "jwt-exemplo" };

        var result = CreateController().Get(new UsuarioDTO { Nome = "samuel", Senha = "Senha#123A" });

        var response = Assert.IsType<OkObjectResult>(result.Result);
        var token = Assert.IsType<UsuarioToken>(response.Value);
        Assert.Equal("jwt-exemplo", token.Token);
        Assert.Equal("samuel", _token.ReceivedUser?.Nome);
    }

    private sealed class StubUsuarioService : IUsuarioService
    {
        public int PostCount { get; private set; }

        public void Post(UsuarioDTO entity) => PostCount++;
    }

    private sealed class StubTokenService : ITokenService
    {
        public UsuarioToken Result { get; set; } = new();
        public Usuario? ReceivedUser { get; private set; }

        public UsuarioToken GenerateToken(Usuario entity)
        {
            ReceivedUser = entity;
            return Result;
        }

        public bool IsValidUser(string username, string password) => false;
    }
}

public sealed class ContatosControllerTests
{
    private readonly StubContatosService _service = new();
    private readonly ContatosController _controller;

    public ContatosControllerTests()
    {
        _controller = new ContatosController(_service, TestMapper.Create());
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithPagedResult()
    {
        var expected = PagedResult<Contatos>.Create(
            new[] { new Contatos { Id = 3, Nome = "Ana", Email = "ana@example.com", Telefone = "11912345678" } },
            1,
            10,
            1);
        _service.Page = expected;

        var result = await _controller.GetAll(new ContatosDTO { PageNumber = 1, PageSize = 10 });

        var response = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(expected, response.Value);
    }

    [Fact]
    public void Post_ReturnsBadRequest_WhenEmailIsInvalid()
    {
        var result = _controller.Post(new ContatosDTO
        {
            Nome = "Ana",
            Email = "email-invalido",
            Telefone = "(11) 91234-5678"
        });

        Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal(0, _service.PostCount);
    }

    [Fact]
    public void Post_ReturnsBadRequest_WhenPhoneIsMissingOrInvalid()
    {
        var result = _controller.Post(new ContatosDTO
        {
            Nome = "Ana",
            Email = "ana@example.com",
            Telefone = null
        });

        Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal(0, _service.PostCount);
    }

    [Fact]
    public void Post_ReturnsBadRequest_WhenNameIsMissing()
    {
        var result = _controller.Post(new ContatosDTO
        {
            Nome = " ",
            Email = "ana@example.com",
            Telefone = "(11) 91234-5678"
        });

        Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal(0, _service.PostCount);
    }

    [Fact]
    public void Post_ReturnsOk_WhenContactIsValid()
    {
        var result = _controller.Post(new ContatosDTO
        {
            Nome = "Ana Souza",
            Email = "ana@example.com",
            Telefone = "(11) 91234-5678"
        });

        var response = Assert.IsType<OkObjectResult>(result.Result);
        var contact = Assert.IsType<Contatos>(response.Value);
        Assert.Equal("Ana Souza", contact.Nome);
        Assert.Equal(1, _service.PostCount);
    }

    [Fact]
    public void Put_ReturnsBadRequest_WhenIdIsMissing()
    {
        var result = _controller.Put(new ContatosDTO { Nome = "Ana" });

        Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal(0, _service.PutCount);
    }

    [Fact]
    public void Put_ReturnsBadRequest_WhenNoFieldsAreProvided()
    {
        var result = _controller.Put(new ContatosDTO { Id = 8 });

        Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal(0, _service.PutCount);
    }

    [Fact]
    public void Put_ReturnsNotFound_WhenContactDoesNotExist()
    {
        var result = _controller.Put(new ContatosDTO { Id = 8, Nome = "Ana" });

        Assert.IsType<NotFoundResult>(result.Result);
        Assert.Equal(1, _service.PutCount);
    }

    [Fact]
    public void Put_ReturnsOk_WhenContactIsUpdated()
    {
        _service.PutResult = new Contatos
        {
            Id = 8,
            Nome = "Ana Souza",
            Email = "ana@example.com",
            Telefone = "(11) 91234-5678"
        };

        var result = _controller.Put(new ContatosDTO { Id = 8, Nome = "Ana Souza" });

        var response = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(_service.PutResult, response.Value);
    }

    [Fact]
    public void Put_ReturnsBadRequest_WhenProvidedPhoneIsInvalid()
    {
        var result = _controller.Put(new ContatosDTO { Id = 8, Telefone = "123" });

        Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal(0, _service.PutCount);
    }

    [Fact]
    public void Put_ReturnsBadRequest_WhenProvidedEmailIsInvalid()
    {
        var result = _controller.Put(new ContatosDTO { Id = 8, Email = "invalido" });

        Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal(0, _service.PutCount);
    }

    [Fact]
    public void Delete_ReturnsOk()
    {
        var result = _controller.Delete(new ContatosDTO { Id = 8 });

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(1, _service.DeleteCount);
    }

    private sealed class StubContatosService : IContatosService
    {
        public int PostCount { get; private set; }
        public int PutCount { get; private set; }
        public int DeleteCount { get; private set; }
        public PagedResult<Contatos> Page { get; set; } =
            PagedResult<Contatos>.Create(Array.Empty<Contatos>(), 1, 10, 0);
        public Contatos? PutResult { get; set; }

        public Contatos? Get(ContatosDTO filtro) => null;

        public Task<PagedResult<Contatos>> GetAllAsync(ContatosDTO filtro) =>
            Task.FromResult(Page);

        public void Post(Contatos entity) => PostCount++;

        public Contatos? Put(ContatosDTO filtro)
        {
            PutCount++;
            return PutResult;
        }

        public Contatos? Delete(Contatos filtro)
        {
            DeleteCount++;
            return filtro;
        }

        public List<Contatos>? DeleteMany(List<ContatosDTO> filtros) => [];
    }
}

public sealed class ExceptionMiddlewareTests
{
    [Fact]
    public async Task InvokeAsync_ReturnsConflict_ForDuplicateUser()
    {
        var (status, payload) = await Invoke(new UsuarioJaExisteException("Mensagem interna"));

        Assert.Equal(StatusCodes.Status409Conflict, status);
        using var json = JsonDocument.Parse(payload);
        Assert.Equal(StatusCodes.Status409Conflict, json.RootElement.GetProperty("status").GetInt32());
        Assert.Equal("Já existe um usuário com este nome.", json.RootElement.GetProperty("title").GetString());
    }

    [Fact]
    public async Task InvokeAsync_HidesUnexpectedExceptionDetails()
    {
        var (status, payload) = await Invoke(new InvalidOperationException("segredo interno"));

        Assert.Equal(StatusCodes.Status500InternalServerError, status);
        Assert.DoesNotContain("segredo interno", payload);
        using var json = JsonDocument.Parse(payload);
        Assert.Equal("Ocorreu um erro interno.", json.RootElement.GetProperty("title").GetString());
        Assert.True(json.RootElement.TryGetProperty("traceId", out _));
    }

    private static async Task<(int Status, string Payload)> Invoke(Exception exception)
    {
        var context = new DefaultHttpContext();
        await using var body = new MemoryStream();
        context.Response.Body = body;

        var middleware = new ExceptionMiddleware(
            _ => Task.FromException(exception),
            NullLogger<ExceptionMiddleware>.Instance);

        await middleware.InvokeAsync(context);
        body.Position = 0;
        using var reader = new StreamReader(body);
        var payload = await reader.ReadToEndAsync();
        return (context.Response.StatusCode, payload);
    }
}

internal static class TestMapper
{
    public static IMapper Create()
    {
        var configuration = new MapperConfiguration(
            config => config.AddProfile<MappingProfile>(),
            NullLoggerFactory.Instance);
        return configuration.CreateMapper();
    }
}
