namespace XamlExprDotPrefixAndSelfDataType;

public partial class DotPrefixPage : ContentPage
{
	public DotPrefixPage()
	{
		InitializeComponent();
		BindingContext = new MainViewModel();
	}
}
