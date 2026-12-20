using Kyanite.Core.Models;

namespace Kyanite.Core.Services;

public interface IReminderService
{
	public Task<ReminderInfo[]> GetPlannedReminders();
	public Task PlanReminder(string title, string message, DateTimeOffset time);
	public Task RemoveReminder(Guid id); 
}
