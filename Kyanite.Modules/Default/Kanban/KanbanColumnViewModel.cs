using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kyanite.Core.Dialogs;
using Kyanite.Modules.Default.Kanban.Dialogs;
using System.Collections.ObjectModel;

namespace Kyanite.Modules.Default.Kanban;

internal partial class KanbanColumnViewModel : ObservableObject
{
	internal IDialogService? DialogService { get; set; }

	[ObservableProperty] string _name = string.Empty;
	[ObservableProperty] bool _canMoveLeft;
	[ObservableProperty] bool _canMoveRight;

	public ObservableCollection<Item> Items { get; set; } = [];

	[RelayCommand]
	void EditTask(Item item)
	{
		if (DialogService is not { } dialogService)
			return;

		dialogService.CreateBuilder()
			.WithTitle("Edit task")
			.WithSize(DialogSize.Responsive())
			.WithViewModel(new AddKanbanTaskViewModel()
			{
				Name = item.Name,
				Description = item.Description
			})
			.AddCloseButton("Cancel")
			.AddButton("Save", dialog => OnEditTaskDialogClosed(dialog, item))
			.BuildAndShow();
	}

	static void OnEditTaskDialogClosed(Dialog dialog, Item item)
	{
		if (dialog.ViewModel is not AddKanbanTaskViewModel vm ||
			string.IsNullOrWhiteSpace(vm.Name))
			return;

		item.Name = vm.Name.Trim();
		item.Description = vm.Description?.Trim() ?? string.Empty;
	}

	[RelayCommand]
	void RemoveTask(Item item)
	{
		Items.Remove(item);
	}
}
