namespace NetLab.Wpf.ViewModels;

public class LoginViewModel : IDialogAware
{
	public LoginViewModel()
	{
	}

	public DialogCloseListener RequestClose { get; set; }

	public bool CanCloseDialog()
	{
		return true;
	}

	public void OnDialogClosed()
	{
	}

	public void OnDialogOpened(IDialogParameters parameters)
	{
	}
}
