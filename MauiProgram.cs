namespace TimePickerRepro;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp() => MauiApp.CreateBuilder()
		.UseMauiApp<App>()
		.ConfigureMauiHandlers(static handlers => handlers.AddHandler<PlainWinUITimePicker, PlainWinUITimePickerHandler>())
		.Build();
}

public class App : Application
{
	protected override Window CreateWindow(IActivationState? activationState) => new(new MainPage()) { X = 0, Y = 0, Width = 900, Height = 600 };
}
