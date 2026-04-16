using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using User.API.DTOs;
using System;
using System.Collections.Generic;



namespace User.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private static List<UserEntity> _users = new List<UserEntity>();
        private IConfiguration _config;
        public AuthController(IConfiguration configuration)
        {
         _config=configuration;   
        }

        [HttpPost("register")]
        public ActionResult<UserEntity> Register(UserDto user)
        {
            if (user == null ) return BadRequest();
            if(string.IsNullOrWhiteSpace(user.Name))return BadRequest("Name is required!!");
            if(string.IsNullOrWhiteSpace(user.Email))return BadRequest("Email is required!!");
            if(string.IsNullOrWhiteSpace(user.Password))return BadRequest("Password is required!!");
            if (user.Password != user.ConfirmPassword) return BadRequest("Password and Confirm Password is different!");

            int NextId= _users.Count+1;
            UserEntity userEntity = new UserEntity
            {
                Id = NextId,
                Name = user.Name,
                Email = user.Email,
                HashedPassword = new PasswordHasher<UserDto>().HashPassword(user,user.Password)

               

            };
            _users.Add(userEntity);
            return _users[userEntity.Id-1];

        }

        [HttpPost("login")]
        public ActionResult<UserEntity> LogIn(string Email, string Password) {
            if(Email == null || Password == null) return BadRequest("Email and Password is required!");

            UserEntity? userdoc = _users.Find(u => u.Email == Email);
            if (userdoc == null) return BadRequest("NO User found with this emailId!");

            if ( new PasswordHasher<UserEntity>().VerifyHashedPassword(userdoc, userdoc.HashedPassword, Password)!= PasswordVerificationResult.Success)
            {
                return BadRequest("Password Incorrect!!!");
            } ;

            //UserEntity userdocFinal = _users.Find(u => u.Email == Email);

            string token = GenerateJWT(userdoc);
            return Ok(token);

               
        }

        [HttpGet]
        public List<UserEntity> GetAllUser()
        {
            return _users.ToList();
        }

        private string GenerateJWT(UserEntity user)
        {
            // Define claims
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, user.Name),   // or user.Name depending on your model
        new Claim(ClaimTypes.Email, user.Email)
    };

            // Get secret key from configuration
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config.GetValue<string>("AppSettings:Token")!)
            );

            // Create signing credentials
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Create token descriptor
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(1), // token validity
                SigningCredentials = creds
            };

            // Generate token
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}
