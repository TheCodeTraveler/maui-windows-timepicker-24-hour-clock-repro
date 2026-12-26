using System.Globalization;

namespace TimePickerRepro;

public static class ReproLog
{
	// An unpackaged Windows app has no console, so the automated run passes a file
	static readonly string? filePath = Environment.GetEnvironmentVariable("REPRO_LOG");

	public static bool IsAutomatedRun => filePath is not null;

	public static void Write(string message)
	{
		if (filePath is not null)
		{
			File.AppendAllText(filePath, $"REPRO {CultureInfo.CurrentCulture.Name} {message}{Environment.NewLine}");
		}
	}
}
