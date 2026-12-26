using System.Globalization;
using System.Reflection;

namespace TimePickerRepro;

public class MainPage : ContentPage
{
	static readonly TimeSpan evening = new(19, 5, 0);
	static readonly TimeSpan morning = new(7, 5, 0);
	static readonly string shortTimePattern = CultureInfo.CurrentCulture.DateTimeFormat.ShortTimePattern;
	static readonly string expectedClock = shortTimePattern.Contains('H', StringComparison.Ordinal) ? "24HourClock" : "12HourClock";

	readonly PickerRow[] rows =
	[
		new("default-evening", "Default Format, 19:05", new TimePicker { Time = evening }),
		new("default-morning", "Default Format, 07:05", new TimePicker { Time = morning }),
		new("HHmm", "Control: Format HH:mm, 19:05", new TimePicker { Time = evening, Format = "HH:mm" }),
		new("workaround", "Workaround: Format = ShortTimePattern, 19:05", new TimePicker { Time = evening, Format = shortTimePattern }),
		new("plain-winui", "Control: plain WinUI TimePicker, 19:05", new PlainWinUITimePicker()),
	];

	public MainPage()
	{
		ReproLog.Write($"START maui={typeof(TimePicker).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion} os={Environment.OSVersion.Version} shortTimePattern=\"{shortTimePattern}\" {NativeTimePicker.DescribeWindows()}");

		var grid = new Grid
		{
			ColumnDefinitions = [new(300), new(260), new(GridLength.Star)],
			ColumnSpacing = 12,
			RowSpacing = 12
		};

		foreach (var row in rows)
		{
			var rowIndex = grid.RowDefinitions.Count;
			grid.RowDefinitions.Add(new(GridLength.Auto));
			grid.Add(new Label { Text = row.Description, VerticalOptions = LayoutOptions.Center }, 0, rowIndex);
			grid.Add(row.Picker, 1, rowIndex);
			grid.Add(row.ObservedLabel, 2, rowIndex);
		}

		var expectedLabel = new Label
		{
			Text = $"Expected with the default Format: {expectedClock} ({CultureInfo.CurrentCulture.Name} short time is {shortTimePattern})",
			FontSize = 18
		};

		Content = new VerticalStackLayout
		{
			Padding = 24,
			Spacing = 20,
			Children = { expectedLabel, grid }
		};
		Loaded += OnPageLoaded;
	}

	async void OnPageLoaded(object? sender, EventArgs e)
	{
		Loaded -= OnPageLoaded;

		// Gives the native controls time to apply their templates
		await Task.Delay(TimeSpan.FromSeconds(2));

		foreach (var row in rows)
		{
			var (clockIdentifier, shownText) = NativeTimePicker.Read(row.Picker);
			var format = row.Picker is TimePicker timePicker ? timePicker.Format : "none";

			row.ObservedLabel.Text = $"{clockIdentifier}, shows \"{shownText}\"";
			ReproLog.Write($"RESULT picker={row.Key} Format=\"{format}\" ClockIdentifier={clockIdentifier} shown=\"{shownText}\"");
		}

		if (!ReproLog.IsAutomatedRun)
		{
			return;
		}

		ReproLog.Write("PICTURE");

		// The script takes its picture during this delay
		await Task.Delay(TimeSpan.FromSeconds(5));
		ReproLog.Write("DONE");
		Environment.Exit(0);
	}
}
