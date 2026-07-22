using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebApiUsingJWT.Models;
using WebApiUsingJWT.Repository;
using static Azure.Core.HttpHeader;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace WebApiUsingJWT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        public readonly IUserRepository _IUserRepository;

        public readonly IConfiguration _configuration;

        public UsersController(IUserRepository iuser, IConfiguration configuration)
        {
            _IUserRepository = iuser;
            _configuration = configuration;
        }

        [Route("Create")]
        [HttpPost]
        public async Task<IActionResult> CreateUsers(Users data)
        {
            if (data == null)
            {
                return BadRequest();  // HTTP 400 Bad Request
            }
            await _IUserRepository.InsertUser(data);
            return CreatedAtAction(nameof(UsersList), new { id = data.UserId }, data);  // HTTP 201 Created
        }

        [Route("Login")]
        [HttpPost]
        public async Task<ActionResult> UserLogin(LoginModel obj)
        {
            if (obj == null)
            {
                return BadRequest();
            }
            var user = await _IUserRepository.Login(obj);

            if (user != null)
            {
                var claims = new[]
                    {
                          new Claim (JwtRegisteredClaimNames. Sub, _configuration["Jwt:Subject"]),
                          new Claim (JwtRegisteredClaimNames. Jti, Guid.NewGuid().ToString()),
                          new Claim ("UserId",user.UserId.ToString()),
                          new Claim ("Email", user.Email.ToString())
                  };
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
                var signIn = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                var token = new JwtSecurityToken(
                _configuration["Jwt:Issuer"],
                _configuration["Jwt:Audience"],
                claims,
                expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: signIn
                );
                string tokenValue = new JwtSecurityTokenHandler().WriteToken(token);
                return Ok(new { Token = tokenValue, User = obj });
            }
            return NoContent();
        }


        [Authorize]  //action executes before action executes
        [HttpGet]
        [Route("Get")]
        public async Task<ActionResult> UsersList()
        {
            var res = await _IUserRepository.GetAllUsers();
            return Ok(res);  // HTTP 200 OK
        }


        [Authorize]
        [HttpGet]
        [Route("GetData")]
        public async Task<ActionResult> GetData()
        {
            var res = await _IUserRepository.GetAllUsers();
            return Ok(res);  // HTTP 200 OK
        }

    }
}
