
namespace Kyanite.Core.Models;

public sealed class ReminderInfo
{
	public ReminderInfo() { }

	public Guid Id { get; set; } = Guid.NewGuid();
	public string Title { get; set; } = string.Empty;
	public string Message { get; set; } = string.Empty;
	public DateTimeOffset Time { get; set; }
}
