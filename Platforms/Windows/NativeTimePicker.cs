using System.Diagnostics;
using System.Globalization;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.System.UserProfile;
using WinUITimePicker = Microsoft.UI.Xaml.Controls.TimePicker;

namespace TimePickerRepro;

// Only reads: nothing here changes what a TimePicker does
static class NativeTimePicker
{
	public static (string ClockIdentifier, string ShownText) Read(View picker) =>
		picker.Handler?.PlatformView is WinUITimePicker platformView
			? (platformView.ClockIdentifier, string.Join(" ", ReadVisibleTexts(platformView)))
			: throw new InvalidOperationException("No native TimePicker");

	public static string DescribeWindows()
	{
		var winUiPath = Path.Combine(AppContext.BaseDirectory, "Microsoft.UI.Xaml.dll");
		var winUiVersion = File.Exists(winUiPath) ? FileVersionInfo.GetVersionInfo(winUiPath).ProductVersion : "not beside the app";
		return $"windowsUserClock={GlobalizationPreferences.Clocks.FirstOrDefault()} Microsoft.UI.Xaml.dll={winUiVersion}";
	}

	// The texts the user reads, without the invisible direction marks Windows adds to them
	static IEnumerable<string> ReadVisibleTexts(DependencyObject element) => element switch
	{
		UIElement { Visibility: Microsoft.UI.Xaml.Visibility.Collapsed } => Array.Empty<string>(),
		TextBlock textBlock => new[] { string.Concat(textBlock.Text.Where(static character => char.GetUnicodeCategory(character) is not UnicodeCategory.Format)) },
		_ => Enumerable.Range(0, VisualTreeHelper.GetChildrenCount(element))
			.SelectMany(index => ReadVisibleTexts(VisualTreeHelper.GetChild(element, index)))
	};
}
