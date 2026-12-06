using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace XamlExprDotPrefixAndSelfDataType;

public class MainViewModel : INotifyPropertyChanged
{
	public event PropertyChangedEventHandler? PropertyChanged;

	public bool IsBusy
	{
		get;
		set => Set(ref field, value);
	}

	public bool IsReady
	{
		get;
		set => Set(ref field, value);
	}

	public string? Name
	{
		get;
		set => Set(ref field, value);
	}

	void Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
	{
		field = value;
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}
}
