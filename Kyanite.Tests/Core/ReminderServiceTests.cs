using Kyanite.Core.Models;
using Kyanite.Core.Services;
using NSubstitute;

namespace Kyanite.Tests.Core;

public class ReminderServiceTests
{
	[Fact]
	public async Task PlanReminder_FutureReminder_AddsToPlannedReminders()
	{
		var storage = Substitute.For<IServiceDataStorage>();

		storage.GetData<ReminderData>(typeof(ReminderService))
			.Returns(Task.FromResult(new ReminderData()));

		var service = new ReminderService(storage, new NotificationServiceProvider());

		await service.PlanReminder("Standup", "Join call", DateTimeOffset.Now.AddHours(1));

		var planned = await service.GetPlannedReminders();
		Assert.Single(planned);
	}
}
