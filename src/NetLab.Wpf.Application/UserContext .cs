using System.Collections.Concurrent;
using NetLab.Wpf.Services.Contracts;
using Yi.Abp.Domain.Shared.Dtos;

namespace NetLab.Wpf.Services;

public class UserContext : IUserContext
{
	private readonly ConcurrentDictionary<string, object> _state = new();

	public event Action? OnUserChanged;

	public bool IsAuthenticated => !string.IsNullOrEmpty(AccessToken) &&
																		 TokenExpiry.HasValue &&
																 TokenExpiry > DateTime.UtcNow;

	public string? AccessToken => _state.GetValueOrDefault(nameof(AccessToken)) as string;
	public DateTime? TokenExpiry => _state.GetValueOrDefault(nameof(TokenExpiry)) as DateTime?;
	public LoginUser? CurrentUser => _state.GetValueOrDefault(nameof(CurrentUser)) as LoginUser;

	LoginUser? IUserContext.CurrentUser => throw new NotImplementedException();

	public void SetLogin(string accessToken, DateTime expiry, LoginUser user)
	{
		_state[nameof(AccessToken)] = accessToken;
		_state[nameof(TokenExpiry)] = expiry;
		_state[nameof(CurrentUser)] = user;
		OnUserChanged?.Invoke();
	}

	public void Logout()
	{
		_state.Clear();
		OnUserChanged?.Invoke();
	}
}
