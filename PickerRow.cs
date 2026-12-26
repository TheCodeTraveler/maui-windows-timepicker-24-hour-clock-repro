namespace TimePickerRepro;

public sealed record PickerRow(string Key, string Description, View Picker)
{
	public Label ObservedLabel { get; } = new() { VerticalOptions = LayoutOptions.Center };
}
