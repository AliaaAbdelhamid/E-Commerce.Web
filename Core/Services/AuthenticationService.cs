using AutoMapper;
using DomainLayer.Exceptions;
using DomainLayer.Models.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ServicesAbstraction;
using Shared.DataTransferObjects.Identity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Services
{
	public class AuthenticationService(UserManager<ApplicationUser> _userManager
		, IConfiguration _configuration , IMapper _mapper) : IAuthenticationService
	{
		public async Task<bool> CheckEmailAsync(string Email)
		{
			var User = await _userManager.FindByEmailAsync(Email);
			return User is not null ? true : false;
		}

		public async Task<UserDTo> GetCurrentUserAsync(string email)
		{
			var User = await _userManager.FindByEmailAsync(email) ?? throw new UserNotFoundException(email); ;
			return new UserDTo() { DisplayName = User.DisplayName, Email = User.Email!, Token = await CreateTokenAsync(User) };
		}

		public async Task<AddressDTo> GetUserAddressAsync(string email)
		{
			var User = await _userManager.Users.Include(U => U.Address).FirstOrDefaultAsync(U => U.Email == email)
							?? throw new UserNotFoundException(email);
				return _mapper.Map<AddressDTo>(User.Address);	
		}


		public async Task<AddressDTo> UpdateUserAddressAsync(AddressDTo addressDTo, string email)
		{
			var User = await _userManager.Users.Include(U => U.Address).FirstOrDefaultAsync(U => U.Email == email)
							?? throw new UserNotFoundException(email);
			if (User.Address is not null) // Update
			{
				User.Address.FirstName = addressDTo.FirstName;
				User.Address.LastName = addressDTo.LastName;
				User.Address.City = addressDTo.City;
				User.Address.Country = addressDTo.Country;
				User.Address.Street = addressDTo.Street;
			}
			else
			{
				User.Address = _mapper.Map<Address>(addressDTo);
			}

			await _userManager.UpdateAsync(User);
			return _mapper.Map<AddressDTo>(User.Address);
		}

		public async Task<UserDTo> LoginAsync(LoginDTo loginDTo)
		{
			// Check If User Exist
			var User = await _userManager.FindByEmailAsync(loginDTo.Email) ?? throw new UserNotFoundException(loginDTo.Email);

			// Check Password 
			var IsPasswordValid = await _userManager.CheckPasswordAsync(User, loginDTo.Password);
			// Return UserDTO
			if (IsPasswordValid)
				return new UserDTo() { Email = loginDTo.Email, DisplayName = User.DisplayName, Token = await CreateTokenAsync(User) };
			else
				throw new UnauthorizedException();
		}

		public async Task<UserDTo> RegisterAsync(RegisterDTo registerDTo)
		{
			var User = new ApplicationUser()
			{
				Email = registerDTo.Email,
				UserName = registerDTo.UserName,
				PhoneNumber = registerDTo.PhoneNumber,
				DisplayName = registerDTo.DisplayName
			};

			var Result = await _userManager.CreateAsync(User, registerDTo.Password);
			if (Result.Succeeded)
				return new UserDTo() { Email = registerDTo.Email, DisplayName = User.DisplayName, Token = await CreateTokenAsync(User) };
			else
			{
				var Errors = Result.Errors.Select(E => E.Description).ToList();
				throw new BadRequestException(Errors);
			}
		}


		private async Task<string> CreateTokenAsync(ApplicationUser user)
		{
			var Claims = new List<Claim>()
			{
				new Claim(ClaimTypes.Email , user.Email!),
				new Claim(ClaimTypes.Name , user.UserName!),
				new Claim(ClaimTypes.NameIdentifier, user.Id),

			};
			var Roles = await _userManager.GetRolesAsync(user);

			foreach (var Role in Roles)
				Claims.Add(new Claim(ClaimTypes.Role, Role));
			var SecrtKey = _configuration["Jwt:SecretKey"];
			var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecrtKey));
			var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
			var token = new JwtSecurityToken(
							issuer: _configuration["Jwt:Issuer"],
							audience: _configuration["Jwt:Audience"],
							claims: Claims,
							expires: DateTime.Now.AddHours(1),  // Set token expiration
							signingCredentials: creds);

			return new JwtSecurityTokenHandler().WriteToken(token);
		}
	}
}
