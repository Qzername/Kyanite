namespace Kyanite.Database;

public record ComponentInformation
{
	public Guid Id { get; set; }
	public required string Name { get; set; }
	public required string Type { get; set; }
}
