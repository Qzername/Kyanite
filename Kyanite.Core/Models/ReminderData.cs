namespace Kyanite.Core.Models;

public sealed class ReminderData
{
	public ReminderData() { }

	public List<ReminderInfo> Reminders { get; set; } = [];
}
