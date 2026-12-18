using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace Kyanite.Modules.Default.Kanban;

internal partial class KanbanColumnViewModel : ObservableObject
{
	public string Name { get; set; } = string.Empty;
	public ObservableCollection<Item> Items { get; set; } = [];

	[RelayCommand]
	void RemoveTask(Item item)
	{
		Items.Remove(item);
	}
}
