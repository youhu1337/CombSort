using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace CombSort.API.Services;

public class JwtService
{
    public string Generate(int userId)
    {
        var key = Encoding.UTF8.GetBytes(
            "super_secret_key_123456789_super_secret_key_123456789"
        );

        var token = new JwtSecurityToken(
            claims: new[] { new Claim("id", userId.ToString()) },
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256)
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}