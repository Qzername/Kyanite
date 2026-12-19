using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kyanite.Core.Services;
using Kyanite.Database;

namespace Kyanite.Modules.Default.Reminder;

public partial class ReminderViewModel(DataComponent moduleInformation, NotificationServiceProvider notificationServiceProvider, IReminderService reminderService) : Module(moduleInformation)
{
	[ObservableProperty] string _notificationTitle = string.Empty;
	[ObservableProperty] string _notificationDescription = string.Empty;

	[RelayCommand]
	void SendNotification()
	{
		var notificationService = notificationServiceProvider.ActiveService;
		notificationService.Show(NotificationTitle, NotificationDescription);
		reminderService.PlanReminder("test", "planned notification", DateTimeOffset.Now.AddMinutes(5));	
	}
}
