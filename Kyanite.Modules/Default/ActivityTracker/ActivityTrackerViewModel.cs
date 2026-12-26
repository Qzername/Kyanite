using Kyanite.Database;
using System.Collections.ObjectModel;

namespace Kyanite.Modules.Default.ActivityTracker;

internal class ActivityTrackerViewModel(DataComponent moduleInformation) : Module(moduleInformation)
{
	public ObservableCollection<Activity> Activities => [
		new Activity()
		{
			Date = DateOnly.FromDateTime(DateTime.Today),
			Description = "test desc",
			Name = "test name"
		},new Activity()
		{
			Date = DateOnly.FromDateTime(DateTime.Today),
			Description = "test desc",
			Name = "test name"
		},new Activity()
		{
			Date = DateOnly.FromDateTime(DateTime.Today),
			Description = "test desc",
			Name = "test name"
		},new Activity()
		{
			Date = DateOnly.FromDateTime(DateTime.Today),
			Description = "test desc",
			Name = "test name"
		}
	];

	public ObservableCollection<Activity> SelectedDayActivities = new();
}
