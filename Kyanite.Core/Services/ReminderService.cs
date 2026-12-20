using Kyanite.Core.Models;

namespace Kyanite.Core.Services;

// Warning: this code ahead is vibecoded

public class ReminderService : IReminderService
{
	static readonly TimeSpan MaximumTimerDelay = TimeSpan.FromDays(30);
	static readonly TimeSpan RetryDelay = TimeSpan.FromMinutes(1);

	readonly IServiceDataStorage _serviceDataStorage;
	readonly NotificationServiceProvider _notificationServiceProvider;

	readonly Task _initializationTask;
	readonly SemaphoreSlim gate = new(1, 1);
	readonly List<ReminderInfo> reminders = [];
	readonly Dictionary<Guid, Timer> timers = [];

	public ReminderService(
		IServiceDataStorage serviceDataStorage,
		NotificationServiceProvider notificationServiceProvider)
	{
		_serviceDataStorage = serviceDataStorage;
		_notificationServiceProvider = notificationServiceProvider;
		_initializationTask = RestoreSavedRemindersAsync();
	}

	async Task RestoreSavedRemindersAsync()
	{
		List<ReminderInfo> overdueReminders;

		await gate.WaitAsync();

		try
		{
			DisposeTimers();

			var data = await _serviceDataStorage.GetData<ReminderData>(typeof(ReminderService));

			reminders.Clear();
			reminders.AddRange(data.Reminders ?? []);

			overdueReminders = reminders.Where(reminder => reminder.Time <= DateTimeOffset.Now).ToList();

			foreach (var reminder in reminders.Except(overdueReminders).ToList())
				ScheduleLocked(reminder, reminder.Time - DateTimeOffset.Now);
		}
		finally
		{
			gate.Release();
		}

		foreach (var reminder in overdueReminders)
			await DeliverReminderAsync(reminder.Id);
	}

	public async Task PlanReminder(string title, string message, DateTimeOffset time)
	{
		await _initializationTask;

		var reminder = new ReminderInfo
		{
			Title = title,
			Message = message,
			Time = time
		};

		await gate.WaitAsync();

		try
		{
			reminders.Add(reminder);

			try
			{
				await SaveReminders();
			}
			catch
			{
				reminders.Remove(reminder);
				throw;
			}

			if (reminder.Time > DateTimeOffset.Now)
				ScheduleLocked(reminder, reminder.Time - DateTimeOffset.Now);
		}
		finally
		{
			gate.Release();
		}

		if (reminder.Time <= DateTimeOffset.Now)
			await DeliverReminderAsync(reminder.Id);
	}
	public async Task<ReminderInfo[]> GetPlannedReminders()
	{
		await _initializationTask;
		await gate.WaitAsync();

		try
		{
			return reminders.Select(reminder => new ReminderInfo
			{
				Id = reminder.Id,
				Title = reminder.Title,
				Message = reminder.Message,
				Time = reminder.Time
			}).ToArray();
		}
		finally
		{
			gate.Release();
		}
	}

	public async Task RemoveReminder(Guid id)
	{
		await _initializationTask;
		await gate.WaitAsync();

		try
		{
			var reminder = reminders.FirstOrDefault(item => item.Id == id);
			if (reminder is null)
				return;

			reminders.Remove(reminder);
			if (timers.Remove(id, out var timer))
				timer.Dispose();

			try
			{
				await SaveReminders();
			}
			catch
			{
				reminders.Add(reminder);
				ScheduleLocked(reminder, reminder.Time - DateTimeOffset.Now);
				throw;
			}
		}
		finally
		{
			gate.Release();
		}
	}

	void ScheduleLocked(ReminderInfo reminder, TimeSpan delay)
	{
		if (timers.Remove(reminder.Id, out var previousTimer))
			previousTimer.Dispose();

		var timerDelay = delay > MaximumTimerDelay ? MaximumTimerDelay : delay;

		timers[reminder.Id] = new Timer(
			state =>
			{
				_ = HandleTimerAsync(reminder.Id);
			},
			null,
			timerDelay < TimeSpan.Zero ? TimeSpan.Zero : timerDelay,
			Timeout.InfiniteTimeSpan
		);
	}

	async Task HandleTimerAsync(Guid reminderId)
	{
		try
		{
			await DeliverReminderAsync(reminderId);
		}
		catch
		{
			await gate.WaitAsync();
			try
			{
				var reminder = reminders.FirstOrDefault(item => item.Id == reminderId);

				if (reminder is not null)
					ScheduleLocked(reminder, RetryDelay);
			}
			finally
			{
				gate.Release();
			}
		}
	}

	async Task DeliverReminderAsync(Guid reminderId)
	{
		await gate.WaitAsync();

		try
		{
			var reminder = reminders.FirstOrDefault(item => item.Id == reminderId);

			if (reminder is null)
				return;

			if (timers.Remove(reminderId, out var timer))
				timer.Dispose();

			var remainingTime = reminder.Time - DateTimeOffset.Now;

			if (remainingTime > TimeSpan.Zero)
			{
				ScheduleLocked(reminder, remainingTime);
				return;
			}

			var notificationService = _notificationServiceProvider.ActiveService;

			if (notificationService is null)
			{
				ScheduleLocked(reminder, RetryDelay);
				return;
			}

			notificationService.Show(reminder.Title, reminder.Message);

			reminders.Remove(reminder);
			await SaveReminders();
		}
		finally
		{
			gate.Release();
		}
	}

	Task SaveReminders() => _serviceDataStorage.SetData(
		typeof(ReminderService),
		new ReminderData { Reminders = [.. reminders] }
	);

	void DisposeTimers()
	{
		foreach (var timer in timers.Values)
			timer.Dispose();

		timers.Clear();
	}

}
