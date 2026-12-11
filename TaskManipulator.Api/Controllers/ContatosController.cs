using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;
using TaskManipulator.Application.DTO;
using TaskManipulator.Application.Interfaces;
using TaskManipulator.Domain.Entities;

namespace TaskManipulator.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ContatosController : ControllerBase
{
    private readonly IContatosService _service;
    private readonly IMapper _mapper;
    const string emailRegex =
    @"^[A-Za-z0-9.!#$%&'*+/=?^_`{|}~-]+@[A-Za-z0-9](?:[A-Za-z0-9-]{0,61}[A-Za-z0-9])?(?:\.[A-Za-z0-9](?:[A-Za-z0-9-]{0,61}[A-Za-z0-9])?)+$";

    const string telefoneRegex =
        @"^(?:\+?55\s?)?\(?[1-9]\d\)?\s?(?:9\d{4}|[2-5]\d{3})-?\d{4}$";
    public ContatosController(IContatosService service, IMapper mapper)
    {
        _service = service;
        _mapper = mapper;
    }

    [Authorize]
    [HttpGet]
    public async Task<ActionResult<PagedResult<Contatos>>> GetAll(
        [FromQuery] ContatosDTO filtro)
    {
        var resultado = await _service.GetAllAsync(filtro);
        return Ok(resultado);
    }

    [Authorize]
    [HttpPost]
    public ActionResult<Contatos> Post(ContatosDTO entity)
    {
        bool emailValido = Regex.IsMatch(entity.Email ?? string.Empty, emailRegex);
        bool telefoneValido = Regex.IsMatch(entity.Telefone ?? string.Empty, telefoneRegex);

        if (string.IsNullOrWhiteSpace(entity.Nome))
            return BadRequest("O nome do contato não foi informado.");

        if (!emailValido)
            return BadRequest("O E-mail informado é inválido.");

        if (!telefoneValido)
            return BadRequest("O Telefone informado é inválido.");

        var contato = _mapper.Map<Contatos>(entity);
        _service.Post(contato);
        return Ok(contato);
    }

    [Authorize]
    [HttpPut]
    public ActionResult<Contatos> Put([FromBody] ContatosDTO entity)
    {
        bool emailValido = Regex.IsMatch(entity.Email ?? string.Empty, emailRegex);
        bool telefoneValido = Regex.IsMatch(entity.Telefone ?? string.Empty, telefoneRegex);

        if (!emailValido && !string.IsNullOrEmpty(entity.Email))
            return BadRequest("O E-mail informado é inválido.");

        if (!telefoneValido && !string.IsNullOrEmpty(entity.Telefone))
            return BadRequest("O Telefone informado é inválido.");

        if (!entity.Id.HasValue || entity.Id.Value <= 0)
            return BadRequest("Informe um Id válido para atualizar o contato.");

        if (entity.Nome is null && entity.Email is null && entity.Telefone is null)
            return BadRequest("Informe ao menos um campo para atualizar.");

        if ((entity.Nome is not null && string.IsNullOrWhiteSpace(entity.Nome)) ||
            (entity.Email is not null && string.IsNullOrWhiteSpace(entity.Email)) ||
            (entity.Telefone is not null && string.IsNullOrWhiteSpace(entity.Telefone)))
        {
            return BadRequest("Os campos enviados não podem ficar vazios.");
        }

        var contato = _service.Put(entity);
        return contato is null ? NotFound() : Ok(contato);
    }

    [Authorize]
    [HttpDelete]
    public ActionResult<Contatos> Delete(ContatosDTO entity)
    {
        var contato = _mapper.Map<Contatos>(entity);
        _service.Delete(contato);
        return Ok(contato);
    }
}
