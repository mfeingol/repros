namespace XamlExprNullConditionalTracking;

public partial class MainPage : ContentPage
{
	readonly MainViewModel viewModel = new();
	int count = 0;

	public MainPage()
	{
		InitializeComponent();
		BindingContext = viewModel;
	}

	private void OnRenameClicked(object? sender, EventArgs e)
	{
		count++;
		viewModel.Child!.Name = $"Renamed {count}";
	}

	private void OnAddItemClicked(object? sender, EventArgs e)
	{
		viewModel.Items!.Add("Item");
	}
}
