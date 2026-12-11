using TaskManipulator.CrossCutting.Interface;
using TaskManipulator.Domain.Entities;
using TaskManipulator.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace TaskManipulator.CrossCutting.Jwt
{
    public class TokenService : ITokenService
    {
        private readonly IUsuario _context;
        private readonly IConfiguration _configuration;

        public TokenService(IUsuario context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public UsuarioToken GenerateToken(Usuario entity)
        {
            var username = entity.Nome;
            var password = entity.Senha;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return new UsuarioToken();

            var usuarioDados = _context.GetLogin(username, password);
            if (usuarioDados is null)
                return new UsuarioToken();

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(GetRequiredConfiguration("Jwt:Key")));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: GetRequiredConfiguration("Jwt:Issuer"),
                audience: GetRequiredConfiguration("Jwt:Audience"),
                claims: claims,
                expires: DateTime.Now.AddHours(3),
                signingCredentials: credentials);

            return new UsuarioToken
            {
                Id = usuarioDados.Id,
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Nome = username
            };
        }

        public bool IsValidUser(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return false;

            return _context.GetLogin(username, password) is not null;
        }

        private string GetRequiredConfiguration(string key)
        {
            var value = _configuration[key];
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidOperationException($"A configuração obrigatória '{key}' não foi definida.");

            return value;
        }
    }
}
