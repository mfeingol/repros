namespace XamlExprMemberRewrite;

public enum Mood
{
	Happy,
	Sad,
}

public class Person
{
	public string? Name { get; set; }
}

public class MainViewModel
{
	// Name exists on both MainViewModel and Person
	public string? Name { get; set; }

	public Person? Child { get; set; }

	public Mood Mood { get; set; }
}
