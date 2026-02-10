using PropertyChanged;

namespace NetLab.Wpf.Domain.Shared.Models;

[AddINotifyPropertyChangedInterface]
public class UserInfo
{
	public long UserId { get; set; }
	public string UserName { get; set; } = string.Empty;
	public string NickName { get; set; } = string.Empty;
	public string Avatar { get; set; } = string.Empty;
	public List<string> Roles { get; set; } = [];
	public DateTime LoginTime { get; set; }
}
