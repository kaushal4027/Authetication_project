using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net;
using Databaselayer.DB;
using Databaselayer.Model;
using Databaselayer.Model.UserDto;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace BusinessLayer.Services
{
    public class RegisterUserService:IUserINF
    {
        private readonly ProDBContext _Procontext;
        private readonly IConfiguration _config;
        public RegisterUserService(ProDBContext proDBContext,IConfiguration configuration) 
        {
            _Procontext = proDBContext;
            _config = configuration;
        }

        public async Task<IEnumerable<Usermaster>> UserlList()
        {
            var data = await _Procontext.UserMS.ToListAsync();
            return data;
        }

        public async Task<string> UserCreate(Usermaster usermaster)
        {

            if (string.IsNullOrEmpty(usermaster.USERPassword))
            {
                return "Password is null";
            }

            if (usermaster != null)
            {
                var data = new Usermaster();

                data.USERName = usermaster.USERName;
                //string Haspassword = 
                data.USERPassword = BCrypt.Net.BCrypt.HashPassword(usermaster.USERPassword);
                data.USEREmail = usermaster.USEREmail;
                data.IsActive = usermaster.IsActive;

                _Procontext.UserMS.Add(data);
               await _Procontext.SaveChangesAsync();
                return "success";
            }
            else
            {
                return "Data Not found";
            }

        }

        public async Task<string> LoginUsers(UserDTO UserloginDTO)

        {
            var Userdata = await _Procontext.UserMS.FirstOrDefaultAsync(login => login.USEREmail == UserloginDTO.USEREmail);
            if (Userdata == null)
            {
                return "Invalid email or password";
            }

            var passwordHash = BCrypt.Net.BCrypt.Verify(UserloginDTO.USERPassword, Userdata.USERPassword);
            if (!passwordHash)
            {
                return "Invalid email or password";
            }

            var token = jwtCretetoken(Userdata);
            return token;
        }

        //private string jwtCretetoken(Usermaster user)
        //{
        //    List<Claim> claims = new List<Claim>
        //    { 
        //        new Claim(ClaimTypes.Email,user.USEREmail)

        //    };

        //    var secretkey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWT:SecretKey"]));

        //    var cread = new SigningCredentials(secretkey, SecurityAlgorithms.HmacSha256);

        //    var token = new JwtSecurityToken(
        //        issuer: _config["JWT:Issuer"],
        //        audience: _config["JWT:Audience"],
        //        signingCredentials: cread,
        //        claims: claims,
        //        expires: DateTime.Now.AddDays(1)
        //        );

        //    var jwt = new JwtSecurityTokenHandler().WriteToken(token);
        //    return jwt;
        //}




        private string jwtCretetoken(Usermaster usermaster)
        {
            List<Claim> claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name,usermaster.USERName),
                new Claim(ClaimTypes.Email,usermaster.USEREmail)
            };

            
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWT:SecretKey"]));

            var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["JWT:Issuer"],
                audience: _config["JWT:Audience"],
                signingCredentials:cred,
                claims:claims,
                expires: DateTime.Now.AddDays(1)    
                );

            var JWT = new JwtSecurityTokenHandler().WriteToken(token);
            return JWT;
        }

    }
}
