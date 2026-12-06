using XamlExprTypeNameCollision.Models;

namespace XamlExprTypeNameCollision;

public enum Size
{
	Small,
	Large,
}

public class MainViewModel
{
	// Both properties are named after their own type. Size also collides with Microsoft.Maui.Graphics.Size
	public Size Size { get; set; }

	public Trip? Trip { get; set; }
}
