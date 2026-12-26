using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kyanite.Database;
using System.Collections.ObjectModel;

namespace Kyanite.Modules.Default.ActivityTracker;

public partial class ActivityTrackerViewModel(DataComponent moduleInformation) : Module(moduleInformation)
{
	[ObservableProperty, Synchronize]
	ObservableCollection<Activity> _activities = [];

	[ObservableProperty] DateOnly _selectedDate = DateOnly.FromDateTime(DateTime.Today);
	[ObservableProperty] IEnumerable<Activity> _selectedDayActivities = [];

	[ObservableProperty] string _activityName = string.Empty;
	[ObservableProperty] string _description = string.Empty;

	[RelayCommand]
	void AddNewActivity()
	{
		if (string.IsNullOrEmpty(ActivityName))
			return; //todo add dialog or error info 

		Activities.Add(
			new()
			{
				Date = SelectedDate,
				Name = ActivityName,
				Description = Description
			}
		);
	}

	[RelayCommand]
	void RemoveActivity(object activityObj)
	{
		Activity activity = (Activity)activityObj;
		Activities.Remove(activity);
	}
}
