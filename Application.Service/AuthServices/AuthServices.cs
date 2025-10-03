using Application.Core.Entities.IdentityEntity;
using Application.Core.Services.Contract;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;

namespace Application.Service.AuthServices
{
    //this not token this object i used to created object
    public class AuthServices : IAuthServices
    {
        //create Filed
        private readonly IConfiguration _configuration;
        public AuthServices(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public async Task<string> CreateTokenAsync(ApplicationUser user , UserManager<ApplicationUser> userManager)
        {
         
            //Private Claims (User-Define) AuthClaims 

            var authClaims = new List<Claim>()
            {
                new Claim(ClaimTypes.Name, user.DisplayName),
                new Claim(ClaimTypes.Email, user.Email)

            };
            //determin roles as claims at Token

            var userRoles = await userManager.GetRolesAsync(user);
            foreach (var role in userRoles) 
            {
                authClaims.Add(new Claim(ClaimTypes.Role, role));
            }


            //To Built in securty Key
            //There two way two write Ket , can write at hardcode or write at appsettings and thes batter
            //Frist I write at Appsetting then allow use COnfiguration
            var authKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:AuthKey"] ??string.Empty ));

            var token = new JwtSecurityToken(
                audience: _configuration["JWT:ValiedAudience"],
                issuer: _configuration["JWT:ValidIssuer"],
                expires: DateTime.Now.AddDays(double.Parse(_configuration["JWT:DurationInDays"])),
               //Private Claims
                claims: authClaims,
                signingCredentials :new SigningCredentials(authKey,SecurityAlgorithms.HmacSha256Signature)

                );

            return new JwtSecurityTokenHandler().WriteToken(token);



        }
    }
}
