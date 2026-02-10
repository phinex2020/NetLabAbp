using System.Windows;
using System.Windows.Controls;
using Microsoft.Xaml.Behaviors;

namespace NetLab.Wpf.Core.Behaviors;

public class PasswordBoxBehavior : Behavior<PasswordBox>
{
	public static readonly DependencyProperty PasswordProperty =
			DependencyProperty.Register(
					"Password",
					typeof(string),
					typeof(PasswordBoxBehavior),
					new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnPasswordPropertyChanged));

	public string Password
	{
		get => (string)GetValue(PasswordProperty);
		set => SetValue(PasswordProperty, value);
	}

	protected override void OnAttached()
	{
		base.OnAttached();
		AssociatedObject.PasswordChanged += OnPasswordChanged;
	}

	protected override void OnDetaching()
	{
		base.OnDetaching();
		AssociatedObject.PasswordChanged -= OnPasswordChanged;
	}

	private static void OnPasswordPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		var behavior = d as PasswordBoxBehavior;
		if (behavior?.AssociatedObject != null)
		{
			var passwordBox = behavior.AssociatedObject;
			if (passwordBox.Password != (string)e.NewValue)
			{
				passwordBox.Password = (string)e.NewValue;
			}
		}
	}

	private void OnPasswordChanged(object sender, RoutedEventArgs e)
	{
		var passwordBox = sender as PasswordBox;
		if (passwordBox != null && Password != passwordBox.Password)
		{
			Password = passwordBox.Password;
		}
	}
}
