namespace Kyanite.Database;

public record DataComponent
{
	public Guid Id { get; set; }
	public required string Name { get; set; }
	public required string Type { get; set; }
}
