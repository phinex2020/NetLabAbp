using Yi.Abp.Domain.Shared.Dtos;

namespace NetLab.Wpf.Services.Contracts;

public interface IUserContext
{
	event Action? OnUserChanged;

	bool IsAuthenticated { get; }
	string? AccessToken { get; }
	DateTime? TokenExpiry { get; }
	LoginUser? CurrentUser { get; }

	void SetLogin(string accessToken, DateTime expiry, LoginUser user);

	void Logout();
}
