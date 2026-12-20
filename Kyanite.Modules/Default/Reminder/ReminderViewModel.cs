using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kyanite.Core.Models;
using Kyanite.Core.Services;
using Kyanite.Database;
using System.Collections.ObjectModel;

namespace Kyanite.Modules.Default.Reminder;

public partial class ReminderViewModel : Module
{
	readonly IReminderService _reminderService;

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(AddReminderCommand))]
	string _reminderTitle = string.Empty;

	[ObservableProperty] string _reminderDescription = string.Empty;

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(AddReminderCommand))]
	DateTimeOffset? _reminderDate = DateTimeOffset.Now.Date;

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(AddReminderCommand))]
	TimeSpan? _reminderTime = DateTime.Now.TimeOfDay;

	[ObservableProperty] ObservableCollection<ReminderInfo> _plannedReminders = [];

	public ReminderViewModel(DataComponent moduleInformation, NotificationServiceProvider notificationServiceProvider, IReminderService reminderService)
		: base(moduleInformation)
	{
		_reminderService = reminderService;
		_ = LoadPlannedRemindersAsync();
	}

	[RelayCommand(CanExecute = nameof(CanAddReminder))]
	async Task AddReminderAsync()
	{
		if (!CanAddReminder())
			return;

		var reminderTime = new DateTimeOffset(
			DateTime.SpecifyKind(ReminderDate!.Value.Date + ReminderTime!.Value, DateTimeKind.Local));

		await _reminderService.PlanReminder(ReminderTitle.Trim(), ReminderDescription.Trim(), reminderTime);
		ReminderTitle = string.Empty;
		ReminderDescription = string.Empty;
		await LoadPlannedRemindersAsync();
	}

	[RelayCommand]
	async Task RemoveReminderAsync(ReminderInfo reminder)
	{
		await _reminderService.RemoveReminder(reminder.Id);
		await LoadPlannedRemindersAsync();
	}

	bool CanAddReminder() =>
		!string.IsNullOrWhiteSpace(ReminderTitle) &&
		ReminderDate.HasValue &&
		ReminderTime.HasValue &&
		new DateTimeOffset(DateTime.SpecifyKind(ReminderDate.Value.Date + ReminderTime.Value, DateTimeKind.Local)) > DateTimeOffset.Now;

	async Task LoadPlannedRemindersAsync()
	{
		var reminders = await _reminderService.GetPlannedReminders();
		PlannedReminders = new ObservableCollection<ReminderInfo>(reminders.OrderBy(reminder => reminder.Time));
	}
}
