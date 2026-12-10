using AutoMapper;
using TaskManipulator.Application.DTO;
using TaskManipulator.Application.Interfaces;
using TaskManipulator.CrossCutting.Interface;
using TaskManipulator.CrossCutting.Jwt;
using TaskManipulator.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;

namespace TaskManipulator.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IUsuarioService _service;
        private readonly ITokenService _token;
        private readonly IMapper _mapper;

        public AuthenticationController(IUsuarioService service, ITokenService token, IMapper mapper)
        {
            _service = service;
            _token = token;
            _mapper = mapper;
        }

        [HttpPost("register")]
        public ActionResult Post(UsuarioDTO entity)
        {
            try
            {
                if (entity.Nome == null || entity.Senha == null || entity.Nome == string.Empty || entity.Senha == string.Empty)
                    return BadRequest("Preencha os campos corretamente!!!");

                if (string.IsNullOrWhiteSpace(entity.Nome) ||
                    string.IsNullOrWhiteSpace(entity.Senha) ||
                    !System.Text.RegularExpressions.Regex.IsMatch(
                        entity.Senha,
                        @"^(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).{8,}$"))
                {
                    return BadRequest(
                        "Preencha o nome e informe uma senha com pelo menos 8 caracteres, uma letra maiúscula, um número e um caractere especial.");
                }

                _service.Post(entity);

                return Ok();
            }
            catch (UsuarioJaExisteException ex)
            {
                return Conflict(ex.Message );
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Ocorreu um erro ao processar a solicitação." );
            }

        }

        [HttpPost("login")]
        public ActionResult<UsuarioToken> Get(UsuarioDTO entity)
        {
            var DTO = _mapper.Map<Usuario>(entity);
            var token = _token.GenerateToken(DTO);

            return !string.IsNullOrEmpty(token.Nome) ? Ok(token) : BadRequest("Nome ou senha incorretos.");
        }

        //[Authorize]
        //[HttpDelete("Delete a user")]
        //public ActionResult Delete([Required][FromQuery] Usuario entity)
        //{
        //    _service.Delete(entity);
        //    return Ok();
        //}

        //[Authorize]
        //[HttpPut]
        //public ActionResult Put(UsuarioDTO entity)
        //{
        //    if (entity.Id == null || entity.Id == 0)
        //        return BadRequest("É necessario ser informado o id do usuario!!!");

        //    _service.Put(entity);
        //    return Ok();
        //}
    }
}
