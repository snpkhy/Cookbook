namespace Cookbook.Models
{
    public class ColorScheme
    {
	    public string Name { get; set; } = string.Empty;
	    public string Primary { get; set; } = string.Empty;
	    public string Secondary { get; set; } = string.Empty;

	    public override string ToString() => Name;
	}
}
