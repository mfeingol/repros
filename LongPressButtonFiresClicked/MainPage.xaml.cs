using System.Diagnostics;

namespace LongPressButtonFiresClicked;

public partial class MainPage : ContentPage
{
	readonly List<string> log = [];

	public MainPage()
	{
		InitializeComponent();
	}

	private void OnButtonClicked(object? sender, EventArgs e) => Log("Button.Clicked");

	private void OnLongPressing(object? sender, LongPressingEventArgs e) => Log($"LongPressing ({e.Status})");

	private void OnLongPressed(object? sender, LongPressedEventArgs e) => Log("LongPressed");

	private void OnClearClicked(object? sender, EventArgs e)
	{
		log.Clear();
		LogLabel.Text = string.Empty;
	}

	void Log(string message)
	{
		string line = $"{DateTime.Now:HH:mm:ss.fff}  {message}";
		Debug.WriteLine(line);
		log.Add(line);
		LogLabel.Text = string.Join(Environment.NewLine, log);
	}
}
