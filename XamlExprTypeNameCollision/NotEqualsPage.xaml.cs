namespace XamlExprTypeNameCollision;

public partial class NotEqualsPage : ContentPage
{
	public NotEqualsPage()
	{
		InitializeComponent();
		BindingContext = new MainViewModel();
	}
}
