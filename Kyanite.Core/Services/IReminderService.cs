namespace Kyanite.Core.Services;

public interface IReminderService
{
	public Task PlanReminder(string title, string message, DateTimeOffset time);
}
