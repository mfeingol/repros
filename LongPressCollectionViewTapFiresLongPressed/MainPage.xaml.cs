using System.Diagnostics;

namespace LongPressCollectionViewTapFiresLongPressed;

public partial class MainPage : ContentPage
{
	readonly List<string> log = [];

	public MainPage()
	{
		InitializeComponent();
		ItemsView.ItemsSource = Enumerable.Range(1, 20).Select(i => $"Item {i}").ToList();
	}

	private void OnSelectionChanged(object? sender, SelectionChangedEventArgs e) =>
		Log($"SelectionChanged ({e.CurrentSelection.FirstOrDefault()})");

	private void OnLongPressing(object? sender, LongPressingEventArgs e) =>
		Log($"LongPressing ({e.Status}) on {(sender as BindableObject)?.BindingContext}");

	private void OnLongPressed(object? sender, LongPressedEventArgs e) =>
		Log($"LongPressed on {(sender as BindableObject)?.BindingContext}");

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
