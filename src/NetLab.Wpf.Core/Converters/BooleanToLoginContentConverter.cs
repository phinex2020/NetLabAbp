using System;

namespace NetLab.Wpf.Core.Converters;

/// <summary>
/// 转换器类（需要添加到App.xaml资源中）
/// </summary>
public class BooleanToLoginContentConverter : System.Windows.Data.IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
	{
		if (value is bool isLoggingIn)
		{
			return isLoggingIn ? "登录中..." : "登 录";
		}
		return "登 录";
	}

	public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
