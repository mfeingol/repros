namespace XamlExprDotPrefixAndSelfDataType;

public partial class MainPage : ContentPage
{
	public MainViewModel ViewModel { get; } = new();

	public MainPage()
	{
		InitializeComponent();
		BindingContext = this;
	}
}
