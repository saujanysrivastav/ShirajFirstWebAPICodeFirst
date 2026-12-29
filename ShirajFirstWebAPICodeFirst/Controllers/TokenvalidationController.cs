using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using ShirajFirstWebAPICodeFirst.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ShirajFirstWebAPICodeFirst.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TokenvalidationController : ControllerBase
    {
        private readonly MyDbContext _context;


        //Depenedency injection done in constructor to get the instance of MyDbContext class
        public TokenvalidationController(MyDbContext context)
        {
            _context = context;

        }


        [HttpPost]
        public IActionResult Post(User loguser)
        {
            //Linq query to check if the user exists in the database(Extension methods)
            var loginuser = _context.Users.FirstOrDefault(u => u.username == loguser.username && u.password == loguser.password);

            if (loginuser == null)
            {
                return Unauthorized("Invalid username or password");

            }

            var user = loginuser.username;
            var role = loginuser.roleName;


            var tokendescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.Name,user),

           new Claim(ClaimTypes.Role,role)
        }),

                Issuer = "https://localhost:7150",
                Audience = "https://localhost:7150",

                Expires = DateTime.UtcNow.AddMinutes(60),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes("this is my custom Secret key for authentication")), SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenhandler = new JwtSecurityTokenHandler();
            JwtSecurityToken? token = tokenhandler.CreateToken(tokendescriptor) as JwtSecurityToken;
            return Ok(tokenhandler.WriteToken(token));



        }

    }
}

