namespace XamlExprTypeNameCollision;

public partial class NullConditionalPage : ContentPage
{
	public NullConditionalPage()
	{
		InitializeComponent();
		BindingContext = new MainViewModel();
	}
}
