namespace Kyanite.Modules.Default.ActivityTracker;

public class Activity
{
	public DateOnly Date { get; set; }
	public required string Name { get; set; }
	public string? Description { get; set; }
}
