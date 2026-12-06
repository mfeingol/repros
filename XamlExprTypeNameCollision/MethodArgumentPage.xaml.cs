namespace XamlExprTypeNameCollision;

public partial class MethodArgumentPage : ContentPage
{
	public MethodArgumentPage()
	{
		InitializeComponent();
		BindingContext = new MainViewModel();
	}
}
