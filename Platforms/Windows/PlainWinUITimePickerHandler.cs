using Microsoft.Maui.Handlers;
using WinUITimePicker = Microsoft.UI.Xaml.Controls.TimePicker;

namespace TimePickerRepro;

public class PlainWinUITimePickerHandler() : ViewHandler<PlainWinUITimePicker, WinUITimePicker>(ViewMapper)
{
	protected override WinUITimePicker CreatePlatformView() => new() { SelectedTime = new TimeSpan(19, 5, 0) };
}
