using PropertyChanged;

namespace Yi.Abp.Domain.Shared.Dtos;

[AddINotifyPropertyChangedInterface]
public class LoginUser
{
	public long Id { get; set; }
	public string EmployeeId { get; set; }
	public string UserName { get; set; }
	public string RealName { get; set; }
	public string Email { get; set; }

	public string Token { get; set; }
	public DateTime LoginTime { get; set; }
	public DateTime? TokenExpiry { get; set; }

	public bool IsAuthenticated => !string.IsNullOrEmpty(Token);
	public bool IsTokenExpired => TokenExpiry.HasValue && TokenExpiry.Value < DateTime.Now;
	public IEnumerable<PageItemModel> Menus { get; set; } = new List<PageItemModel>();

	public override string ToString()
	{
		return $"{EmployeeId} {RealName} ({UserName})";
	}
}
