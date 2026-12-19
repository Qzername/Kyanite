namespace Kyanite.Core.Models;

sealed class ReminderData
{
	public ReminderData() { }

	public List<ReminderInfo> Reminders { get; set; } = [];
}
