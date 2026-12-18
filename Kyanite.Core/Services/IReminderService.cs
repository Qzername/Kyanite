namespace Kyanite.Core.Services;

public interface IReminderService
{
	public void PlanReminder(string title, string message, DateTimeOffset time);
}
