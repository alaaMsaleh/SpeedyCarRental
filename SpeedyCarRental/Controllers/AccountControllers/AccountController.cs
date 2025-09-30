using Application.Core.Entities.IdentityEntity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SpeedyCarRental.DTO;
using SpeedyCarRental.Errors;

namespace SpeedyCarRental.Controllers.AccountControllers
{
    
    public class AccountController : BaseController
    {
        //create Fileld
        private readonly SignInManager<ApplicationUser> _sigInManager;
        private readonly UserManager<ApplicationUser> _userManager;
       

        public AccountController(
            SignInManager<ApplicationUser> sigInManager,
            UserManager<ApplicationUser> userManager)
        {
            _sigInManager = sigInManager;
            _userManager = userManager;
          
        }
        //LogiApis
        [HttpPost("Login")]

        public async Task<ActionResult<LoginRespnseDto>> Login (UserDto user)
        {
            //User Email + Password
            if(ModelState.IsValid)
                return BadRequest(new ApiResponceError(400));

            var UserEmail = await _userManager.FindByEmailAsync(user.Email);
            if(UserEmail == null) return Unauthorized(new ApiResponceError(401));

            var Reult = await _sigInManager.CheckPasswordSignInAsync(UserEmail, user.Password, false);
            if(!Reult.Succeeded) return Unauthorized(new ApiResponceError(401));

             
            

            return Ok(new LoginRespnseDto
            {
               Token = "",
                DisplayName = UserEmail.DisplayName,
                Email = UserEmail.Email


            }
                );
        }

    }
    }

