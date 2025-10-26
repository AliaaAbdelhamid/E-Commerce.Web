using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Win32;
using ServicesAbstraction;
using Shared.DataTransferObjects.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class AuthenticationController(IServiceManager serviceManager) : ControllerBase
    {
        // Login 
        [HttpPost("Login")]
        public async Task<ActionResult<UserDTo>> Login(LoginDTo loginDTo)
        {
            var User = await serviceManager.AuthenticationService.LoginAsync(loginDTo);
            return Ok(User);
        }

		// Register 
		[HttpPost("Register")]
		public async Task<ActionResult<UserDTo>> Register(RegisterDTo registerDTo)
		{
			var User = await serviceManager.AuthenticationService.RegisterAsync(registerDTo);
			return Ok(User);
		}

        // Check Email
        [HttpGet("emailexists")]
        public async Task<ActionResult<bool>> CheckEmail(string Email)
        {
            var Result = await serviceManager.AuthenticationService.CheckEmailAsync(Email);
            return Ok(Result);
        }
        // Get Current User
        [Authorize]
        [HttpGet("CurrentUser")]
        public async Task<ActionResult<UserDTo>> GetCurrentUser ()
        {
			var email = User.FindFirstValue(ClaimTypes.Email);
            var user = await serviceManager.AuthenticationService.GetCurrentUserAsync(email);
            return Ok(user);
			
		}
		// Get Current User Address
		[Authorize]
		[HttpGet("Address")]
		public async Task<ActionResult<AddressDTo>> GetUserAddress()
		{
			var email = User.FindFirstValue(ClaimTypes.Email);
			var Address = await serviceManager.AuthenticationService.GetUserAddressAsync(email);
			return Ok(Address);
		}

		// Update Current User Address
		[Authorize]
		[HttpPut("Address")]
		public async Task<ActionResult<AddressDTo>> UpdateUserAddress(AddressDTo addressDTo)
		{
			var email = User.FindFirstValue(ClaimTypes.Email);
			var Address = await serviceManager.AuthenticationService.UpdateUserAddressAsync(addressDTo, email);
			return Ok(Address);
		}


	}
}
