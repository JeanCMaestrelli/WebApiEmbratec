using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebApiMovMens.DTOs;
using WebApiMovMens.Service;

namespace WebApiMovMens.Service
{
    public class TokenService
    {
        ConfigToken _configToken;
        public TokenService(ConfigToken configToken)
        {
            _configToken = configToken; 
        }
        public ResponseDtoWithData<string> GerarToken()
        {
            try 
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes(_configToken.GetSecret());
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.Name, "Mensalista"),
                        new Claim(ClaimTypes.Role, "Embratec")
                    }),
                    Expires = DateTime.UtcNow.AddYears(100),
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha512Signature),
                };

                var token = tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescriptor));
                var retorno = new[]{ token };

                return new ResponseDtoWithData<string>
                {
                    IsOk = true,
                    Data = retorno.ToList()
                };

            }
            catch(Exception ex)
            {
                return new ResponseDtoWithData<string>
                {
                    IsOk = false,
                    Error = $"{ex.Message} \n\n StackTrace: {ex.StackTrace}"
                };
            }          
        }
    }
}
