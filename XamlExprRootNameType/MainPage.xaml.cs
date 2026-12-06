namespace XamlExprRootNameType;

public partial class MainPage : ContentPage
{
	public static readonly BindableProperty ShowDetailsProperty = BindableProperty.Create(nameof(ShowDetails), typeof(bool), typeof(MainPage));

	public bool ShowDetails
	{
		get => (bool)GetValue(ShowDetailsProperty);
		set => SetValue(ShowDetailsProperty, value);
	}

	public MainPage()
	{
		InitializeComponent();
		BindingContext = new MainViewModel();
	}
}
