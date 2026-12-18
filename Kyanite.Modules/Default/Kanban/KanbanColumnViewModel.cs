using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace Kyanite.Modules.Default.Kanban;

internal partial class KanbanColumnViewModel : ObservableObject
{
	public string Name { get; set; } = string.Empty;
	public ObservableCollection<Item> Items { get; set; } = [];

	[ObservableProperty] string _newItemName = string.Empty;
	[ObservableProperty] bool _isCreatingTask;

	[RelayCommand]
	void ShowTaskInput()
	{
		IsCreatingTask = true;
	}

	[RelayCommand]
	void CancelTaskInput()
	{
		NewItemName = string.Empty;
		IsCreatingTask = false;
	}

	[RelayCommand]
	void AddTask()
	{
		if (!string.IsNullOrWhiteSpace(NewItemName))
		{
			Items.Add(new Item()
			{
				Name = NewItemName.Trim(),
				Description = "desc"
			});
		}

		NewItemName = string.Empty;
		IsCreatingTask = false;
	}

	[RelayCommand]
	void RemoveTask(Item item)
	{
		Items.Remove(item);
	}
}
