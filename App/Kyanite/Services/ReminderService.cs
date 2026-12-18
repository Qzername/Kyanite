using Kyanite.Core.Services;
using Kyanite.Database;
using System;
using System.Diagnostics;

namespace Kyanite.Services;

sealed class ReminderInfo
{
	public string Title { get; set; }
	public string Message { get; set; }
	public DateTimeOffset Time { get; set; }
}

internal class ReminderService(IServiceDataStorage serviceDataStorage) : IReminderService
{
	public void PlanReminder(string title, string message, DateTimeOffset time)
	{
		serviceDataStorage.SetData(typeof(ReminderService), new ReminderInfo()
		{
			Title = title,
			Message = message,
			Time = time,
		});

		var reminderInfo = serviceDataStorage.GetData<ReminderInfo>(typeof(ReminderService)).Result;
		Debug.WriteLine(reminderInfo.Title);
		Debug.WriteLine(reminderInfo.Message);
		Debug.WriteLine(reminderInfo.Time);

	}
}
