using Shared.DataTransferObjects.Identity;

namespace ServicesAbstraction
{
    public interface IAuthenticationService
    {
		// User Login Take Email and Password Then Return Token , Email and DisplayName
		Task<UserDTo> LoginAsync(LoginDTo loginDTo);

		// User Registration Will Take Email , Password  , UserName and Display Name Then Return Token , Email and Display Name

		Task<UserDTo> RegisterAsync(RegisterDTo registerDTo);

		// Checking if User Email Is Exists Or Not Will Take Email Then Return boolean 
		Task<bool> CheckEmailAsync(string Email);

		// Return Address of Current Logged in User 
		Task<AddressDTo> GetUserAddressAsync(string Email);

		// Take Updated Address Then Return Address after Update
		Task<AddressDTo> UpdateUserAddressAsync(AddressDTo addressDTo ,string Email);

		//  Get Current User Return Token , Email and Display Name
		Task<UserDTo> GetCurrentUserAsync(string email);
	}
}
