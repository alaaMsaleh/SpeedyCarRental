using Application.Core.Entities.IdentityEntity;
using Application.Core.Services.Contract;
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
        private readonly IAuthServices _authServices;

        public AccountController(
            SignInManager<ApplicationUser> sigInManager,
            UserManager<ApplicationUser> userManager,
           
            IAuthServices authServices)
        {
            _sigInManager = sigInManager;
            _userManager = userManager;
            _authServices = authServices;
        }
        //LogiApis
        [HttpPost("Login")]

        public async Task<ActionResult<UserDTO>> Login (LoginDTo user)
        {
            //User Email + Password
            if(ModelState.IsValid)
                return BadRequest(new ApiResponceError(400));

            var UserEmail = await _userManager.FindByEmailAsync(user.Email);
            if(UserEmail == null) return Unauthorized(new ApiResponceError(401));

            var Reult = await _sigInManager.CheckPasswordSignInAsync(UserEmail, user.Password, false);
            if(!Reult.Succeeded) return Unauthorized(new ApiResponceError(401));

            return Ok(new UserDTO
            {
                Token = await _authServices.CreateTokenAsync(UserEmail, _userManager),
                DisplayName = UserEmail.DisplayName,
                Email = UserEmail.Email
            });
        }




       //Sigin EndPoint

        [HttpPost("Register")]
        public async Task<ActionResult<UserDTO>> Register (RegisterDTO user)
        {
            if (!ModelState.IsValid) return BadRequest(new ApiResponceError(400));

            var User = new ApplicationUser()
            {
                DisplayName =user.DisplayName,
                PhoneNumber = user.Phone,
                Email=user.Email,
                UserName = user.Email.Split("@")[0]
            };

            var Result = await _userManager.CreateAsync(User, user.Password);
            if (!Result.Succeeded) return BadRequest(new ApiValidationResponceError()
            {
                 Message = Result.Errors.Select(E=>E.Description).ToArray()
            });

            return Ok(new UserDTO()
            {
                DisplayName = user.DisplayName,
                Email = user.Email,
                Token = await _authServices.CreateTokenAsync(User, _userManager)

            });
        }
    }
    }

