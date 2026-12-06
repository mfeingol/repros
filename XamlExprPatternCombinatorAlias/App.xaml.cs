using Microsoft.Extensions.DependencyInjection;

namespace XamlExprPatternCombinatorAlias;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell());
	}
}