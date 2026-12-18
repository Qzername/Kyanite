using CommunityToolkit.Mvvm.ComponentModel;
using Kyanite.Core.Models;
using Kyanite.ViewModels;

namespace Kyanite.Modules.Default.ToDoList.Dialogs;


public partial class ToDoSettingsViewModel : ViewModelBase
{
	readonly AppSettings _globalSettings;

	[ObservableProperty] int _dueSoonThresholdMinutes;
	[ObservableProperty] bool _enableNotifications;
	[ObservableProperty] bool _notifyOnOverdue;
	[ObservableProperty] bool _overrideGlobalNotifications;

	public ToDoSettingsViewModel(ToDoSettings? currentSettings, AppSettings globalSettings)
	{
		_globalSettings = globalSettings;

		if (currentSettings is null)
		{
			ResetToGlobalSettings();
			return;
		}

		DueSoonThresholdMinutes = currentSettings.DueSoonThresholdMinutes;
		EnableNotifications = currentSettings.EnableNotifications;
		NotifyOnOverdue = currentSettings.NotifyOnOverdue;
		OverrideGlobalNotifications = true;
	}

	partial void OnOverrideGlobalNotificationsChanged(bool value)
	{
		if (!value)
			ResetToGlobalSettings();
	}

	void ResetToGlobalSettings()
	{
		DueSoonThresholdMinutes = _globalSettings.DueSoonThresholdMinutes;
		EnableNotifications = _globalSettings.EnableNotifications;
		NotifyOnOverdue = _globalSettings.NotifyOnOverdue;
	}
}
