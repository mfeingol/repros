using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace XamlExprNullConditionalTracking;

public class Observable : INotifyPropertyChanged
{
	public event PropertyChangedEventHandler? PropertyChanged;

	protected void Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
	{
		field = value;
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}
}

public class Person : Observable
{
	public string? Name
	{
		get;
		set => Set(ref field, value);
	} = "Alice";
}

public class MainViewModel : Observable
{
	public Person? Child
	{
		get;
		set => Set(ref field, value);
	} = new();

	public ObservableCollection<string>? Items
	{
		get;
		set => Set(ref field, value);
	} = [];
}
